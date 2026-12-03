import {
  afterNextRender,
  ChangeDetectionStrategy,
  Component,
  computed,
  DestroyRef,
  effect,
  ElementRef,
  inject,
  Injector,
  OnInit,
  signal,
  ViewChild,
  viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  AbstractControl,
  FormBuilder,
  FormControl,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { Router } from '@angular/router';
import { CdkVirtualScrollViewport, ScrollingModule } from '@angular/cdk/scrolling';
import { SignupApi } from '../../core/api/signups/signup.api';
import type {
  SignupListItem,
  SignupSearchQuery,
} from '../../core/api/signups/signup.models';
import { CategoryApi } from '../../core/api/categories/category.api';
import type { CategoryNode } from '../../core/api/categories/category.models';
import type { SingleReportType } from '../../core/api/reports/report.models';
import { PrintService } from '../../core/print/print.service';
import { toMessage } from '../../core/errors/to-message';
import { IconComponent } from '../../shared/icon/icon.component';
import { ContextMenuService } from '../../shared/context-menu/context-menu.service';
import type { ContextMenuItem } from '../../shared/context-menu/context-menu.types';
import { ConfirmDialogService } from '../../shared/confirm-dialog/confirm-dialog.service';
import { SIGNUP_TYPES, SIGNUP_TYPE_WORSHIP, signupTypeLabel } from '../../shared/util/signup-type';
import { flattenCategories, type FlatCategory } from '../../shared/util/categories';
import { FormOverlayComponent } from '../../shared/form-overlay/form-overlay.component';
import { NumericInputDirective } from '../../shared/directives/numeric-input.directive';
import { CellTooltipDirective } from '../../shared/cell-tooltip/cell-tooltip.directive';
import {
  SignupEditFormComponent,
  type InsertAtContext,
  type SignupSavedEvent,
} from './signup-edit-form.component';
import { SignupSearchState, type SignupSearchFormSnapshot } from './signup-search-state';
import {
  computeAutoFitWidth,
  SIGNUP_AUTO_FIT_COLUMNS,
  SIGNUP_COLUMNS,
  SIGNUP_COL_MAX_WIDTH,
  SIGNUP_COL_MIN_WIDTH,
  type SignupColumnDef,
  type SignupColumnId,
} from './signup-columns';
import { fontOf, measureTextWidth } from '../../shared/util/text-width';

interface MenuContext {
  selectedRows: SignupListItem[];
  triggerRow: SignupListItem;
}

// 垂直捲軸右鍵子選單（對齊舊系統 Windows 原生捲軸選單）：offsetY＝點擊位置相對 viewport 頂端的 px。
interface ScrollMenuContext {
  offsetY: number;
}

const REPORT_TYPES: { value: SingleReportType; label: string }[] = [
  { value: 'datacard', label: '資料卡' },
  { value: 'receipt', label: '收據' },
  { value: 'tablet', label: '薦牌' },
  { value: 'text', label: '文牒' },
  // 普桌兩種紙（v2.7.3）：A4 給驅動 4 合 1 批次用，10.5×15 給單張小紙。見 SingleReportType。
  { value: 'worshipa4', label: '普桌（A4 四合一）' },
  { value: 'worship', label: '普桌（10.5×15 單張）' },
  { value: 'worshipcard', label: '普桌資料卡' },
];

const ROW_HEIGHT = 26;
const LS_COL_WIDTHS = 'ceremony.signupList.colWidths';

/**
 * 一批載入的筆數（2026-08-31，搭配捲到底自動續載）。
 *
 * 在此之前搜尋是「一次撈回全部符合條件的列」——實測模糊字「陳」命中 21,607 列，
 * DB 每次都做完整掃描 + 全量排序，法會期間三台同時搜尋就是三份全表掃描搶同一台 DB。
 * 加了 `FETCH NEXT` 之後 SQL Server 可以把 Full Sort 換成只維持 N 列的 Top-N Sort，
 * 這才是那 8 秒的主因。
 *
 * 200 而非後端舊文件寫的 50：續載下 pageSize 直接決定 round trip 次數，而每批都是一次重新掃描。
 */
const PAGE_SIZE = 200;

/** 可視範圍上下各多預抓幾列（≈半螢幕，捲動時不會一路看到佔位列）。 */
const PREFETCH_ROWS = 10;

/**
 * 捲動停多久才真的去補資料（ms）。
 *
 * 稀疏視窗下滑桿一次拖到底會掃過中間所有區段，不 debounce 就是一次拖曳打出數十個請求，
 * 而法會期間三台共用同一台 DB。停下來才發＝只補使用者真的停在的那一段。
 */
const SCROLL_SETTLE_MS = 120;

/** shift 範圍選取要補載超過這麼多列時，先問一次（那是好幾十趟往返）。 */
const CONFIRM_LOAD_ROWS = 1000;

/** 超過這個筆數的批次列印先跳確認，把筆數講出來（是確認不是阻擋）。 */
const CONFIRM_PRINT_THRESHOLD = 500;

/**
 * 「全部」模式下要被停用的搜尋條件控制項（值保留、只是不生效）。
 *
 * 2026-07-29 使用者指定：「全部」只解除**年份 / 法會 / 類型**這三個範圍限制，
 * 其餘條件（關鍵字、範圍 5 項、編號、固定編號）仍然生效、仍可按搜尋；
 * 取消勾選就回到原本選的年份 / 法會 / 類型。
 * isScope（範圍）是年份的修飾條件（Year >= 而非 =），年份鎖住時它無作用故一併停用。
 * 不含 isAll 本身；showAll（顯示完整表格）是欄位顯隱、與條件無關故不停用。
 */
const CONDITION_CONTROLS = [
  'year',
  'isScope',
  'ceremonyCategoryId',
  'signupType',
] as const;

interface EditOverlayState {
  signupId: string | null;
  fromSignupId: string | null;
  // 插入模式（右鍵「在此前插入」）：帶目標群組 + 插入位置編號，走 InsertShift（後續編號 +1 順移）。
  insertAt?: InsertAtContext | null;
}

@Component({
  selector: 'app-signup-list-page',
  imports: [
    ReactiveFormsModule,
    ScrollingModule,
    IconComponent,
    FormOverlayComponent,
    SignupEditFormComponent,
    NumericInputDirective,
    CellTooltipDirective,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './signup-list-page.html',
  styleUrl: './signup-list-page.scss',
})
export class SignupListPage implements OnInit {
  private readonly destroyRef = inject(DestroyRef);
  @ViewChild('vp') protected vp?: CdkVirtualScrollViewport;
  @ViewChild('headerInner') protected headerInner?: ElementRef<HTMLElement>;
  // signal query（非 @ViewChild）：overlay actions 列要即時反映表單狀態（列印資料卡的 disabled），
  // 傳統 @ViewChild 不是 reactive，OnPush + zoneless 下綁到模板不會即時更新。
  protected readonly editForm = viewChild(SignupEditFormComponent);

  protected readonly editOverlay = signal<EditOverlayState | null>(null);
  protected readonly editFormDirty = signal(false);

  /**
   * 關閉 overlay 時要不要跳「未儲存的變更」確認（2026-07-27）。
   * 純新增模式的未完成內容會存成草稿、下次開新增報名自動帶回（見 signup-draft-state.ts），
   * 資料不會不見 → 不需要攔人。編輯 / 代入新增 / 插入模式不做草稿，維持原本的確認。
   */
  protected readonly overlayGuardsDirty = computed<boolean>(() => {
    const o = this.editOverlay();
    return !!o && (!!o.signupId || !!o.fromSignupId || !!o.insertAt);
  });

  private readonly api = inject(SignupApi);
  private readonly categoryApi = inject(CategoryApi);
  private readonly print = inject(PrintService);
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly menu = inject(ContextMenuService);
  private readonly confirmDialog = inject(ConfirmDialogService);
  private readonly state = inject(SignupSearchState);
  // 自動欄寬要在表格畫出來之後才量得到字型 → afterNextRender 需要 injector（呼叫點已離開注入情境）
  private readonly injector = inject(Injector);

  protected readonly signupTypes = SIGNUP_TYPES;
  protected readonly reportTypes = REPORT_TYPES;
  protected readonly rowHeight = ROW_HEIGHT;

  // 自繪垂直捲軸（隱藏原生垂直捲軸）：原生捲軸的右鍵事件不會派送給網頁 JS，
  // 且 macOS 懸浮式捲軸寬度為 0，故無法攔截；改自繪才能跨平台支援「捲軸右鍵子選單」。
  private readonly vpQuery = viewChild<CdkVirtualScrollViewport>('vp');
  private readonly scrollTop = signal(0);
  private readonly viewportH = signal(0);
  protected readonly thumbHeight = computed(() => {
    const vh = this.viewportH();
    // 真總高度（含未載入的列）⇒ thumb 長度一開始就代表整份結果，不會邊捲邊縮
    const contentH = this.rows().length * this.rowHeight;
    if (contentH <= vh || vh === 0) return 0; // 內容未超出 → 不顯示捲軸
    return Math.max(24, (vh * vh) / contentH);
  });
  protected readonly thumbTop = computed(() => {
    const vh = this.viewportH();
    const contentH = this.rows().length * this.rowHeight;
    const maxScroll = Math.max(0, contentH - vh);
    if (maxScroll <= 0) return 0;
    return (this.scrollTop() / maxScroll) * (vh - this.thumbHeight());
  });
  protected readonly showScrollbar = computed(() => this.thumbHeight() > 0);
  protected readonly categories = signal<CategoryNode[]>([]);
  protected readonly flatCategories = computed<FlatCategory[]>(() =>
    flattenCategories(this.categories()),
  );

  /**
   * **稀疏視窗**（2026-09-02）：長度＝符合條件的真總數，未載入的槽是 `null`（畫面上是佔位列）。
   *
   * 捲軸與 `*cdkVirtualFor` 都吃這一份 ⇒ 搜尋一回來就有整份結果的高度，
   * 滑桿一次拉得到最後一筆、右鍵「底部」也真的跳到最後一筆（見 `scrollToEdge`）。
   * 取代 2026-08-31 的「已載入批次連續陣列」，理由見 blueprints/signup-management.md。
   */
  protected readonly rows = signal<readonly (SignupListItem | null)[]>([]);
  /** 符合條件的真總數（來自第一批的 COUNT）。 */
  protected readonly total = signal(0);
  /** 已載入（非 null）的筆數；rows 的快取計數，避免每次 O(n) 掃描。 */
  protected readonly loadedCount = signal(0);
  /** 已載入的列。選取 / 列印 / 欄寬量測一律只認這些，佔位列不算數。 */
  protected readonly loadedRows = computed<SignupListItem[]>(() =>
    this.rows().filter((r): r is SignupListItem => r !== null),
  );
  protected readonly loading = signal(false);
  /** 有頁在飛（捲到未載入的區段觸發）。 */
  protected readonly loadingMore = signal(false);
  /** 還有沒載入的列。 */
  protected readonly hasMore = computed(() => this.loadedCount() < this.total());
  /** 已取回的頁碼（1-based）；失敗的頁不進來 ⇒ 捲回去會再試一次。 */
  private loadedPages = new Set<number>();
  /** 飛行中的頁碼：同一頁不重複打。 */
  private readonly inflightPages = new Set<number>();
  /** 捲動 settle 的計時器（見 SCROLL_SETTLE_MS）。 */
  private scrollSettleTimer: ReturnType<typeof setTimeout> | null = null;
  /**
   * 每次「新搜尋」遞增，續載回應回來時比對；不相符就整批丟棄。
   * 沿用 signup-edit-form 的 believerSearchToken 模式。
   */
  private searchToken = 0;
  /**
   * 「選取符合條件的全部 N 筆」模式（Gmail 式）。
   *
   * 表頭 checkbox 刻意**不**悄悄變成「全部 21,607 筆」——那會讓使用者以為自己只選了看得到的那些。
   * 開啟後列印改送搜尋條件由後端重查（見 printSelected），刪除則被停用（見 buildMenuItems）。
   */
  protected readonly selectAllMatching = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly successMessage = signal<string | null>(null);
  protected readonly exporting = signal(false);
  protected readonly printing = signal(false);
  protected readonly hasSearched = signal(false);
  /** 關鍵字欄可否輸入＝範圍 5 項是否至少勾一個；預設全勾故初值 true。 */
  protected readonly keyEnabled = signal(true);

  /** 「全部」模式是否啟用（鏡射 form.isAll，供模板做樣式綁定；OnPush + zoneless 下 control.value 不是 reactive）。 */
  protected readonly allMode = signal(false);
  /** 進入「全部」模式前是否已搜尋過 → 決定取消勾選時要重查條件、還是回到未搜尋的空狀態。 */
  private searchedBeforeAll = false;

  /**
   * 顯示完整表格：**開軟體**一律不勾（2026-07-29 使用者指定）——
   * 原本記在 localStorage，勾過一次之後每次開軟體都是完整表格 → 改成不落磁碟。
   * 但同一次執行期間切到其他功能再回來要保持原樣（2026-07-31），
   * 故初值取自 SignupSearchState（記憶體 singleton，關閉 App 即消失）。
   */
  protected readonly showAll = signal(this.state.showAll());
  protected readonly columnWidths = signal<Record<string, number>>(loadColumnWidths());

  protected readonly selectedIds = signal<ReadonlySet<string>>(new Set());
  // shift 範圍選取的錨點：一般點擊 / 右鍵選列時更新，shift 點擊時不動（見 toggleRow）。
  private anchorIndex: number | null = null;
  /** 錨點成立當下的選取集合——shift 範圍以此為基準重算，讓範圍可縮小且不吃掉更早的選取。 */
  private anchorSelection: ReadonlySet<string> = new Set();

  protected readonly selectedCount = computed(() => this.selectedIds().size);
  protected readonly allSelected = computed(() => {
    const ids = this.selectedIds();
    const items = this.loadedRows();
    return items.length > 0 && items.every((r) => ids.has(r.id));
  });
  protected readonly anySelected = computed(() => this.selectedIds().size > 0);
  protected readonly partialSelected = computed(
    () => this.anySelected() && !this.allSelected(),
  );

  protected readonly visibleColumns = computed<SignupColumnDef[]>(() => {
    const all = this.showAll();
    return SIGNUP_COLUMNS.filter((c) => all || !c.toggleOnly);
  });

  protected readonly gridTemplateColumns = computed<string>(() => {
    const widths = this.columnWidths();
    return this.visibleColumns()
      .map((c) => `${widths[c.id] ?? c.width}px`)
      .join(' ');
  });

  protected readonly totalGridWidth = computed<number>(() => {
    const widths = this.columnWidths();
    return this.visibleColumns().reduce((sum, c) => sum + (widths[c.id] ?? c.width), 0);
  });

  protected readonly form = this.fb.nonNullable.group({
    // 「全部」：解除年份 / 法會 / 類型限制（三者值保留，取消勾選即還原）；其餘條件仍生效、仍可搜尋
    isAll: [false],
    year: [null as number | null, [Validators.min(1), Validators.max(999)]],
    isScope: [false],
    ceremonyCategoryId: [''],
    signupType: [-1],
    // 編號起迄（2026-07-31）：只填一端＝只查那一筆編號；兩端皆空＝不限編號
    numberStart: [null as number | null],
    numberEnd: [null as number | null],
    isFixedNumber: [false],
    // 範圍 5 項預設全勾（2026-07-28 使用者指定，刻意不同於舊系統的全不勾）：
    // 打關鍵字就能搜，不必先勾欄位；關鍵字欄因此一開始就是啟用狀態（見 keyEnabled 初值）
    searchKey: [''],
    scopeName: [true],
    scopeLivingName: [true],
    scopeDeadName: [true],
    scopePhone: [true],
    scopeRemark: [true],
  });

  /**
   * 批次列印起迄。2026-07-31 起兩端都非必填：只填一端＝該端當起也當迄，只印那一筆編號；
   * 兩端皆空才擋（groupValidator `atLeastOneNumber`，供列印鈕 disabled 綁定）。
   */
  protected readonly batchForm = this.fb.nonNullable.group(
    {
      numberStart: [null as number | null, [Validators.min(1)]],
      numberEnd: [null as number | null, [Validators.min(1)]],
      reportType: ['datacard' as SingleReportType, [Validators.required]],
    },
    { validators: atLeastOneNumber },
  );

  protected readonly signupTypeLabel = signupTypeLabel;

  constructor() {
    this.destroyRef.onDestroy(() => {
      if (this.scrollSettleTimer != null) clearTimeout(this.scrollSettleTimer);
    });
    effect(() => {
      try {
        localStorage.setItem(LS_COL_WIDTHS, JSON.stringify(this.columnWidths()));
      } catch {
        /* noop */
      }
    });
    // 選取狀態跨路由保留：每次變動同步到 SignupSearchState
    effect(() => {
      const ids = this.selectedIds();
      if (this.hasSearched()) {
        this.state.selectedIds.set(ids);
      }
    });
    // 自繪捲軸尺寸量測：viewport 出現或結果變動時重量，並以 ResizeObserver 追蹤版面/視窗縮放
    effect((onCleanup) => {
      const vp = this.vpQuery();
      this.rows(); // 依賴：結果變動後重新量測 thumb 大小
      if (!vp) return;
      const el = vp.getElementRef().nativeElement;
      const measure = () => {
        this.viewportH.set(el.clientHeight);
        this.scrollTop.set(el.scrollTop);
      };
      requestAnimationFrame(measure);
      const ro = new ResizeObserver(measure);
      ro.observe(el);
      onCleanup(() => ro.disconnect());
    });
  }

  ngOnInit(): void {
    void this.loadCategories();
    this.bindScopeKeyToggle();
    this.bindAllModeToggle();
    this.bindFormSnapshot();
    this.restoreFromState();
  }

  /**
   * 搜尋條件跨路由保留：**任何**條件變動就寫回快照，不必等按搜尋。
   * （只在 search() 存的話，勾了條件卻先切到別的功能再回來就會被還原成上次搜尋時的樣子。）
   * 還原時的 patchValue / enable / disable 一律帶 emitEvent: false，故不會反寫覆蓋自己。
   */
  private bindFormSnapshot(): void {
    this.form.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      this.state.form.set(this.form.getRawValue() as SignupSearchFormSnapshot);
    });
  }

  /**
   * 離開列表頁（改到修改/歷程頁，或切去其他功能）再返回時，
   * 由 SignupSearchState 還原上次的搜尋條件 + 結果。
   * 若 state 帶 stale flag（edit/create/delete 成功設定），重新查詢一次。
   */
  private restoreFromState(): void {
    const cached = this.state.form();
    if (!cached) return; // 第一次進入，無快取

    this.form.patchValue(cached, { emitEvent: false });
    // scope* 連動 key 啟用狀態
    const anyScope =
      cached.scopeName ||
      cached.scopeLivingName ||
      cached.scopeDeadName ||
      cached.scopePhone ||
      cached.scopeRemark;
    this.keyEnabled.set(anyScope);
    const keyCtrl = this.form.controls.searchKey;
    if (anyScope) keyCtrl.enable({ emitEvent: false });
    else keyCtrl.disable({ emitEvent: false });

    // 「全部」模式一併跨路由還原（含條件控制項的停用狀態）
    this.allMode.set(cached.isAll);
    this.searchedBeforeAll = this.state.searchedBeforeAll();
    this.applyAllMode(cached.isAll);

    if (this.state.stale()) {
      this.state.clearStale();
      void this.search();
      return;
    }

    this.rows.set(this.state.rows().slice());
    this.total.set(this.state.total());
    this.loadedCount.set(this.state.loadedCount());
    this.loadedPages = new Set(this.state.loadedPages());
    this.hasSearched.set(this.state.hasSearched());
    this.selectedIds.set(new Set(this.state.selectedIds()));
  }

  private saveToState(): void {
    this.state.form.set(this.form.getRawValue() as SignupSearchFormSnapshot);
    this.state.searchedBeforeAll.set(this.searchedBeforeAll);
    this.state.rows.set(this.rows());
    this.state.total.set(this.total());
    // 稀疏視窗連同「已經取回哪幾頁」一起存：從 edit / logs 頁回來時已載入的段落還在，
    // 也不會為了同一段再打一次 API
    this.state.loadedCount.set(this.loadedCount());
    this.state.loadedPages.set(new Set(this.loadedPages));
    this.state.hasSearched.set(this.hasSearched());
    this.state.selectedIds.set(this.selectedIds());
  }

  private bindScopeKeyToggle(): void {
    const update = () => {
      const v = this.form.getRawValue();
      const any =
        v.scopeName || v.scopeLivingName || v.scopeDeadName || v.scopePhone || v.scopeRemark;
      this.keyEnabled.set(any);
      const ctrl = this.form.controls.searchKey;
      if (any) {
        if (ctrl.disabled) ctrl.enable({ emitEvent: false });
      } else {
        if (!ctrl.disabled) ctrl.disable({ emitEvent: false });
        if (ctrl.value) ctrl.setValue('', { emitEvent: false });
      }
    };
    for (const name of [
      'scopeName',
      'scopeLivingName',
      'scopeDeadName',
      'scopePhone',
      'scopeRemark',
    ] as const) {
      this.form.controls[name].valueChanges
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe(update);
    }
  }

  /**
   * 「全部」勾選 → 立即以「不限年份 / 法會 / 類型」重查；取消勾選 → 立即用原本的三個條件重查還原。
   * 三個值全程保留在表單，只是在全部模式下被停用（getRawValue 仍讀得到）。
   */
  private bindAllModeToggle(): void {
    this.form.controls.isAll.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((on) => void this.onAllModeChanged(on));
  }

  private async onAllModeChanged(on: boolean): Promise<void> {
    this.allMode.set(on);
    this.applyAllMode(on);

    if (on) {
      this.searchedBeforeAll = this.hasSearched();
      await this.search();
      return;
    }

    if (this.searchedBeforeAll) {
      await this.search(); // 還原：用保留下來的條件重查
      return;
    }
    // 進全部模式前根本沒搜尋過 → 回到「請設定搜尋條件後點搜尋」的空狀態，不憑空跑一次無年份/法會/類型的查詢
    this.resetWindow(0);
    this.hasSearched.set(false);
    this.clearSelection();
    this.saveToState();
  }

  /** 全部模式：停用（而非清空）年份 / 法會 / 類型，讓「條件仍在、但此刻不生效」一目了然。 */
  private applyAllMode(on: boolean): void {
    for (const name of CONDITION_CONTROLS) {
      const ctrl = this.form.controls[name];
      if (on) ctrl.disable({ emitEvent: false });
      else ctrl.enable({ emitEvent: false });
    }
  }

  protected onViewportScroll(): void {
    if (!this.vp) return;
    const el = this.vp.getElementRef().nativeElement;
    if (this.headerInner) {
      this.headerInner.nativeElement.style.transform = `translateX(-${el.scrollLeft}px)`;
    }
    // 同步自繪垂直捲軸 thumb 位置
    this.scrollTop.set(el.scrollTop);
    this.viewportH.set(el.clientHeight);

    // 補資料掛在既有的 scroll handler 上，不另外加 listener——否則會與自繪捲軸的量測搶事件。
    // 稀疏視窗下「要載哪一段」由捲動位置決定（不再是只能往後接一批）。
    this.scheduleRangeLoad();
  }

  /** 捲動停下來才去補資料（見 SCROLL_SETTLE_MS）。 */
  private scheduleRangeLoad(): void {
    if (this.scrollSettleTimer != null) clearTimeout(this.scrollSettleTimer);
    this.scrollSettleTimer = setTimeout(() => {
      this.scrollSettleTimer = null;
      this.loadVisibleRange();
    }, SCROLL_SETTLE_MS);
  }

  /** 補上目前可視範圍（前後各多抓 PREFETCH_ROWS 列）所需的頁。 */
  private loadVisibleRange(): void {
    if (!this.vp) return;
    const el = this.vp.getElementRef().nativeElement;
    const first = Math.floor(el.scrollTop / this.rowHeight);
    const last = Math.ceil((el.scrollTop + el.clientHeight) / this.rowHeight);
    this.ensureRowRange(first - PREFETCH_ROWS, last + PREFETCH_ROWS);
  }

  /** 編號欄 ▲▼：對目標 control 做 ±1（下限 1），對齊舊系統 NumericUpDown。 */
  protected stepNumber(control: FormControl<number | null>, delta: number): void {
    if (control.disabled) return;
    const cur = control.value;
    const base = typeof cur === 'number' && Number.isFinite(cur) ? cur : 0;
    control.setValue(Math.max(1, base + delta));
    control.markAsDirty();
  }

  // ──────────── 自繪垂直捲軸互動 ────────────

  /** thumb 左鍵拖曳＝捲動。 */
  protected onThumbPointerDown(event: PointerEvent): void {
    if (event.button !== 0) return; // 只處理左鍵；右鍵交給 contextmenu
    event.preventDefault();
    event.stopPropagation(); // 避免觸發 track 的翻頁
    const startY = event.clientY;
    const startScroll = this.scrollTop();
    const range = this.viewportH() - this.thumbHeight();
    const max = this.maxScrollOffset();
    const onMove = (e: PointerEvent) => {
      if (range <= 0 || !this.vp) return;
      const next = clamp(startScroll + ((e.clientY - startY) / range) * max, 0, max);
      this.vp.scrollToOffset(next);
    };
    const onUp = () => {
      document.removeEventListener('pointermove', onMove);
      document.removeEventListener('pointerup', onUp);
    };
    document.addEventListener('pointermove', onMove);
    document.addEventListener('pointerup', onUp);
  }

  /** 點軌道空白處（非 thumb）＝往點擊方向翻一頁。 */
  protected onScrollbarPointerDown(event: PointerEvent, track: HTMLElement): void {
    if (event.button !== 0) return;
    const clickY = event.clientY - track.getBoundingClientRect().top;
    const dir = clickY < this.thumbTop() ? -1 : 1;
    this.scrollByOffset(dir * this.pageAmount());
  }

  /** 滑鼠滾輪移到捲軸上時仍能捲動內容。 */
  protected onScrollbarWheel(event: WheelEvent): void {
    event.preventDefault();
    this.scrollByOffset(event.deltaY);
  }

  /**
   * 右鍵點在自繪垂直捲軸上：開自訂捲動子選單（對齊舊 WinForms 原生捲軸選單）。
   * offsetY＝點擊位置相對軌道頂端（＝viewport 頂端）的 px，供「捲動到這裡」定位。
   */
  protected onScrollbarContextMenu(event: MouseEvent, track: HTMLElement): void {
    event.preventDefault();
    event.stopPropagation();
    this.menu.open<ScrollMenuContext>({
      origin: { x: event.clientX, y: event.clientY },
      items: this.buildScrollMenuItems(),
      context: { offsetY: event.clientY - track.getBoundingClientRect().top },
    });
  }

  private buildScrollMenuItems(): ContextMenuItem<ScrollMenuContext>[] {
    return [
      { id: 'scroll-here', label: '捲動到這裡', onClick: (c) => this.scrollHere(c.offsetY) },
      { id: 'sep-edge', label: '', divider: true, onClick: () => {} },
      { id: 'scroll-top', label: '頂端', onClick: () => this.scrollToEdge('top') },
      { id: 'scroll-bottom', label: '底部', onClick: () => this.scrollToEdge('bottom') },
      { id: 'sep-page', label: '', divider: true, onClick: () => {} },
      { id: 'page-up', label: '上一頁', onClick: () => this.scrollByOffset(-this.pageAmount()) },
      { id: 'page-down', label: '下一頁', onClick: () => this.scrollByOffset(this.pageAmount()) },
      { id: 'sep-line', label: '', divider: true, onClick: () => {} },
      { id: 'line-up', label: '向上捲動', onClick: () => this.scrollByOffset(-this.rowHeight) },
      { id: 'line-down', label: '向下捲動', onClick: () => this.scrollByOffset(this.rowHeight) },
    ];
  }

  private maxScrollOffset(): number {
    if (!this.vp) return 0;
    // 用 rows()（含未載入的佔位列）而非已載入筆數：這正是「底部＝最後一筆」成立的地方
    const total = this.rows().length * this.rowHeight;
    return Math.max(0, total - this.vp.getViewportSize());
  }

  private pageAmount(): number {
    return this.vp ? this.vp.getViewportSize() : 0;
  }

  private scrollHere(offsetY: number): void {
    if (!this.vp) return;
    const size = this.vp.getViewportSize();
    const frac = size > 0 ? offsetY / size : 0;
    this.vp.scrollToOffset(clamp(frac * this.maxScrollOffset(), 0, this.maxScrollOffset()));
  }

  private scrollToEdge(edge: 'top' | 'bottom'): void {
    if (!this.vp) return;
    this.vp.scrollToOffset(edge === 'top' ? 0 : this.maxScrollOffset());
  }

  private scrollByOffset(delta: number): void {
    if (!this.vp) return;
    const cur = this.vp.measureScrollOffset('top');
    this.vp.scrollToOffset(clamp(cur + delta, 0, this.maxScrollOffset()));
  }

  private async loadCategories(): Promise<void> {
    try {
      const resp = await this.categoryApi.list();
      this.categories.set(resp.items);
    } catch (err) {
      this.errorMessage.set(toMessage(err));
    }
  }

  private buildQuery(): SignupSearchQuery {
    const v = this.form.getRawValue();
    // 「全部」模式：只把年份 / 法會 / 類型放掉（搜尋與匯出 Excel 皆然），
    // 其餘條件照常送；三個值仍留在表單，取消勾選即還原（見 CONDITION_CONTROLS）
    const all = v.isAll;
    return {
      year: all ? null : (v.year ?? null),
      isScope: all ? false : v.isScope,
      ceremonyCategoryId: all ? null : v.ceremonyCategoryId || null,
      signupType: all ? -1 : v.signupType,
      // 只填一端＝只查那一筆編號（兩端補同值），兩端皆空＝不限編號
      numberStart: v.numberStart ?? v.numberEnd,
      numberEnd: v.numberEnd ?? v.numberStart,
      searchKey: v.searchKey?.trim() || null,
      scopeName: v.scopeName,
      scopeLivingName: v.scopeLivingName,
      scopeDeadName: v.scopeDeadName,
      scopePhone: v.scopePhone,
      scopeRemark: v.scopeRemark,
      isFixedNumber: v.isFixedNumber,
    };
  }

  protected async search(): Promise<void> {
    // 編號起迄填反了就直接擋下（與批次列印同一套訊息），否則 >=/<= 交集為空、看起來像「查無資料」
    const range = this.form.getRawValue();
    if (range.numberStart != null && range.numberEnd != null && range.numberEnd < range.numberStart) {
      this.errorMessage.set('編號錯誤');
      this.successMessage.set(null);
      return;
    }
    this.loading.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);
    this.hasSearched.set(true);
    const token = ++this.searchToken; // 讓還在飛的續載回應失效
    try {
      const resp = await this.api.search({ ...this.buildQuery(), page: 1, pageSize: PAGE_SIZE });
      if (token !== this.searchToken) return;
      // 真總數決定稀疏視窗的長度（＝捲軸能拉到的距離）；第一頁寫進最前面那 PAGE_SIZE 個槽
      this.resetWindow(resp.total ?? resp.items.length);
      this.writePage(1, resp.items);
      this.autoFitColumns(resp.items, 'fresh');
      this.selectedIds.set(new Set());
      this.selectAllMatching.set(false);
      this.clearAnchor(); // 結果換掉了，舊 index 對不上新資料
      this.saveToState();
    } catch (err) {
      this.errorMessage.set(toMessage(err));
    } finally {
      this.loading.set(false);
    }
  }

  /**
   * 依真總數重建稀疏視窗（全部 null）並清掉分頁記帳。
   *
   * 一併把 viewport 捲回頂端：新搜尋的第 0 列與舊結果的第 0 列無關，
   * 留在原本的 offset 會直接落在一段還沒載入的區間裡。
   */
  private resetWindow(total: number): void {
    this.loadedPages = new Set();
    this.inflightPages.clear();
    this.loadingMore.set(false);
    this.total.set(Math.max(0, total));
    this.loadedCount.set(0);
    this.rows.set(new Array<SignupListItem | null>(Math.max(0, total)).fill(null));
    this.vp?.scrollToOffset(0);
  }

  /**
   * 把一頁寫進稀疏視窗對應的槽位（第 p 頁 ⇒ 索引 (p-1)*PAGE_SIZE 起）。
   *
   * 不做跨頁去重：`trackBy` 已改為索引（見 `trackRow`），別台同時新增造成的 OFFSET 位移
   * 最多讓某一列在兩段各出現一次，不會再像 id trackBy 那樣直接把列表炸掉。
   */
  private writePage(page: number, items: SignupListItem[]): void {
    this.loadedPages.add(page);
    const start = (page - 1) * PAGE_SIZE;
    const next = this.rows().slice();
    // 別台同時新增會讓最後一頁比 COUNT 當下的預期長；把槽補出來而不是把資料丟掉
    while (next.length < start + items.length) next.push(null);
    let added = 0;
    for (let i = 0; i < items.length; i++) {
      if (next[start + i] === null) added++;
      next[start + i] = items[i];
    }
    this.rows.set(next);
    this.loadedCount.update((n) => n + added);
    if (this.total() < next.length) this.total.set(next.length);
    // 全選模式下新到的列也要一起選起來，否則畫面上會出現「沒打勾但其實會被印」的列
    if (this.selectAllMatching() && items.length > 0) {
      this.selectedIds.update((ids) => new Set([...ids, ...items.map((r) => r.id)]));
    }
  }

  /**
   * 取一頁進稀疏視窗。同一頁不重複打（`loadedPages` / `inflightPages`）；
   * 失敗的頁刻意不記入 `loadedPages` ⇒ 下次捲回這一段會再試一次。
   *
   * 使用者體感仍是「一次看得到全部」——這是刻意保留舊 WinForms 的動線，所以不做分頁列。
   */
  private async fetchPage(page: number): Promise<void> {
    if (page < 1) return;
    if (this.loading() || this.loadedPages.has(page) || this.inflightPages.has(page)) return;
    this.inflightPages.add(page);
    this.loadingMore.set(true);
    const token = this.searchToken;
    try {
      const resp = await this.api.search({ ...this.buildQuery(), page, pageSize: PAGE_SIZE });
      if (token !== this.searchToken) return; // 這頁屬於上一次搜尋，丟棄
      // total 只有第一頁有值（後端刻意不重算），這裡不能拿 null 蓋掉畫面上的筆數
      this.writePage(page, resp.items);
      this.autoFitColumns(resp.items, 'append');
      this.saveToState();
    } catch (err) {
      if (token !== this.searchToken) return;
      // 補載失敗不清掉已載入的內容，也不擋住之後再試
      this.errorMessage.set(toMessage(err));
    } finally {
      // token 不符時 inflight 已被 resetWindow 清空，再 delete 會誤刪新搜尋同號的那一頁
      if (token === this.searchToken) {
        this.inflightPages.delete(page);
        this.loadingMore.set(this.inflightPages.size > 0);
      }
    }
  }

  /** 確保 [startRow, endRow] 這一段所需的頁都在（或正在）載入。 */
  private ensureRowRange(startRow: number, endRow: number): void {
    for (const page of this.pagesFor(startRow, endRow)) void this.fetchPage(page);
  }

  /** [startRow, endRow] 這一段還缺哪幾頁（1-based，已載入與飛行中的不算）。 */
  private pagesFor(startRow: number, endRow: number): number[] {
    const len = this.rows().length;
    if (len === 0) return [];
    const lo = Math.max(0, Math.min(startRow, len - 1));
    const hi = Math.max(0, Math.min(endRow, len - 1));
    const pages: number[] = [];
    for (let pg = Math.floor(lo / PAGE_SIZE) + 1; pg <= Math.floor(hi / PAGE_SIZE) + 1; pg++) {
      if (!this.loadedPages.has(pg) && !this.inflightPages.has(pg)) pages.push(pg);
    }
    return pages;
  }

  protected resetForm(): void {
    this.form.reset({
      isAll: false,
      year: null,
      isScope: false,
      ceremonyCategoryId: '',
      signupType: -1,
      numberStart: null,
      numberEnd: null,
      isFixedNumber: false,
      searchKey: '',
      scopeName: true,
      scopeLivingName: true,
      scopeDeadName: true,
      scopePhone: true,
      scopeRemark: true,
    });
    this.form.controls.searchKey.enable({ emitEvent: false });
    this.keyEnabled.set(true);
    this.allMode.set(false);
    this.applyAllMode(false);
  }

  protected async exportExcel(): Promise<void> {
    if (this.exporting()) return;
    this.exporting.set(true);
    this.errorMessage.set(null);
    try {
      const { blob, fileName } = await this.api.exportExcel(this.buildQuery());
      downloadBlob(blob, fileName);
      this.successMessage.set(`已匯出 ${fileName}`);
    } catch (err) {
      this.errorMessage.set(toMessage(err));
    } finally {
      this.exporting.set(false);
    }
  }

  // ──────────── Column width persistence + resize ────────────

  protected widthOf(col: SignupColumnDef): number {
    return this.columnWidths()[col.id] ?? col.width;
  }

  protected startColumnResize(event: PointerEvent, col: SignupColumnDef): void {
    if (!col.resizable) return;
    event.preventDefault();
    event.stopPropagation();
    // 抓住指標：拖出視窗、或滑過上層元素時都還收得到 move，且握把的 hover 高亮不會中途消失
    const handle = event.currentTarget;
    if (handle instanceof Element) handle.setPointerCapture?.(event.pointerId);
    const startX = event.clientX;
    const startWidth = this.widthOf(col);
    const colId = col.id;

    const onMove = (ev: PointerEvent) => {
      const dx = ev.clientX - startX;
      const next = clamp(startWidth + dx, SIGNUP_COL_MIN_WIDTH, SIGNUP_COL_MAX_WIDTH);
      this.columnWidths.update((w) => ({ ...w, [colId]: next }));
    };
    const onUp = () => {
      document.removeEventListener('pointermove', onMove);
      document.removeEventListener('pointerup', onUp);
      document.body.style.cursor = '';
      document.body.style.userSelect = '';
    };
    document.addEventListener('pointermove', onMove);
    document.addEventListener('pointerup', onUp);
    document.body.style.cursor = 'col-resize';
    document.body.style.userSelect = 'none';
  }

  protected resetColumnWidths(): void {
    this.columnWidths.set({});
  }

  /**
   * 依搜尋結果重算 SIGNUP_AUTO_FIT_COLUMNS 的欄寬（表頭字 + 所有資料列取最寬），
   * 對齊舊系統 `DataGridViewAutoSizeColumnMode.AllCells`。
   *
   * 量測用 canvas measureText，字型從表頭元素取（資料列同字級、字重較細故覆寫為 400）；
   * 表格在 loading 期間不在 DOM 上，故排到下一次 render 之後才量。
   *
   * 兩種模式（2026-08-31 續載後）：
   * - `fresh`（新搜尋）＝照舊全量重算，**可以變窄**（維持「每次搜尋自動調整編號欄寬」）。
   * - `append`（續載）＝只量這一批新增的列，且與現值取 max，**只變寬不變窄**。
   *   兩個理由：捲動途中欄位在游標底下縮窄是最差的體感；每批都重量整份累積結果是 O(n²)。
   */
  private autoFitColumns(items: SignupListItem[], mode: 'fresh' | 'append' = 'fresh'): void {
    afterNextRender(
      () => {
        const header = this.headerInner?.nativeElement;
        if (!header) return; // 無結果時不畫表格 → 沒東西可量，維持原欄寬
        const labelFont = fontOf(header);
        const cellFont = fontOf(header, '400');

        const measure = (text: string, kind: 'label' | 'cell') =>
          measureTextWidth(text, kind === 'label' ? labelFont : cellFont);

        const next: Record<string, number> = {};
        for (const id of SIGNUP_AUTO_FIT_COLUMNS) {
          const col = SIGNUP_COLUMNS.find((c) => c.id === id);
          if (!col) continue;
          const width = computeAutoFitWidth(col, items, measure);
          if (width == null) continue; // 量不到（無 canvas context）→ 維持原欄寬
          next[id] =
            mode === 'append' ? Math.max(width, this.columnWidths()[id] ?? 0) : width;
        }
        if (Object.keys(next).length > 0) {
          this.columnWidths.update((w) => ({ ...w, ...next }));
        }
      },
      { injector: this.injector },
    );
  }

  // ──────────── Selection ────────────

  /**
   * 列選取。一般點擊＝toggle 該列並把它設為**錨點**；shift + 點擊＝選取「錨點 ~ 本列」整段。
   *
   * shift 以「錨點當下的選取狀態」為基準重算（`anchorSelection`），而非疊加到現有選取，
   * 所以可以反覆 shift 點擊調整範圍（含**縮小**）；錨點前既有的選取則完整保留。
   * 錨點在 shift 期間刻意不移動——移動的話第二次 shift 會從上一個終點再往外長，範圍只能變大。
   */
  protected toggleRow(item: SignupListItem, event: MouseEvent | null, index: number): void {
    // 在「全部符合條件」模式下動任何一列 ⇒ 退回一般的 id 集合模式。
    // 使用者對這種模式的通用預期就是如此，而且不退的話「已選全部 21,607 筆」會與畫面矛盾。
    this.selectAllMatching.set(false);
    const items = this.rows();
    if (event?.shiftKey && this.anchorIndex != null && this.anchorIndex < items.length) {
      const lo = Math.min(this.anchorIndex, index);
      const hi = Math.max(this.anchorIndex, index);
      const missing = this.pagesFor(lo, hi);
      if (missing.length > 0) {
        void this.selectRangeLoadingMissing(lo, hi, missing);
        return;
      }
      this.selectRange(lo, hi);
      return;
    }

    const next = new Set(this.selectedIds());
    next.has(item.id) ? next.delete(item.id) : next.add(item.id);
    this.selectedIds.set(next);
    this.setAnchor(index, next);
  }

  /**
   * 列首 checkbox 的點擊：與點列同一套邏輯（含 shift 範圍選取）。
   * 走 click 而非 change——change 的 event 沒有 shiftKey，checkbox 就永遠吃不到 shift。
   * preventDefault 讓勾選狀態一律由 `selectedIds` 經 `[checked]` 決定，避免 DOM 自行翻轉造成不同步。
   */
  protected onCheckboxClick(item: SignupListItem, event: MouseEvent, index: number): void {
    event.stopPropagation(); // 別讓列的 (click) 再處理一次
    event.preventDefault();
    this.toggleRow(item, event, index);
  }

  /** shift + 點列會觸發瀏覽器的文字範圍選取（整片反白）；在 mousedown 擋掉，click 階段照常選列。 */
  protected onRowMouseDown(event: MouseEvent): void {
    if (event.shiftKey) event.preventDefault();
  }

  /**
   * 表頭 checkbox：**只選已載入的列**，不會悄悄變成「全部符合條件的 N 筆」。
   *
   * 要選全部得再按一次「選取符合條件的全部 N 筆」（Gmail 式的兩段動作）。刻意如此：
   * 稀疏視窗下畫面上有一部分是還沒載入的佔位列，讓一個 checkbox 代表兩種完全不同的範圍，
   * 使用者按下列印時才會發現印出來的筆數跟預期不符。
   */
  protected toggleAll(): void {
    const wasAll = this.allSelected();
    this.selectAllMatching.set(false);
    const next = wasAll ? new Set<string>() : new Set(this.loadedRows().map((r) => r.id));
    this.selectedIds.set(next);
    this.clearAnchor(); // 全選/全不選後舊錨點已無意義，下一次 shift 需重新指定起點
  }

  /** 升級為「選取符合條件的全部 N 筆」：列印改由後端依搜尋條件重查。 */
  protected selectAllMatchingRows(): void {
    this.selectAllMatching.set(true);
    this.selectedIds.set(new Set(this.loadedRows().map((r) => r.id)));
    this.clearAnchor();
  }

  /** 從全選模式退回「只選已載入的那些」。 */
  protected selectLoadedOnly(): void {
    this.selectAllMatching.set(false);
    this.selectedIds.set(new Set(this.loadedRows().map((r) => r.id)));
    this.clearAnchor();
  }

  protected clearSelection(): void {
    this.selectAllMatching.set(false);
    this.selectedIds.set(new Set());
    this.clearAnchor();
  }

  /** 選取 [lo, hi]，以錨點當下的選取為基準重算（見 toggleRow）；未載入的槽跳過。 */
  private selectRange(lo: number, hi: number): void {
    const items = this.rows();
    const next = new Set(this.anchorSelection);
    for (let i = lo; i <= hi && i < items.length; i++) {
      const r = items[i];
      if (r) next.add(r.id);
    }
    this.selectedIds.set(next);
  }

  /**
   * shift 範圍跨過還沒載入的區段（拖滑桿跳過去的那些）：**先把那幾頁補齊再選**。
   *
   * 直接選會少選，而且畫面上看不出來——少選比多選危險得多（列印與刪除都吃這個集合）。
   * 補載超過 CONFIRM_LOAD_ROWS 列才先問一次：那是好幾十趟往返，法會期間 DB 是三台共用的。
   */
  private async selectRangeLoadingMissing(
    lo: number,
    hi: number,
    missing: number[],
  ): Promise<void> {
    const missingRows = Math.min(missing.length * PAGE_SIZE, hi - lo + 1);
    if (missingRows > CONFIRM_LOAD_ROWS) {
      const ok = await this.confirmDialog.ask({
        title: '選取範圍尚未載入',
        message:
          `這段範圍還有約 ${missingRows} 筆沒有載入，要先載入再選取嗎？\n` +
          '（取消＝只選這段裡已經載入的部分）',
        confirmLabel: '載入並選取',
      });
      if (!ok) {
        this.selectRange(lo, hi);
        return;
      }
    }
    const token = this.searchToken;
    for (const page of missing) {
      await this.fetchPage(page);
      if (token !== this.searchToken) return; // 中途重查 ⇒ 這些索引已無意義
    }
    this.selectRange(lo, hi);
  }

  private setAnchor(index: number, selection: ReadonlySet<string>): void {
    this.anchorIndex = index;
    this.anchorSelection = selection;
  }

  private clearAnchor(): void {
    this.anchorIndex = null;
    this.anchorSelection = new Set();
  }

  protected isSelected(id: string): boolean {
    return this.selectedIds().has(id);
  }

  protected toggleShowAll(): void {
    this.showAll.update((v) => !v);
    this.state.showAll.set(this.showAll()); // 跨路由保留（見 showAll 註解）
  }

  protected onHeaderCheckboxChange(input: HTMLInputElement): void {
    input.indeterminate = this.partialSelected();
  }

  // ──────────── Context menu ────────────

  protected openRowMenu(event: MouseEvent, item: SignupListItem, index: number): void {
    event.preventDefault();
    event.stopPropagation();
    if (!this.selectedIds().has(item.id)) {
      const next = new Set([item.id]);
      this.selectedIds.set(next);
      this.setAnchor(index, next); // 右鍵選中的那列同時成為 shift 範圍的起點
    }
    this.menu.open<MenuContext>({
      origin: { x: event.clientX, y: event.clientY },
      items: this.buildMenuItems(),
      context: this.menuContext(item),
    });
  }

  protected openRowMenuFromButton(button: HTMLElement, item: SignupListItem, index: number): void {
    if (!this.selectedIds().has(item.id)) {
      const next = new Set([item.id]);
      this.selectedIds.set(next);
      this.setAnchor(index, next);
    }
    this.menu.open<MenuContext>({
      origin: button,
      items: this.buildMenuItems(),
      context: this.menuContext(item),
    });
  }

  protected openBulkMenu(button: HTMLElement): void {
    const rows = this.selectedRows();
    if (rows.length === 0) return;
    this.menu.open<MenuContext>({
      origin: button,
      items: this.buildMenuItems(),
      context: {
        selectedRows: rows,
        triggerRow: rows[0],
      },
    });
  }

  private menuContext(triggerRow: SignupListItem): MenuContext {
    const rows = this.selectedRows();
    return {
      selectedRows: rows.length > 0 ? rows : [triggerRow],
      triggerRow,
    };
  }

  private selectedRows(): SignupListItem[] {
    const ids = this.selectedIds();
    return this.loadedRows().filter((r) => ids.has(r.id));
  }

  private buildMenuItems(): ContextMenuItem<MenuContext>[] {
    return [
      {
        id: 'add-from',
        label: '代入新增',
        icon: 'file-plus',
        enabledWhen: (ctx) =>
          ctx.selectedRows.length === 1 || { enabled: false, reason: '請先選擇 1 筆' },
        onClick: (ctx) => this.actionAddFrom(ctx.selectedRows[0]),
      },
      {
        id: 'insert-before',
        label: '在此前插入',
        icon: 'insert-above',
        enabledWhen: (ctx) =>
          (ctx.triggerRow.number != null) || { enabled: false, reason: '此列無編號可插入' },
        onClick: (ctx) => this.actionInsertBefore(ctx.triggerRow),
      },
      {
        id: 'move-number',
        label: '移動插入至…',
        icon: 'move-vertical',
        enabledWhen: (ctx) =>
          (ctx.selectedRows.length === 1 && ctx.selectedRows[0].number != null) || {
            enabled: false,
            reason: '請先選擇 1 筆有編號的資料',
          },
        onClick: (ctx) => this.actionMoveNumber(ctx.selectedRows[0]),
      },
      {
        id: 'edit',
        label: '修改資料',
        icon: 'pencil',
        enabledWhen: (ctx) =>
          ctx.selectedRows.length === 1 || { enabled: false, reason: '請先選擇 1 筆' },
        onClick: (ctx) => this.actionEdit(ctx.selectedRows[0]),
      },
      { id: 'sep-print', label: '', divider: true, onClick: () => {} },
      ...REPORT_TYPES.map((r) => buildPrintItem(r, (ctx) => this.actionPrint(r.value, ctx))),
      // 這裡曾有一項「列印薦牌（對位校正）」（薦牌 + 1cm 刻度格線的現場量測工具）。2026-08-08
      // 移除入口：它不是報表、不該出現在客戶的選單裡。**能力本身完整保留**在 PrintService /
      // ReportApi / 後端 debugGrid，要現場量測就遠端協助直接打
      // GET /api/v1/reports/tablet?signupId=...&debugGrid=true
      // （見 docs/blueprints/printing-reports.md「現場對位校正版」）。
      { id: 'sep-danger', label: '', divider: true, onClick: () => {} },
      {
        id: 'delete',
        label: '刪除資料',
        icon: 'trash',
        danger: true,
        enabledWhen: (ctx) => {
          // 全選模式下停用：actionDelete 是逐筆 await api.remove 的迴圈，對上萬筆等於
          // 上萬次序列 HTTP、無交易、無取消，中途失敗還會留下半刪狀態。
          // 刻意只擋新模式，既有的「勾選幾百筆再刪」不受影響。
          if (this.selectAllMatching()) {
            return { enabled: false, reason: '全選模式不支援刪除，請改用勾選' };
          }
          return ctx.selectedRows.length >= 1 || { enabled: false, reason: '請先選擇報名資料' };
        },
        onClick: (ctx) => this.actionDelete(ctx.selectedRows),
      },
      {
        id: 'logs',
        label: '瀏覽歷程',
        icon: 'history',
        enabledWhen: (ctx) =>
          ctx.selectedRows.length === 1 || { enabled: false, reason: '請先選擇 1 筆' },
        onClick: (ctx) => this.actionLogs(ctx.selectedRows[0]),
      },
    ];
  }

  // ──────────── Actions ────────────

  /**
   * 工具列「新增報名」。對齊舊 `SignupForm.btnNew_Click:76-90`——有選取列時把該列帶進新增表單
   * （＝代入新增，同一位信眾續報下一場的主要動線），沒選才是空白新增。
   *
   * ⚠️ 刻意偏離：舊版是 `selectedcount > 0` 就取 `SelectedRows[0]`；新系統多選是常態
   * （批次列印動輒選數百列），沿用會變成「隨機拿第一列代入」。故收斂為**恰好 1 筆才代入**，
   * 與右鍵「代入新增」的 `enabledWhen`（selectedRows.length === 1）同一條規則。
   * 用 `selectedRows()` 而非 `selectedIds()`：它會用 `loadedRows()` 過濾，搜尋換過後殘留的 id 自動失效。
   */
  protected openCreateOverlay(): void {
    const rows = this.selectedRows();
    if (rows.length === 1) {
      this.actionAddFrom(rows[0]);
      return;
    }
    this.editOverlay.set({ signupId: null, fromSignupId: null });
  }

  private actionAddFrom(item: SignupListItem): void {
    this.editOverlay.set({ signupId: null, fromSignupId: item.id });
  }

  /** 在此列前插入一筆新報名（該列與其後編號 +1 順移）。 */
  private actionInsertBefore(item: SignupListItem): void {
    if (item.number == null) return;
    this.editOverlay.set({
      signupId: null,
      fromSignupId: null,
      insertAt: {
        number: item.number,
        year: item.year,
        ceremonyCategoryId: item.ceremonyCategoryId,
        signupType: item.signupType,
      },
    });
  }

  /**
   * 「移動插入至…」：把既有的一筆移到同群組內的指定編號，中間區段自動 ±1 讓位。
   *
   * 與「在此前插入」的分工——那支是**新增一筆**（總筆數 +1、其後全部 +1），
   * 本支是**移位**（總筆數不變、只有起訖之間遞補，不留空號）。現場回報用插入做移位
   * 得「先插新的再刪舊的」，中間必留一個空號，故補這條路徑。
   *
   * 範圍檢查刻意**不在前端做**：列表顯示的是搜尋結果、不等於整個群組的編號範圍，
   * 前端自己判斷會誤擋；一律由後端在 applock 內判定並回帶「目前 N–M」的訊息。
   */
  private async actionMoveNumber(item: SignupListItem): Promise<void> {
    const current = item.number;
    if (current == null) return;

    const target = await this.confirmDialog.askNumber({
      title: '移動插入至…',
      message:
        `將 ${item.year} ${item.ceremonyTitle ?? ''} ${item.numberTitle ?? ''}-${current} ${item.name ?? ''}\n` +
        '移到指定編號，中間的編號會自動遞補（總筆數不變、不留空號）。',
      confirmLabel: '移動',
      numberInput: {
        label: '目標編號',
        initial: current,
        min: 1,
        hint: '只在同一年度／法會／報名類型內移動。',
      },
    });
    if (target == null || target === current) return;

    this.errorMessage.set(null);
    try {
      const moved = await this.api.moveNumber(item.id, target);
      await this.search();
      // 訊息刻意放在重查之後：search() 開頭會把 successMessage 清成 null，先設會被自己蓋掉。
      this.successMessage.set(
        `已移動至 ${moved.numberTitle ?? ''}-${moved.number}，中間編號已自動遞補`,
      );
    } catch (err) {
      this.errorMessage.set(toMessage(err));
    }
  }

  private actionEdit(item: SignupListItem): void {
    this.editOverlay.set({ signupId: item.id, fromSignupId: null });
  }

  protected goEditSelected(): void {
    const rows = this.selectedRows();
    if (rows.length !== 1) return;
    this.actionEdit(rows[0]);
  }

  protected onOverlaySubmit(): void {
    void this.editForm()?.submit();
  }

  /**
   * 存檔成功。列表一律重查（對齊舊 `NewSignupForm` 成功後呼叫 `signupForm.LoadSearchSignups()`）；
   * 是否關閉 overlay 由表單決定——新增類 `keepOpen=true`＝表單與已填資料原樣留著（2026-07-27 使用者指定）。
   */
  protected onOverlaySaved(e: SignupSavedEvent): void {
    if (!e.keepOpen) {
      this.editOverlay.set(null);
      this.editFormDirty.set(false);
    }
    void this.search();
  }

  protected onOverlayClose(): void {
    this.editOverlay.set(null);
    this.editFormDirty.set(false);
  }

  /**
   * overlay「取消」鈕（2026-07-21 使用者指定）：
   * 新增模式＝清成新的一筆（保留法會資料、不關閉表單、不跳頁）；
   * 編輯模式＝維持原本關閉 overlay 回列表。
   */
  protected onOverlayCancel(): void {
    if (this.editOverlay()?.signupId) {
      this.onOverlayClose();
    } else {
      this.editForm()?.resetBelow();
      this.editFormDirty.set(false);
    }
  }

  /** 列印剛新增那筆的資料卡（按鈕在 overlay actions 列、取消鈕左邊）。 */
  protected onPrintDataCard(): void {
    void this.editForm()?.printDataCard();
  }

  protected onEditFormDirtyChange(dirty: boolean): void {
    this.editFormDirty.set(dirty);
  }

  private actionLogs(item: SignupListItem): void {
    void this.router.navigateByUrl(`/signups/${item.id}/logs`);
  }

  private async actionDelete(items: SignupListItem[]): Promise<void> {
    const ok = await this.confirmDialog.ask({
      title: '刪除報名資料',
      message:
        items.length === 1
          ? `將刪除 ${items[0].year} ${items[0].ceremonyTitle ?? ''} ${items[0].numberTitle ?? ''}-${items[0].number} ${items[0].name ?? ''}，不可復原，確定？`
          : `將刪除 ${items.length} 筆報名資料，不可復原，確定？`,
      confirmLabel: '確認刪除',
      danger: true,
    });
    if (!ok) return;
    this.errorMessage.set(null);
    try {
      for (const item of items) await this.api.remove(item.id);
      await this.search();
      // 訊息刻意放在重查之後：search() 開頭會把 successMessage 清成 null，先設會被自己蓋掉
      // （2026-08-21 修：這句「已刪除…」自寫下來就從未真的顯示過）。同 actionMoveNumber。
      this.successMessage.set(`已刪除 ${items.length} 筆報名資料`);
    } catch (err) {
      this.errorMessage.set(toMessage(err));
    }
  }

  private async actionPrint(type: SingleReportType, ctx: MenuContext): Promise<void> {
    const items = ctx.selectedRows;
    if (items.length === 0 && !this.selectAllMatching()) return;
    // 全選模式一律走批次：已載入的可能只有 1 筆，但要印的是符合條件的全部
    if (items.length === 1 && !this.selectAllMatching()) {
      await this.printSingle(type, items[0]);
      return;
    }
    await this.printSelected(type, items);
  }

  private async printSingle(type: SingleReportType, item: SignupListItem): Promise<void> {
    if (this.printing()) return;
    this.printing.set(true);
    this.errorMessage.set(null);
    try {
      // PrintService 內部分流：Electron 開列印預覽視窗（送印由 Windows 原生對話框接手）、
      // 瀏覽器退回開新分頁
      const sent = await this.print.printSingle(type, item.id);
      if (sent) this.successMessage.set(`已開啟${reportTypeLabel(type)}列印預覽`);
    } catch (err) {
      this.errorMessage.set(toMessage(err));
    } finally {
      this.printing.set(false);
    }
  }

  private async printSelected(type: SingleReportType, items: SignupListItem[]): Promise<void> {
    if (this.printing()) return;

    // 「選取符合條件的全部 N 筆」：不送 id 陣列（可能上萬筆、且有 SQL 2100 參數上限），
    // 改送搜尋條件由後端重查。這是搜尋改成續載之後唯一能保證「印到全部」的路徑。
    const matchAll = this.selectAllMatching();
    const count = matchAll ? this.total() : items.length;

    if (count > CONFIRM_PRINT_THRESHOLD) {
      // 是確認不是阻擋：把筆數講出來，讓使用者自己決定要不要印這麼多
      const ok = await this.confirmDialog.ask({
        title: `列印${reportTypeLabel(type)}`,
        message: `將列印 ${count} 筆${reportTypeLabel(type)}，確定？`,
        confirmLabel: '開始列印',
      });
      if (!ok) return;
    }

    this.printing.set(true);
    this.errorMessage.set(null);
    try {
      // 走 job 版：渲染進度 overlay 由 BatchPrintService 負責；回 false 代表使用者取消
      const sent = await this.print.printBatch(
        matchAll
          ? { reportType: type, searchQuery: this.buildQuery() }
          : { reportType: type, signupIds: items.map((i) => i.id) },
        { detail: reportTypeLabel(type) },
      );
      if (!sent) return;
      this.successMessage.set(`已開啟 ${count} 筆${reportTypeLabel(type)}的列印預覽`);
    } catch (err) {
      this.errorMessage.set(toMessage(err));
    } finally {
      this.printing.set(false);
    }
  }

  private async printBatch(
    type: SingleReportType,
    numberStart: number,
    numberEnd: number,
  ): Promise<void> {
    if (this.printing()) return;
    this.printing.set(true);
    this.errorMessage.set(null);
    const q = this.form.getRawValue();
    try {
      const sent = await this.print.printBatch(
        {
          reportType: type,
          numberStart,
          numberEnd,
          year: q.year ?? null,
          ceremonyCategoryId: q.ceremonyCategoryId || null,
          signupType: q.signupType >= 0 ? q.signupType : null,
        },
        { detail: reportTypeLabel(type) },
      );
      if (!sent) return;
      const range = numberStart === numberEnd ? `${numberStart}` : `${numberStart}–${numberEnd}`;
      this.successMessage.set(`已開啟批次${reportTypeLabel(type)}列印預覽（編號 ${range}）`);
    } catch (err) {
      this.errorMessage.set(toMessage(err));
    } finally {
      this.printing.set(false);
    }
  }

  protected async submitBatchPrint(): Promise<void> {
    if (this.batchForm.invalid || this.printing()) return;
    const v = this.batchForm.getRawValue();
    // 只填一端＝該端當起也當迄，只印那一筆編號
    const start = v.numberStart ?? v.numberEnd;
    const end = v.numberEnd ?? v.numberStart;
    if (start == null || end == null) return;
    if (end < start) {
      this.errorMessage.set('編號錯誤');
      return;
    }
    await this.printBatch(v.reportType, start, end);
  }

  /**
   * **索引 trackBy**（2026-09-02 起）。稀疏視窗裡有 `null` 佔位列拿不出 id，
   * 而且別台同時新增造成的 OFFSET 位移會讓同一個 id 出現在兩段——用 id 當 key 會直接丟例外
   * 把整份列表炸掉。改用位置當 key：重複最多是某一列短暫出現兩次，不會壞掉。
   */
  protected trackRow = (index: number): number => index;
  protected trackCol = (_: number, col: SignupColumnDef): SignupColumnId => col.id;
}

/** 批次列印起迄：至少填一端（只填一端＝只印那一筆編號）。 */
function atLeastOneNumber(group: AbstractControl): ValidationErrors | null {
  const v = group.value as { numberStart: number | null; numberEnd: number | null };
  return v.numberStart == null && v.numberEnd == null ? { numberRequired: true } : null;
}

function buildPrintItem(
  spec: { value: SingleReportType; label: string },
  onClick: (ctx: MenuContext) => Promise<void>,
): ContextMenuItem<MenuContext> {
  return {
    id: `print-${spec.value}`,
    label: `列印${spec.label}`,
    icon: 'printer',
    enabledWhen: (ctx) => {
      if (ctx.selectedRows.length === 0) {
        return { enabled: false, reason: '請先選擇報名資料' };
      }
      // 「列印普桌」（普桌牌位）與收據／薦牌／文牒一律不檢查 SignupType——對齊舊系統
      // tsmiPrintWorship：選什麼印什麼（2026-07-18 客訴解鎖）。唯獨兩張資料卡互斥，見下。
      return dataCardGate(spec.value, ctx.selectedRows);
    },
    onClick,
  };
}

/**
 * 兩張資料卡（一般 / 普桌）依報名類型**互斥停用**（2026-08-15 使用者定案，見
 * docs/business-rules-implicit.md §16.2）。
 *
 * 為什麼只有這兩項要擋：兩者紙張同為 21×15cm、外觀相近，**印錯不易當場察覺**，
 * 而它們的版面其實完全不同（普桌資料卡左半是葫蘆牌位預覽）。
 * ⚠️ 2026-09-06 起兩者**共用同一張驅動表單「資料卡」**（同尺寸同紙匣），所以「印錯會印在
 * 錯的紙上」這個理由已經不成立——**但這條擋的理由本來就不是那個**，是版面錯了要重印。
 * 與 §16.1 新增報名那顆鈕同一套判斷。
 *
 * 為什麼不重蹈 2026-07-18 覆轍（當時因「右鍵常被鎖」客訴撤回全部 type-4 限制）：
 * 那版是**單向鎖**——非普桌選取時普桌類選項全灰，使用者會走到「什麼都印不了」的死路；
 * 這版是互斥，任何選取狀態下**永遠至少有一張資料卡可印**。
 *
 * 混選（普桌＋非普桌）刻意**兩項都不擋**：使用者明知在跨型別批次列印，回到 §16
 * 「別擋使用者的明示選擇」的立場。故條件用 `every` / `!some` 而非 `some` / `!every`。
 */
function dataCardGate(
  type: SingleReportType,
  rows: SignupListItem[],
): boolean | { enabled: false; reason: string } {
  const isWorship = (r: SignupListItem): boolean => r.signupType === SIGNUP_TYPE_WORSHIP;
  if (type === 'datacard' && rows.every(isWorship)) {
    return { enabled: false, reason: '普桌報名請改印「普桌資料卡」' };
  }
  if (type === 'worshipcard' && !rows.some(isWorship)) {
    return { enabled: false, reason: '非普桌報名請改印「資料卡」' };
  }
  return true;
}

function downloadBlob(blob: Blob, fileName: string): void {
  const url = URL.createObjectURL(blob);
  const a = document.createElement('a');
  a.href = url;
  a.download = fileName;
  document.body.appendChild(a);
  a.click();
  document.body.removeChild(a);
  setTimeout(() => URL.revokeObjectURL(url), 0);
}

function reportTypeLabel(type: SingleReportType): string {
  return REPORT_TYPES.find((r) => r.value === type)?.label ?? type;
}

function clamp(v: number, lo: number, hi: number): number {
  return Math.max(lo, Math.min(hi, v));
}

function loadColumnWidths(): Record<string, number> {
  try {
    const raw = localStorage.getItem(LS_COL_WIDTHS);
    if (!raw) return {};
    const parsed = JSON.parse(raw);
    if (typeof parsed !== 'object' || parsed === null) return {};
    const out: Record<string, number> = {};
    for (const [k, v] of Object.entries(parsed as Record<string, unknown>)) {
      if (typeof v === 'number' && v >= SIGNUP_COL_MIN_WIDTH && v <= SIGNUP_COL_MAX_WIDTH) {
        out[k] = v;
      }
    }
    return out;
  } catch {
    return {};
  }
}
