import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import type { FormGroup } from '@angular/forms';
import { ConfirmDialogService } from '../../shared/confirm-dialog/confirm-dialog.service';
import type { ConfirmDialogConfig } from '../../shared/confirm-dialog/confirm-dialog.types';
import { PrepayPage } from './prepay-page';

/**
 * 回歸鎖（2026-08-29 客訴「載入預繳之後回到報名維護，可以打字的欄位就打不進去，要重開軟體」）。
 *
 * 根因是這頁的二次確認用了瀏覽器原生 `confirm()`：桌面版跑在 Electron，原生對話框是掛在視窗上的
 * 系統 modal，關掉之後鍵盤焦點不保證回到 web contents ⇒ 之後**整個 App**（不只這頁）都打不進字。
 * 全站其他頁一律走 ConfirmDialogService（純 DOM overlay，焦點不離開網頁），只有這頁是例外。
 * 見 docs/gotchas.md〈Electron 裡的原生 confirm()／alert() 會把鍵盤焦點吃掉〉。
 */
describe('PrepayPage（二次確認不得用原生 confirm）', () => {
  /** form / load 是 protected，測試用最小可用型別存取。 */
  type Probe = { form: FormGroup; load(): Promise<void> };
  const probe = (f: ComponentFixture<PrepayPage>): Probe => f.componentInstance as unknown as Probe;

  /** 讓 pending 的 promise chain 往前推進（每個 await 一輪）。 */
  const flushMicrotasks = () => new Promise<void>((r) => setTimeout(r));

  let httpMock: HttpTestingController;
  let dialogCalls: ConfirmDialogConfig[];
  let dialogAnswer: boolean;
  let nativeConfirm: ReturnType<typeof vi.spyOn>;

  async function open(): Promise<ComponentFixture<PrepayPage>> {
    const f = TestBed.createComponent(PrepayPage);
    f.detectChanges();
    httpMock
      .expectOne((r) => r.url.endsWith('/categories'))
      .flush({ items: [{ id: 'c1', title: '梁皇法會', sort: 1, children: [] }], total: 1 });
    await f.whenStable();
    return f;
  }

  beforeEach(() => {
    dialogCalls = [];
    dialogAnswer = true;
    TestBed.configureTestingModule({
      imports: [PrepayPage],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        {
          provide: ConfirmDialogService,
          useValue: {
            ask: (config: ConfirmDialogConfig) => {
              dialogCalls.push(config);
              return Promise.resolve(dialogAnswer);
            },
          },
        },
      ],
    });
    httpMock = TestBed.inject(HttpTestingController);
    nativeConfirm = vi.spyOn(window, 'confirm').mockReturnValue(true);
  });

  afterEach(() => httpMock.verify());

  it('按下執行載入：走共用對話框，不碰原生 confirm()', async () => {
    const f = await open();
    probe(f).form.patchValue({ sourceCeremonyId: 'c1', targetCeremonyId: 'c1' });

    const done = probe(f).load(); // 不能直接 await：載入請求要先 flush 才會回來
    await flushMicrotasks();

    expect(nativeConfirm).not.toHaveBeenCalled();
    expect(dialogCalls.length).toBe(1);
    expect(dialogCalls[0].message).toContain('是否載入');
    httpMock
      .expectOne((r) => r.url.endsWith('/prepay/load'))
      .flush({
        loaded: 1,
        skipped: 0,
        details: { fixedLoaded: 1, nonFixedLoaded: 0, carriedForwardPrepay: 0, filledGaps: [] },
      });
    await done;
  });

  it('對話框按取消：不送出載入請求', async () => {
    dialogAnswer = false;
    const f = await open();
    probe(f).form.patchValue({ sourceCeremonyId: 'c1', targetCeremonyId: 'c1' });

    await probe(f).load();

    expect(nativeConfirm).not.toHaveBeenCalled();
    expect(dialogCalls.length).toBe(1);
    httpMock.expectNone((r) => r.url.endsWith('/prepay/load'));
  });
});
