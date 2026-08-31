import {
  ChangeDetectionStrategy,
  Component,
  computed,
  ElementRef,
  inject,
  signal,
  ViewChild,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { CdkVirtualScrollViewport, ScrollingModule } from '@angular/cdk/scrolling';
import { BelieverApi } from '../../core/api/believers/believer.api';
import type {
  BelieverListItem,
  BelieverSearchQuery,
} from '../../core/api/believers/believer.models';
import { toMessage } from '../../core/errors/to-message';
import { FormOverlayComponent } from '../../shared/form-overlay/form-overlay.component';
import { ConfirmDialogService } from '../../shared/confirm-dialog/confirm-dialog.service';
import { ContextMenuService } from '../../shared/context-menu/context-menu.service';
import type { ContextMenuItem } from '../../shared/context-menu/context-menu.types';
import { IconComponent } from '../../shared/icon/icon.component';
import { CellTooltipDirective } from '../../shared/cell-tooltip/cell-tooltip.directive';
import { NarrowInputDirective } from '../../shared/directives/narrow-input.directive';
import { BelieverEditFormComponent } from './believer-edit-form.component';
import { BELIEVER_COLUMNS, type BelieverColumnDef } from './believer-columns';

const ROW_HEIGHT = 26;

/** 一批載入的筆數（2026-08-31，捲到底自動續載）。與報名維護同值，兩頁的續載節奏一致。 */
const PAGE_SIZE = 200;

/** 距離底部多少 px 就預先載下一批。 */
const LOAD_MORE_THRESHOLD_PX = 260;

@Component({
  selector: 'app-believers-page',
  imports: [
    ReactiveFormsModule,
    ScrollingModule,
    FormOverlayComponent,
    BelieverEditFormComponent,
    IconComponent,
    CellTooltipDirective,
    NarrowInputDirective,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './believers-page.html',
  styleUrl: './believers-page.scss',
})
export class BelieversPage {
  private readonly api = inject(BelieverApi);
  private readonly fb = inject(FormBuilder);
  private readonly confirmDialog = inject(ConfirmDialogService);
  private readonly menu = inject(ContextMenuService);

  @ViewChild(BelieverEditFormComponent) protected editFormRef?: BelieverEditFormComponent;
  @ViewChild('vp') protected vp?: CdkVirtualScrollViewport;
  @ViewChild('headerInner') protected headerInner?: ElementRef<HTMLElement>;

  /** **已載入**的批次（累積）；差額看 hasMore。 */
  protected readonly results = signal<BelieverListItem[]>([]);
  protected readonly total = signal(0);
  protected readonly searching = signal(false);
  protected readonly loadingMore = signal(false);
  protected readonly hasMore = signal(false);
  private readonly nextPage = signal(1);
  /** 每次新搜尋遞增；續載回應對不上就整批丟棄。 */
  private searchToken = 0;
  /** 上次送出的查詢條件——續載要用同一組，不能重讀表單（使用者可能已經改過欄位）。 */
  private lastQuery: BelieverSearchQuery | null = null;
  protected readonly hasSearched = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly editTarget = signal<BelieverListItem | null>(null);
  protected readonly overlayOpen = signal(false);
  protected readonly editDirty = signal(false);

  protected readonly rowHeight = ROW_HEIGHT;
  protected readonly columns = BELIEVER_COLUMNS;

  protected readonly gridTemplateColumns = computed<string>(() =>
    this.columns.map((c) => `${c.width}px`).join(' '),
  );
  protected readonly totalGridWidth = computed<number>(() =>
    this.columns.reduce((sum, c) => sum + c.width, 0),
  );

  protected readonly editTitle = computed(() =>
    this.editTarget() ? '編輯信眾' : '新增信眾',
  );

  protected readonly searchForm = this.fb.nonNullable.group({
    name: [''],
    phone: [''],
    hallName: [''],
    livingName: [''],
    deadName: [''],
  });

  protected async search(): Promise<void> {
    const raw = this.searchForm.getRawValue();
    const query: BelieverSearchQuery = {
      name: raw.name || null,
      phone: raw.phone || null,
      hallName: raw.hallName || null,
      livingName: raw.livingName || null,
      deadName: raw.deadName || null,
    };
    if (!query.name && !query.phone && !query.hallName && !query.livingName && !query.deadName) {
      this.errorMessage.set('請輸入搜尋條件');
      return;
    }
    this.searching.set(true);
    this.errorMessage.set(null);
    const token = ++this.searchToken;
    this.lastQuery = query;
    try {
      const resp = await this.api.search({ ...query, page: 1, pageSize: PAGE_SIZE });
      if (token !== this.searchToken) return;
      const total = resp.total ?? resp.items.length;
      this.results.set(resp.items);
      this.total.set(total);
      this.nextPage.set(2);
      this.hasMore.set(resp.items.length < total);
      this.hasSearched.set(true);
    } catch (err) {
      this.errorMessage.set(toMessage(err));
    } finally {
      this.searching.set(false);
    }
  }

  /** 捲到底時接下一批（累積進 results，不取代）。與報名維護同一套形狀，刻意保持可對照。 */
  private async loadMore(): Promise<void> {
    if (this.loadingMore() || this.searching() || !this.hasMore() || !this.lastQuery) return;
    this.loadingMore.set(true);
    const token = this.searchToken;
    const page = this.nextPage();
    try {
      const resp = await this.api.search({ ...this.lastQuery, page, pageSize: PAGE_SIZE });
      if (token !== this.searchToken) return;

      // 去重：別人同時新增信眾會讓 OFFSET 位移 ⇒ 同一 id 可能出現在兩批，
      // 而 *cdkVirtualFor 的 trackBy 遇到重複 key 會丟例外炸掉列表
      const known = new Set(this.results().map((r) => r.id));
      const fresh = resp.items.filter((r) => !known.has(r.id));
      if (fresh.length > 0) this.results.update((prev) => [...prev, ...fresh]);

      this.nextPage.set(page + 1);
      this.hasMore.set(resp.items.length >= PAGE_SIZE);
    } catch (err) {
      this.errorMessage.set(toMessage(err));
      this.hasMore.set(false);
    } finally {
      this.loadingMore.set(false);
    }
  }

  protected resetSearch(): void {
    this.searchForm.reset({
      name: '', phone: '', hallName: '', livingName: '', deadName: '',
    });
    this.results.set([]);
    this.total.set(0);
    this.nextPage.set(1);
    this.hasMore.set(false);
    this.lastQuery = null;
    this.hasSearched.set(false);
    this.errorMessage.set(null);
  }

  protected onViewportScroll(): void {
    if (!this.vp || !this.headerInner) return;
    const el = this.vp.getElementRef().nativeElement;
    this.headerInner.nativeElement.style.transform = `translateX(-${el.scrollLeft}px)`;

    if (el.scrollHeight - el.scrollTop - el.clientHeight < LOAD_MORE_THRESHOLD_PX) {
      void this.loadMore();
    }
  }

  protected trackRow = (_: number, item: BelieverListItem): string => item.id;

  protected startCreate(): void {
    this.editTarget.set(null);
    this.editDirty.set(false);
    this.overlayOpen.set(true);
  }

  protected startEdit(item: BelieverListItem): void {
    this.editTarget.set(item);
    this.editDirty.set(false);
    this.overlayOpen.set(true);
  }

  protected onOverlayClose(): void {
    this.overlayOpen.set(false);
    this.editTarget.set(null);
    this.editDirty.set(false);
  }

  protected onOverlaySubmit(): void {
    void this.editFormRef?.submit();
  }

  protected async onOverlaySaved(): Promise<void> {
    this.onOverlayClose();
    await this.search();
  }

  protected onEditDirtyChange(dirty: boolean): void {
    this.editDirty.set(dirty);
  }

  protected openRowMenu(event: MouseEvent, item: BelieverListItem): void {
    event.preventDefault();
    event.stopPropagation();
    this.menu.open<BelieverListItem>({
      origin: { x: event.clientX, y: event.clientY },
      items: this.buildMenuItems(),
      context: item,
    });
  }

  protected openRowMenuFromButton(button: HTMLElement, item: BelieverListItem): void {
    this.menu.open<BelieverListItem>({
      origin: button,
      items: this.buildMenuItems(),
      context: item,
    });
  }

  private buildMenuItems(): ContextMenuItem<BelieverListItem>[] {
    return [
      {
        id: 'edit',
        label: '編輯',
        icon: 'pencil',
        onClick: (item) => this.startEdit(item),
      },
      {
        id: 'delete',
        label: '刪除',
        icon: 'trash',
        danger: true,
        onClick: (item) => this.actionDelete(item),
      },
    ];
  }

  private async actionDelete(item: BelieverListItem): Promise<void> {
    const ok = await this.confirmDialog.ask({
      title: '刪除信眾',
      message: `將刪除信眾「${item.name}」，不可復原，確定？`,
      confirmLabel: '確認刪除',
      danger: true,
    });
    if (!ok) return;
    this.errorMessage.set(null);
    try {
      await this.api.remove(item.id);
      await this.search();
    } catch (err) {
      this.errorMessage.set(toMessage(err));
    }
  }
}
