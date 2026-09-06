// 決策 11 的送印路徑 —— 純函式部分（無 electron / fs / child_process 相依，可單元測試）。
//
// 背景：2026-08-15 現場實證——同一台 KYOCERA PA2000 GX、同一份 PDF，Adobe Reader 印得出來，
// 而 Chrome 與本程式都噴 0x80010105 且列印鈕呈灰色（＝完全印不出來）。
// ⇒ 印表機與驅動本身沒壞，壞的是「讀每使用者預設 DEVMODE → 轉 PrintTicket」那條路。
// Adobe 走的是「自帶一份設定 ＋ GDI 送印」的老路，與舊系統同機制——本路徑就是複刻它。
//
// ⚠️ 這一份與 print-form-core.ts 的 HELPER_RESULTS **刻意平行、不合併**：
// 那一份被 blockScope()（失敗印表機黑名單）、needsRestore()（還原 journal）、viewerTitle()
// 三個函式共用，語意全綁在「SetPrinter 寫每使用者預設 DEVMODE」那條路。把 printed / cancelled
// 塞進去，等於讓黑名單邏輯開始對一組它從沒設計過的值做判斷。
// （error 兩邊都有沒關係——parser 不同，不會互相汙染。）

/**
 * `Ceremony.PrintForm.exe print` 的 result 字彙。
 *
 * ⚠️ 跨語言契約：必須與 C# 的 `Ceremony.Domain.Reports.PrintDialogResults.All` 完全相同。
 * 兩邊沒有 codegen，各有一支「集合恰好等於這些值」的測試——改一邊就會讓另一邊紅。
 */
export const PRINT_RESULTS = [
  'printed',
  /** 使用者按了取消。**這不是錯誤**，不得顯示紅字。 */
  'cancelled',
  'no-default-printer',
  /**
   * PrintDlgW 自己失敗了（CommDlgExtendedError 非 0）——對話框根本沒開起來。
   * 現場出現它＝決策 11 的前提被推翻的訊號（我們挑舊版對話框的理由就是它不走 PrintTicket 轉換），
   * 要當成要查的訊號，不是重試的理由。
   */
  'dialog-failed',
  'render-failed',
  'driver-rejected',
  'error',
] as const;

export type PrintResult =
  | (typeof PRINT_RESULTS)[number]
  // 以下是 helper 根本沒跑（或我們自己擋下）的狀況，C# 端不會產生。
  | 'helper-missing'
  | 'helper-error'
  | 'skipped-not-windows'
  /** 已經有一個列印對話框開著。modal 疊 modal 只會讓現場搞不清楚在跟哪個講話。 */
  | 'helper-busy';

export interface PrintDialogOutcome {
  result: PrintResult;
  /** 對話框已經出現在螢幕上（helper 的第一行 NDJSON）。呼叫端就是靠它 resolve UI。 */
  shown?: boolean;
  formResult?: string;
  formTarget?: string;
  formKind?: number;
  /**
   * 表單與報表的尺寸差（`寬x高`，mm）。只有 `formResult` 是 `mismatch-applied` 時才有——
   * 「明知不符仍選用」是使用者授權的行為，但差多少必須留在紀錄裡（見 C# 的 SelectForm）。
   */
  formMismatchMm?: string;
  devmodeSource?: string;
  pages?: number;
  pageCount?: number;
  copies?: number;
  range?: string;
  /**
   * spooler 的 job id（`StartDoc` 的回傳值）。
   *
   * 有它 ⇒ 這份工作**確實進了 Windows 列印佇列**，之後沒吐紙就不是本程式的範圍；
   * 沒有它 ⇒ 連 spooler 都沒收到。這一刀是 2026-08-18「印表機沒有反應」客訴的第一個分岔點。
   */
  jobId?: number;
  dpi?: string;
  printablePx?: string;
  physicalPx?: string;
  offsetPx?: string;
  destRect?: string;
  /**
   * 另一個 fit 基準（整張紙而非可列印區）會給的矩形。
   *
   * 不送印，只診斷：B9 的候選根因③「Chromium fit 的到底是哪一個」靠它與 `destRect` 的差值分辨，
   * 而且是**同一次現場列印**就分得出來，不必再跑一輪。
   */
  destRectPhysical?: string;
  /** 頁面原始尺寸（PDF point），用來核對「送印的是不是我們以為的那張紙」。 */
  pagePt?: string;
  /** 這次把頁面順時針轉了幾次 90°。只會是 0 或 1。 */
  rotate?: number;
  /**
   * 實際縮放百分比。
   *
   * **整條路上最值得看的一個數字**：選錯紙或少轉向造成的縮放會直接變成 42 或 58，
   * 不必問現場也查得出來。正常應該落在 100 附近（fit 到剛好的紙）。
   */
  scalePct?: number;
  /** 驅動最後實際採用的紙張尺寸（mm）。`formResult` 說的是我們寫了什麼，這格說的是驅動用了什麼。 */
  paperMm?: string;
  /**
   * 驅動實際採用的紙跟這份報表要的紙對不對得上：`exact` / `rotated`（會自動轉，不是錯誤）/ `mismatch`。
   *
   * ⚠️ 1:1 之下 `mismatch` 就是**整份印在錯的位置**——沒有 fit 幫忙縮進紙裡遮掩過去。
   */
  paperMatch?: string;
  /** 表單名選不到時走了「自訂寬高」退路，值是實際給驅動的尺寸（例：`115x255mm`）。 */
  customSize?: string;
  /**
   * 這台印表機的不可列印邊界會不會吃到內容：`ok` / `tight` / `clipped`。
   *
   * ⚠️ `clipped` 的失敗模式是**靜默的**：PDF 完全正常、不會報錯，只有實體列印才看得出來
   * （2026-07-17「薦牌 5 位陽上只印出 3 位」就是這個）。1:1 送印之後這個風險比 fit 時代高，
   * 因為 fit 會把內容整體縮小置中、憑空多出約 0.9cm 的內縮。
   */
  marginRisk?: string;
  /** 這台印表機的不可列印邊界（mm）。 */
  marginMm?: string;
  /** 這台印表機的位置校正值（mm），沒校正時不出現。 */
  calMm?: string;
  /** 校正檔讀不到時的原因；讀得到就不出現。 */
  calResult?: string;
  /** 印表機名稱的雜湊（**原始名稱一律不寫**，見 design/security.md）。 */
  printerHash?: string;
  technology?: number;
  win32?: number;
  error?: string;
  ms?: number;
}

/** helper 的 print 子命令參數。 */
export function printDialogArgs(
  pdfPath: string,
  opts: {
    owner?: bigint | number | null;
    reportType?: string | null;
    noForm?: boolean;
    devmodeSource?: 'printer' | 'user' | 'none';
    /**
     * 送印縮放。**不傳＝helper 的預設 `actual`（1:1）**，那是唯一會用在正式送印上的模式。
     *
     * ⚠️ 其餘三個只給排障，**不得接上任何使用者可見的設定**——那是 v2.3.7／v2.3.8
     * 那三個軸（margins／scaleFactor／pageSize）的復活，代價是整份座標表作廢。
     */
    scale?: 'actual' | 'fit' | 'fitphysical' | 'stretch';
    /** 校正檔路徑；helper 依**使用者實際選中的印表機**查，查不到就當沒有校正。 */
    calibrationPath?: string | null;
    jobName?: string | null;
    /**
     * 自動選紙只比對表單名稱、**不檢查尺寸**（2026-09-06 使用者要求，預設關）。
     *
     * ⚠️ 打開之後紙張幾何以**驅動那張表單**為準，不是我們的 `ReportPageSizes`——
     * 選了表單就得把 dmPaperWidth/Length 歸零（決策 9a），自訂寬高那條退路也不再走。
     */
    ignoreSize?: boolean;
  } = {},
): string[] {
  const args = ['print', pdfPath];
  if (opts.owner) args.push('--owner', String(opts.owner));
  if (opts.reportType) args.push('--report', opts.reportType);
  if (opts.noForm) args.push('--no-form');
  if (opts.devmodeSource) args.push('--devmode-source', opts.devmodeSource);
  if (opts.scale) args.push('--scale', opts.scale);
  if (opts.calibrationPath) args.push('--calibration', opts.calibrationPath);
  if (opts.jobName) args.push('--job-name', opts.jobName);
  if (opts.ignoreSize) args.push('--ignore-size');
  return args;
}

/**
 * 解析 helper 的一行 NDJSON。
 *
 * **永不丟例外**：驅動或 runtime 有時會往 stdout 吐與我們無關的雜訊，
 * 而這條路上唯一比「列印失敗」更糟的是「主行程因為一行看不懂的字而崩潰」。
 * 看不懂就回 null，呼叫端當那一行不存在。
 */
export function parsePrintLine(line: string): Partial<PrintDialogOutcome> | null {
  const trimmed = line.trim();
  if (!trimmed || !trimmed.startsWith('{')) return null;

  let parsed: unknown;
  try {
    parsed = JSON.parse(trimmed);
  } catch {
    return null;
  }
  if (typeof parsed !== 'object' || parsed === null) return null;

  const o = parsed as Record<string, unknown>;
  const out: Partial<PrintDialogOutcome> = {};

  if (o['event'] === 'dialog-shown') out.shown = true;

  if (typeof o['result'] === 'string') {
    // 未知的 result 一律退成 error 而不是原樣放行——否則 UI 會拿到一個沒人處理的字串。
    out.result = (PRINT_RESULTS as readonly string[]).includes(o['result'])
      ? (o['result'] as PrintResult)
      : 'error';
  }

  for (const k of ['formResult', 'formTarget', 'formMismatchMm', 'devmodeSource', 'range', 'dpi',
    'printablePx', 'physicalPx', 'offsetPx', 'destRect', 'destRectPhysical', 'pagePt',
    'paperMm', 'paperMatch', 'customSize', 'marginRisk', 'marginMm',
    'calMm', 'calResult', 'printerHash', 'error'] as const) {
    if (typeof o[k] === 'string') out[k] = o[k] as string;
  }
  for (const k of ['formKind', 'pages', 'pageCount', 'copies', 'technology', 'win32', 'ms',
    'jobId', 'rotate', 'scalePct'] as const) {
    if (typeof o[k] === 'number') out[k] = o[k] as number;
  }

  return out;
}

/**
 * 寫進診斷紀錄的欄位（白名單）。
 *
 * ⚠️ **印表機的原始名稱一律不寫**——與既有 logFields 同一條規則（見 design/security.md）：
 * 那是使用者環境的識別資訊，診斷用雜湊或「default/other」就夠了。
 */
export function printDialogLogFields(o: PrintDialogOutcome): Record<string, unknown> {
  const f: Record<string, unknown> = { path: 'dialog', printResult: o.result };
  for (const k of ['formResult', 'formTarget', 'formKind', 'formMismatchMm', 'devmodeSource',
    'pages', 'pageCount',
    'copies', 'range', 'dpi', 'printablePx', 'physicalPx', 'offsetPx', 'destRect',
    'destRectPhysical', 'pagePt', 'rotate', 'scalePct', 'paperMm', 'paperMatch',
    'customSize', 'marginRisk', 'marginMm', 'calMm', 'calResult', 'printerHash',
    'technology', 'win32', 'error', 'ms', 'jobId'] as const) {
    if (o[k] !== undefined) f[k] = o[k];
  }
  return f;
}

/**
 * 給使用者看的訊息；null ＝ 不是錯誤，不要顯示任何東西。
 *
 * `cancelled` 回 null 是本函式存在的主要理由：使用者自己按取消卻跳一條紅字，
 * 是最容易讓人以為「程式壞了」的假警報。
 */
export function printDialogMessage(result: PrintResult): string | null {
  switch (result) {
    case 'printed':
    case 'cancelled':
      return null;
    case 'no-default-printer':
      return '找不到可用的印表機，請先在 Windows 設定一台';
    case 'helper-busy':
      return '已有列印對話框開著，請先完成或取消';
    case 'helper-missing':
    case 'skipped-not-windows':
      return '此電腦無法使用列印功能';
    case 'dialog-failed':
      return '無法開啟列印視窗，請改用「下載」後以 Adobe Reader 列印，並通知我們';
    case 'render-failed':
      return '報表內容讀取失敗，請重新產生後再試';
    case 'driver-rejected':
      return '印表機拒絕了這次列印，請改用「下載」後以 Adobe Reader 列印';
    default:
      return '列印失敗，請稍後再試';
  }
}

/**
 * 送印結束後（helper 行程退出）要給使用者看的那一行。`null` ＝ 什麼都不要顯示。
 *
 * **為什麼需要它**（2026-08-18 現場回報「按了列印，印表機沒有反應」）：
 * 這條路徑在 `dialog-shown` 就 resolve UI（決策 8 的守法），所以**對話框之後的一切結果
 * 原本只進診斷紀錄**——printed / driver-rejected / render-failed / error 在畫面上長得一模一樣，
 * 都是「什麼都沒發生」。現場只能回報「沒有反應」，而那四種的下一步完全不同。
 *
 * 這裡刻意把成功也講出來，而且措辭是「**已送出到印表機佇列**」不是「已列印」：
 * 我們能保證的只到 spooler 為止。這一刀正是現場最需要的——
 * 「我們沒送出去」與「送出去了但印表機沒吐紙」是兩條完全不同的排障路線。
 *
 * ⚠️ 顯示它**不得**讓 UI 進入等待狀態（列印鈕在 `dialog-shown` 就已經放開了）。
 * 這是事後告知，不是把 UI 綁回 spooler——後者正是決策 8 禁止的事。
 */
export function printDialogFinalMessage(o: PrintDialogOutcome): { ok: boolean; text: string } | null {
  if (o.result === 'cancelled') return null;

  if (o.result === 'printed') {
    const pages = typeof o.pages === 'number' && o.pages > 0 ? ` ${o.pages} 頁` : '';
    const job = typeof o.jobId === 'number' ? `（工作編號 ${o.jobId}）` : '';
    // 印出去了但紙沒自動選到，仍然要講——否則使用者要等紙印歪了才知道。
    const notice = printFormNoticeForDialog(o);
    const tail = notice ? `　⚠ ${notice}` : '';
    return {
      ok: true,
      text: `已送出${pages}到印表機佇列${job}。若印表機沒有動作，請開 Windows 的列印佇列看這筆工作的狀態${tail}`,
    };
  }

  // 失敗一律附上代碼：現場截一張圖就足以定位，不必再問一輪。
  const code = [o.result, o.win32 ? `win32=${o.win32}` : null].filter(Boolean).join(' ');
  return { ok: false, text: `${printDialogMessage(o.result) ?? '列印失敗'}（${code}）` };
}

/**
 * 自動選紙在**這條路徑**上的結果提示；`null` ＝ 不必說話。
 *
 * **為什麼需要**（2026-08-18 現場問「選對話框時也會自動選紙嗎？開著卻沒作用」）：
 * 會，但機制不同——舊路徑是開預覽視窗**之前**去寫每使用者預設 DEVMODE，
 * 新路徑是按下列印**當下**改我們自己帶進對話框的那份 copy（決策 11 的不變式：不碰共用狀態）。
 * 問題出在**回饋**：舊路徑選不到紙會把警語寫進預覽視窗標題（`viewerTitle`），
 * 新路徑的 `formResult` 卻只進診斷紀錄 ⇒ 使用者只看到「紙沒被選好」，完全不知道為什麼、
 * 也不知道該自己去對話框裡選。
 *
 * 文案沿用 `viewerTitle` 的原則：**不出現「DEVMODE」「PrintTicket」「驅動」這種字眼**，
 * 只講「現在該怎麼辦」。
 */
export function printFormNoticeForDialog(o: PrintDialogOutcome): string | null {
  const form = o.formTarget ? `「${o.formTarget}」` : '對應的';

  // ⚠️ 2026-09-02（S3）：paperMatch 優先於 formResult。
  // formResult 說的是「我們寫了什麼」，paperMatch 是**裝置實際採用**的紙（GetDeviceCaps 量的）。
  // 自訂寬高退路成功時 formResult 仍然是 not-listed／not-found，但紙其實已經對了——
  // 這時再叫使用者「自己去選紙」是錯的指示，而且會讓一個已經修好的問題看起來還在。
  if (o.paperMatch === 'exact' || o.paperMatch === 'rotated') return null;

  // 邊界吃到內容是**靜默**失敗（PDF 正常、印出來少一欄），所以它比「紙選錯」更需要當下講。
  if (o.marginRisk === 'clipped') {
    const margin = o.marginMm ? `（這台的邊界是 ${o.marginMm}mm）` : '';
    return `這台印表機的列印邊界會吃掉${form}最外側的內容${margin}——印出來可能會少一欄或缺字，請改用邊界較小的印表機，或通知我們調整版面`;
  }

  if (o.paperMatch === 'mismatch') {
    // 1:1 送印之下紙錯了就是整份印在錯的位置，沒有 fit 幫忙縮進紙裡遮掩過去 ⇒ 講重一點。
    const used = o.paperMm ? `（實際用的是 ${o.paperMm}mm）` : '';
    return `印表機用的紙不是${form}${used}，這樣會印在錯的位置——請在列印視窗改選正確的紙張`;
  }

  // 沒有 formResult ＝ 這次根本沒要求選紙（使用者關掉自動選紙，或沒帶 reportType）。
  if (!o.formResult || o.formResult === 'exact') return null;
  if (o.formResult === 'not-found') {
    return `這台印表機沒有${form}紙張設定，請在列印視窗自己選紙`;
  }
  if (o.formResult === 'not-listed') {
    // 表單建對了，只是驅動沒把它列進可選紙張 ⇒ 講「沒有這張紙」會讓現場去重建，白做。
    return `紙張${form}已建立但這台印表機沒有列出它（請在印表機內容→裝置設定做「表單至紙匣指派」），本次請在列印視窗自己選紙`;
  }
  if (o.formResult === 'mismatch') {
    return `紙張${form}的尺寸與報表不符、未自動選用（請依 IT 手冊重建），請在列印視窗自己選紙`;
  }
  if (o.formResult === 'mismatch-applied') {
    // 使用者自己開的開關 ⇒ 不是要他去補救什麼，而是提醒代價（超出那張表單的部分會被裁掉）。
    // 上面的 paperMatch 分支已經先擋掉「紙其實是對的」那些情況，走到這裡才是真的需要講。
    const diff = o.formMismatchMm ? `（差 ${o.formMismatchMm}mm）` : '';
    return `已選用紙張${form}，但它的尺寸與報表不符${diff}——依設定不檢查尺寸，超出紙張的內容會被裁掉`;
  }
  if (o.formResult === 'skipped-virtual') {
    // PDF／XPS 之類的虛擬印表機本來就沒有實體紙匣，不是故障 ⇒ 不用嚇使用者。
    return null;
  }
  return `這台印表機無法自動選紙，請在列印視窗自己選${form}紙張`;
}
