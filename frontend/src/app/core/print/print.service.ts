import { inject, Injectable } from '@angular/core';
import { AuthStore } from '../auth/auth.store';
import { ceremony, isElectron } from '../platform/electron';
import type { PrintFormState } from '../platform/electron';
import { BatchPrintService } from '../reports/batch-print.service';
import type { BatchPrintOptions } from '../reports/batch-print.service';
import { ReportApi } from '../api/reports/report.api';
import type { BatchReportRequest, SingleReportType } from '../api/reports/report.models';
import { openPdfInNewTab } from '../../shared/util/pdf';
import { UserFacingError } from '../errors/to-message';

/**
 * 列印的唯一入口。
 *
 * **形狀對齊舊系統**（SignupForm.cs）：程式產出 PDF → 開預覽視窗 → 使用者按列印鈕 →
 * Windows 原生列印對話框選印表機／份數／紙張／方向／頁面範圍。
 * 我們不記任何列印偏好，也不指定任何送印參數——那正是 v2.3.7／v2.3.8 客訴的來源。
 *
 * Electron：PDF 由主行程直接向 sidecar 串流取檔（不經 renderer），開在 Chromium PDF 檢視器視窗。
 * 瀏覽器（ng serve / 測試）：沒有這個能力，退回既有的「開新分頁，使用者自行列印」。
 *
 * 背景與決策見 docs/blueprints/print-channel-electron.md。
 */
@Injectable({ providedIn: 'root' })
export class PrintService {
  private readonly api = inject(ReportApi);
  private readonly batch = inject(BatchPrintService);
  private readonly auth = inject(AuthStore);

  /**
   * 單筆報表。Electron 走串流取檔（renderer 完全不碰 PDF）；瀏覽器才需要自己抓 blob。
   * 取檔失敗時主行程會把後端的中文訊息原樣帶回來（「找不到報名」等）。
   *
   * @param opts.debugGrid 薦牌**現場對位校正版**：同一筆資料再疊 1cm 刻度格線，用來量出實體
   *   牌位座真正的可用區（樣板照片量到的邊界不等於實印能用的邊界）。`type` 仍傳 `'tablet'`，
   *   紙張 SSoT 與 `X-Report-Page-Size` 才會照薦牌走。見 docs/blueprints/printing-reports.md。
   *   ⚠️ **2026-08-08 起沒有 UI 呼叫端**：右鍵選單那項已移除（量測工具不給客戶看），這條參數
   *   刻意留著並由 spec 鎖住，好讓現場需要時遠端協助直接打 API 或臨時把選單項加回來。
   * @returns 是否已開啟預覽視窗。
   */
  async printSingle(
    type: SingleReportType,
    signupId: string,
    opts: { debugGrid?: boolean } = {},
  ): Promise<boolean> {
    if (!isElectron()) {
      const pdf = await this.api.single(type, signupId, opts);
      openPdfInNewTab(pdf.blob);
      return true;
    }
    const grid = opts.debugGrid ? '&debugGrid=true' : '';
    return this.openInViewer(
      type,
      `/reports/${type}?signupId=${encodeURIComponent(signupId)}${grid}`,
    );
  }

  /**
   * 批次報表：建背景 job → 進度 overlay → 完成後把成品開在預覽視窗。
   *
   * 合併成單一 PDF（＝舊系統 CombinePDFs），不分段。卡紙時的續印由原生列印對話框的
   * 「頁面範圍」承接——預覽視窗還開著，再按一次列印鈕填頁碼即可。
   *
   * @returns 是否已開啟預覽視窗（使用者中途取消回 false）。
   */
  async printBatch(req: BatchReportRequest, opts: BatchPrintOptions = {}): Promise<boolean> {
    if (!isElectron()) {
      const pdf = await this.batch.run(req, opts);
      if (!pdf) return false;
      openPdfInNewTab(pdf.blob);
      return true;
    }

    // 只等渲染完成，不取檔——成品由主行程串流下載，數百 MB 也不會經過 renderer
    const rendered = await this.batch.render(req, opts);
    if (!rendered) return false;

    return this.openInViewer(req.reportType, `/reports/batch/jobs/${rendered.jobId}/file`);
  }

  /**
   * 列印 renderer 手上既有的 PDF（報表預覽頁）。
   * 該頁已經有全尺寸預覽，這裡只是把同一份 PDF 送進檢視器視窗好按原生列印。
   */
  async printBlob(type: SingleReportType, blob: Blob): Promise<boolean> {
    if (!isElectron()) {
      openPdfInNewTab(blob);
      return true;
    }
    const bytes = new Uint8Array(await blob.arrayBuffer());
    return this.report(await this.bridge().openPdfInViewer(type, bytes));
  }

  /** 開啟診斷紀錄所在資料夾。輔助功能，失敗不打斷使用者。 */
  async openPrintLog(): Promise<void> {
    await ceremony()
      ?.openPrintLogFolder()
      .catch(() => undefined);
  }

  /**
   * 自動選紙的現場開關（決策 9d）。非 Electron 或讀取失敗一律回 null，UI 就不顯示這一格。
   *
   * 這是「某些驅動被自動選紙碰過就會讓原生列印對話框卡死」的止血鍵——把原本只有環境變數
   * 的關閉手段變成寺方自己按得到的東西。見 docs/blueprints/print-channel-electron.md。
   */
  async printFormState(): Promise<PrintFormState | null> {
    return (
      (await ceremony()
        ?.getPrintFormState()
        .catch(() => null)) ?? null
    );
  }

  /**
   * 叫出 Windows 的「列印喜好設定」。失敗時把訊息丟給呼叫端顯示——這顆按鈕是排障用的，
   * 靜靜地沒反應比報錯更糟（現場會以為程式壞了）。
   */
  async openPrinterPreferences(): Promise<void> {
    const r = await this.bridge().openPrinterPreferences();
    if (!r.ok) throw new UserFacingError(r.error ?? '無法開啟列印喜好設定');
  }

  async setPrintFormEnabled(enabled: boolean): Promise<PrintFormState | null> {
    return (
      (await ceremony()
        ?.setPrintFormEnabled(enabled)
        .catch(() => null)) ?? null
    );
  }

  /**
   * 「不檢查紙張尺寸」開關（2026-09-06 使用者要求）。與上面那顆同一套作法：
   * 讀不到就回 null、UI 那一格不顯示，絕不讓一個排障開關拖垮列印頁。
   *
   * ⚠️ 用 `?.()` 的理由同 `printPath()`：舊版 bridge 沒有這個方法時是**同步** TypeError，
   * `.catch()` 掛不上去。
   */
  async setPrintFormIgnoreSize(ignore: boolean): Promise<PrintFormState | null> {
    const bridge = ceremony();
    if (!bridge?.setPrintFormIgnoreSize) return null;
    return (await bridge.setPrintFormIgnoreSize(ignore).catch(() => null)) ?? null;
  }

  /**
   * 目前走的是哪一條列印路徑（決策 11）。**唯讀**——2026-08-29 起沒有 setter，
   * 唯一入口是 `config.json` 的 `printViaDialog`（畫面上那顆切換鈕已移除，見該欄位註解）。
   * 非 Electron 或讀取失敗回 null，UI 就不顯示依賴它的那幾格——與 printFormState 同一套作法。
   */
  async printPath(): Promise<{ viaDialog: boolean } | null> {
    // ⚠️ 用 `?.()` 而不是 `?.getPrintPath()`：bridge 上**缺方法**是同步 TypeError，
    // `.catch()` 根本來不及掛上去 → 整個 ngOnInit 炸掉、整頁白掉。
    // 這一格只是排障開關，任何讀不到的情況都該安靜地不顯示，不該拖垮頁面。
    return (await ceremony()?.getPrintPath?.().catch(() => null)) ?? null;
  }

  /**
   * 中止卡住的列印對話框（決策 11 的止血鍵）。
   *
   * 回 false ＝ 本來就沒有對話框開著（也包含非桌面版與 bridge 缺方法）。
   * 與 printPath() 同一套 `?.()` 寫法：舊版桌面殼上缺這支方法是同步 TypeError。
   */
  async abortPrintDialog(): Promise<boolean> {
    const r = await ceremony()
      ?.abortPrintDialog?.()
      .catch(() => null);
    return r?.aborted === true;
  }

  /**
   * 列印位置校正頁（A4 直，兩個已知座標的十字）。
   *
   * ⚠️ 它走**與報表完全相同**的送印通道——這是刻意的，也是它有意義的前提：
   * 校正頁若走另一條路徑，量到的偏差就不是報表會遇到的偏差。
   */
  async printCalibrationSheet(): Promise<boolean> {
    return this.openInViewer('calibration', '/reports/calibration');
  }

  /** 預設印表機（名稱只給畫面顯示，雜湊才是校正檔的 key）。讀不到回 null。 */
  async defaultPrinter(): Promise<{ name: string | null; hash: string | null } | null> {
    return (await ceremony()?.getDefaultPrinter?.().catch(() => null)) ?? null;
  }

  /** 讀這台印表機的校正值（mm）。 */
  async calibration(printerHash: string): Promise<{ dxMm: number; dyMm: number } | null> {
    const r = await ceremony()
      ?.getCalibration?.(printerHash)
      .catch(() => null);
    return r?.calibration ?? null;
  }

  /**
   * 寫入校正值。正值＝內容往右／往下移；單軸夾在 ±10mm（超過代表病因不在校正層）。
   */
  async setCalibration(
    printerHash: string,
    dxMm: number,
    dyMm: number,
  ): Promise<{ dxMm: number; dyMm: number } | null> {
    const r = await ceremony()
      ?.setCalibration?.(printerHash, dxMm, dyMm)
      .catch(() => null);
    return r?.calibration ?? null;
  }

  private async openInViewer(type: SingleReportType | 'calibration', apiPath: string): Promise<boolean> {
    return this.report(await this.bridge().openReportInViewer(type, apiPath, this.token()));
  }

  /**
   * 失敗轉成例外，讓呼叫端沿用既有的錯誤提示流程。
   *
   * 用 UserFacingError 而不是原生 Error：主行程回的訊息（「尚未連線」、sidecar 的
   * DomainException message）本來就是寫給使用者看的，走原生 Error 會被 toMessage
   * 吞成「操作失敗，請稍後再試」。也不偽造 ApiError——status / errorCode 是假的。
   */
  private report(r: { ok: boolean; error?: string }): boolean {
    if (r.ok) return true;
    throw new UserFacingError(r.error ?? '列印失敗');
  }

  private bridge() {
    const b = ceremony();
    if (!b) throw new UserFacingError('列印功能僅在桌面版可用');
    return b;
  }

  private token(): string {
    return this.auth.token() ?? '';
  }
}
