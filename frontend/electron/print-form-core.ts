// 列印前預選驅動自訂表單 —— 純函式部分（無 electron / fs / child_process 相依，可單元測試）。
//
// 為什麼要有這一層：見 docs/blueprints/print-channel-electron.md 決策 9。
// 舊系統在跳原生列印對話框前會用中文表單名比對驅動的紙張清單（SignupForm.cs:1770-1787），
// 新系統 v2.3.9 把這格拿掉了，於是六種報表都只能吃驅動的單一預設紙張。
// 真正的 Win32 呼叫在 Ceremony.PrintForm.exe，這裡只負責解析它的輸出與轉成 UI／log 用的形狀。

/**
 * helper 自己會回的結果；electron 端另有七種「helper 根本沒跑（或跑不完）」的結果，列在 FormResult。
 *
 * ⚠️ 這份清單是跨語言契約，與 C# 的 `PrinterFormPolicy.ToResult`、`PrintTicketPreflight.ToResult`
 * 以及 `PrinterContactPolicy` 的兩個常數一一對應
 * （少一個 → parseHelperOutput 把整包退成 helper-error）。
 */
const HELPER_RESULTS = [
  'exact',
  'mismatch',
  // 2026-09-06：名稱對上、尺寸不符，**但使用者開了「不檢查紙張尺寸」** ⇒ 照樣選用。
  // 與 exact 分開的理由見 C# 的 PrinterFormPolicy.ApplyIgnoringSize：對驅動做的事一樣，
  // 但一個是「量過、對的」，另一個是「知道不對、使用者授權」。合併就查不出下一次的「少一截」。
  'mismatch-applied',
  'not-found',
  // 2026-08-29 起：表單建好了、尺寸也對，但驅動沒把它列進可選紙張清單 ⇒ 我們拿不到表單 ID。
  // 與 not-found 的差別完全在「要叫現場做什麼」（建表單 vs 表單至紙匣指派）。
  // 見 C# 的 PrinterFormMatcher.FormMatch.NotListed。
  'not-listed',
  'skipped-virtual',
  // 2026-08-08 起：寫入前先做一次 DEVMODE → PrintTicket 轉換，轉不過（或檢查跑不起來）就不寫。
  // 見 C# 的 PrintTicketPreflight 與 docs/blueprints/print-channel-electron.md 決策 9c。
  'skipped-printticket-reject',
  'skipped-printticket-unavailable',
  // 2026-08-10 起：碰過會出事的印表機不再接觸；呼叫端不等了就不寫入。
  // 見 C# 的 PrinterContactPolicy 與 blueprint 決策 9d。
  'skipped-printer-blocked',
  'skipped-over-budget',
  'unchanged',
  'restored',
  'no-default-printer',
  'driver-rejected',
  'error',
] as const;

export type FormResult =
  | (typeof HELPER_RESULTS)[number]
  | 'helper-missing'
  | 'helper-error'
  | 'helper-timeout'
  | 'skipped-not-windows'
  | 'skipped-viewer-open'
  // 使用者自己在報表頁關掉了自動選紙（＝現場不必改環境變數就能止血的那個開關）
  | 'skipped-disabled'
  // 上一次的 helper 還沒結束。逾時後我們不再 kill 它（見 print-form.ts 的 run），
  // 所以要有一格表示「不疊第二個驅動呼叫上去」。
  | 'skipped-helper-busy'
  // 決策 11 的送印路徑開著。存在的理由只有一個：讓診斷紀錄講得出話。
  // 兩條路徑**必須互斥**——新路徑會自己帶一份 DEVMODE 進對話框，如果同時還讓 apply 去寫
  // 每使用者預設，就會變成兩套機制互相干擾，而那正是決策 11 要消滅的東西。
  | 'skipped-dialog-path';

/** DEVMODE 裡被我們動過的那幾格 + 印表機名稱，用於還原。 */
export interface RestoreSnapshot {
  kind: number;
  fields: number;
  w: number;
  h: number;
  /** 原始印表機名稱。**只寫還原 journal，不寫診斷紀錄**（見 logFields）。 */
  printer?: string;
}

export interface FormApplyResult {
  result: FormResult;
  /** 我們想要的表單名（不論找到與否）。 */
  form?: string;
  /** 命中的驅動表單 ID（dmPaperSize）。 */
  kind?: number;
  printerHash?: string;
  virtual?: boolean;
  /** 尺寸差，例 "-8.32x-5.76"（mm）。 */
  mismatchMm?: string;
  ms?: number;
  prev?: RestoreSnapshot;
  error?: string;
}

const SKIPPED_NOT_WINDOWS: FormApplyResult = { result: 'skipped-not-windows' };

export function skippedNotWindows(): FormApplyResult {
  return SKIPPED_NOT_WINDOWS;
}

/**
 * 解析 helper 的 stdout。**任何非預期輸入都回 helper-error，永不丟例外。**
 *
 * helper 的 exit code 一律是 0，成敗只看這裡的 result；所以這個函式是唯一的判讀點，
 * 壞掉的話整條列印會跟著壞——它必須是全域最保守的那一段程式。
 */
export function parseHelperOutput(stdout: string): FormApplyResult {
  try {
    // 取最後一行非空輸出：驅動有機會往 stdout 吐東西，我們自己的 JSON 一定在最後。
    const line = stdout
      .split('\n')
      .map((s) => s.trim())
      .filter(Boolean)
      .pop();
    if (!line) return { result: 'helper-error', error: 'empty output' };

    const raw = JSON.parse(line) as Record<string, unknown>;
    const result = raw['result'];
    if (typeof result !== 'string' || !(HELPER_RESULTS as readonly string[]).includes(result)) {
      return { result: 'helper-error', error: `unexpected result: ${String(result)}` };
    }

    const out: FormApplyResult = { result: result as FormResult };
    if (typeof raw['form'] === 'string') out.form = raw['form'];
    if (typeof raw['kind'] === 'number') out.kind = raw['kind'];
    if (typeof raw['printerHash'] === 'string') out.printerHash = raw['printerHash'];
    if (typeof raw['virtual'] === 'boolean') out.virtual = raw['virtual'];
    if (typeof raw['ms'] === 'number') out.ms = raw['ms'];
    if (typeof raw['error'] === 'string') out.error = raw['error'];

    const mismatch = raw['mismatchMm'] as { w?: unknown; h?: unknown } | undefined;
    if (mismatch && typeof mismatch.w === 'number' && typeof mismatch.h === 'number') {
      out.mismatchMm = `${mismatch.w}x${mismatch.h}`;
    }

    const prev = raw['prev'] as Record<string, unknown> | undefined;
    if (
      prev &&
      typeof prev['kind'] === 'number' &&
      typeof prev['fields'] === 'number' &&
      typeof prev['w'] === 'number' &&
      typeof prev['h'] === 'number'
    ) {
      out.prev = {
        kind: prev['kind'],
        fields: prev['fields'],
        w: prev['w'],
        h: prev['h'],
        ...(typeof prev['printer'] === 'string' ? { printer: prev['printer'] } : {}),
      };
    }

    return out;
  } catch (e) {
    return { result: 'helper-error', error: (e as Error).message };
  }
}

/**
 * 這次的結果要不要讓我們「以後不再碰」，以及範圍多大。
 *
 * - `printer`：這台印表機（用 printerHash 記帳）——驅動已經明確給過答案，再問一百次也一樣，
 *   而每問一次就多一次把 v4 驅動的設定模組叫起來的機會（2026-08-10 卡死客訴的來源）。
 * - `all`：整台機器停用預選——**逾時／helper 壞掉時我們不知道是哪台印表機**，
 *   而逾時正是最該停手的訊號（代表有個驅動呼叫卡在那裡）。寧可整台停掉自動選紙。
 * - `none`：驅動好好回答了（找不到同名表單、尺寸不符、虛擬印表機…），那是健康的失敗。
 *
 * ⚠️ `unchanged` / `exact` 不在此列：那是成功。`skipped-*`（我們自己決定跳過的）也不記帳，
 * 否則「另一個視窗開著」這種暫時狀態會被誤記成永久黑名單。
 */
export type BlockScope = 'none' | 'printer' | 'all';

const DRIVER_FAULT_RESULTS: readonly FormResult[] = [
  'skipped-printticket-reject',
  'skipped-printticket-unavailable',
  'driver-rejected',
  'error',
];

export function blockScope(r: FormApplyResult): BlockScope {
  if (r.result === 'helper-timeout' || r.result === 'helper-error') return 'all';
  if (!DRIVER_FAULT_RESULTS.includes(r.result)) return 'none';
  // 沒有 hash 就記不到那台頭上（helper 在拿到印表機名稱之前就失敗）——退成整台停用，
  // 不是不記：記不到又不停用，等於這道閘門對這條路徑完全失效。
  return r.printerHash ? 'printer' : 'all';
}

/**
 * helper 的 apply 子命令參數。
 *
 * `--budget-ms` 與 `--blocked` 的語意見 C# 的 `PrinterContactPolicy`：前者讓 helper 自己守住
 * 「呼叫端不等了就不寫入」（因為我們不再中途 kill 它），後者讓它在**任何驅動呼叫之前**就結束。
 */
export function applyArgs(
  reportType: string,
  budgetMs: number,
  blocked: readonly string[],
  ignoreSize = false,
): string[] {
  const args = ['apply', reportType, '--budget-ms', String(budgetMs)];
  if (blocked.length > 0) args.push('--blocked', blocked.join(','));
  // 2026-09-06 的「不檢查紙張尺寸」開關。旗標名與對話框路徑刻意相同（--ignore-size）：
  // 現場只記得自己開了一個開關，不會記得那台今天走的是哪條路。
  if (ignoreSize) args.push('--ignore-size');
  return args;
}

/**
 * 叫出 Windows 自己的「列印喜好設定」的 `rundll32` 參數（決策 9d 的排障 ④ 自動化）。
 *
 * **為什麼是這一支、而不是我們自己去修那份 DEVMODE**：壞掉的每使用者預設 DEVMODE 正是要被覆寫的
 * 東西，但「修它」得先讀它，讀本身就是一次對驅動的接觸——那正是 9d 決定不要再做的事。
 * `printui.dll` 這條路寫入的是 **Windows 自己的 UI**，使用者改一次紙按確定就覆寫掉了；
 * 而且萬一連這個視窗都開不起來或卡住，那本身就是「與本程式無關」的強證據（排障 ① 的分流）。
 *
 * ⚠️ **絕不能用 `shell: true`**：印表機名稱常見形式是 `\\PC-王小明\HP LaserJet 1020`，
 * 裡面有反斜線與空白，交給 shell 解析等於把使用者的印表機名餵進命令列語法。
 * 一律用參數陣列，並且只接受**從系統印表機清單拿到的名稱**（呼叫端負責比對）。
 *
 * @returns 參數陣列；名稱空白時回 null（沒有預設印表機就沒有東西可設定）。
 */
export function printerPrefsArgs(printerName: string | undefined | null): string[] | null {
  const name = printerName?.trim();
  if (!name) return null;
  return ['printui.dll,PrintUIEntry', '/e', '/n', name];
}

const DEFAULT_TITLE = '列印預覽 — 請按工具列的列印鈕';

/**
 * 對話框路徑的預設標題。
 *
 * ⚠️ 這一格是必要的，不是講究：對話框路徑的預覽頁把 Chromium 工具列藏掉了
 * （`viewer-page.ts` 的 `#toolbar=0`），所以 `DEFAULT_TITLE` 那句「請按工具列的列印鈕」
 * 會叫使用者去按一顆**看不到的鈕**。這個 bug 在 2026-09-02 翻預設之前只有 PA2000 那一台看得到。
 */
const DIALOG_PATH_TITLE = '列印預覽 — 請按上方的「列印」鈕';

/**
 * 檢視器視窗標題。**兩種「現場設定沒做對」的情況要讓使用者看得到**——
 * 標題列已經是既有的說明文字載體，不擋流程也不需要新 UI。
 *
 * 其餘結果（helper 沒跑起來、驅動拒絕、非 Windows）不警告：那不是使用者能處理的事，
 * 而且列印本身照常可用。
 */
export function viewerTitle(r: FormApplyResult): string {
  if (r.result === 'mismatch') {
    // 2026-08-06 起尺寸不符不再自動選（見 C# 的 PrinterFormPolicy），所以文案要同時講
    // 「沒幫你選」與「怎麼自救」——只說「請重建」會讓使用者以為這次還是選好了。
    return `列印預覽 — ⚠ 紙張「${r.form}」尺寸不符、未自動選用（請依 IT 手冊重建），請在列印對話框手動選紙`;
  }
  if (r.result === 'mismatch-applied') {
    // 使用者自己開了「不檢查紙張尺寸」⇒ 這不是故障，**不掛 ⚠**（掛了就會被當成又壞了）。
    // 但仍然要講，因為它會靜默裁掉超出表單的內容——標題是唯一在列印前看得到的載體。
    return `列印預覽 — 已選用紙張「${r.form}」（尺寸與報表不符，依設定不檢查）`;
  }
  if (r.result === 'not-found') {
    return `列印預覽 — ⚠ 印表機沒有「${r.form}」紙張設定，請在列印對話框手動選紙`;
  }
  if (r.result === 'not-listed') {
    // 表單是對的——**不要**叫他去重建，那正是 2026-08-29 之前這句話造成的白工。
    // 現場能做的兩件事：這次自己選紙（立刻可行），或做一次紙匣指派（一勞永逸）。
    // 「裝置設定」是驅動 UI 的固定字串，寫出來現場才找得到那一頁。
    return `列印預覽 — ⚠ 紙張「${r.form}」已建立但這台印表機沒有列出它（請在印表機內容→裝置設定做「表單至紙匣指派」），本次請在列印對話框手動選紙`;
  }
  if (
    r.result === 'skipped-printticket-reject' ||
    r.result === 'skipped-printticket-unavailable' ||
    r.result === 'skipped-over-budget'
  ) {
    // 使用者能做的事跟 not-found 一樣（手動選紙），所以不必區分；差別只寫進診斷紀錄。
    // 刻意不出現「PrintTicket」「驅動」「逾時」這種字眼——現場要看到的是「我現在該怎麼辦」。
    return `列印預覽 — ⚠ 這台印表機不支援自動選紙，請在列印對話框手動選「${r.form}」`;
  }
  if (r.result === 'skipped-printer-blocked') {
    // 這台印表機曾經在自動選紙時出事，我們已經永久不碰它（決策 9d）。這裡沒有表單名可講——
    // helper 在比對之前就結束了，那正是重點。
    return '列印預覽 — ⚠ 這台印表機已停用自動選紙，請在列印對話框手動選紙';
  }
  if (r.result === 'skipped-disabled') {
    // 使用者自己關的，不是異常 ⇒ 不掛 ⚠，但仍要說明為什麼紙沒被選好。
    return '列印預覽 — 自動選紙已關閉，請在列印對話框手動選紙';
  }
  if (r.result === 'skipped-viewer-open' || r.result === 'skipped-helper-busy') {
    return '列印預覽 — ⚠ 另一個列印視窗開著，本次未自動選紙，請在列印對話框手動選紙';
  }
  // 對話框路徑：自動選紙由 helper 在按下列印當下做（互斥不變式），這裡本來就沒有結果可講，
  // 而選不到紙的警語走 printFormNoticeForDialog 推到預覽頁上。標題只負責指對按鈕。
  if (r.result === 'skipped-dialog-path') return DIALOG_PATH_TITLE;
  return DEFAULT_TITLE;
}

/**
 * 併進診斷紀錄那一行 JSON 的欄位。
 *
 * ⚠️ 這是一份**白名單**，不是把 result 攤平——`prev.printer` 是印表機原始名稱，
 * 現場常見形式是 `\\PC-王小明\HP LaserJet 1020`，等於同時洩漏使用者姓名與內網主機名，
 * 而診斷紀錄是會被使用者整份傳回來的。要辨識機器用 printerHash 就夠了。
 * 見 docs/design/security.md。
 */
export function logFields(r: FormApplyResult): Record<string, unknown> {
  const out: Record<string, unknown> = { formResult: r.result };
  if (r.form !== undefined) out['formTarget'] = r.form;
  if (r.kind !== undefined) out['formKind'] = r.kind;
  if (r.mismatchMm !== undefined) out['formMismatchMm'] = r.mismatchMm;
  if (r.ms !== undefined) out['formMs'] = r.ms;
  if (r.virtual !== undefined) out['printerVirtual'] = r.virtual;
  if (r.printerHash !== undefined) out['printerHash'] = r.printerHash;
  if (r.error !== undefined) out['formError'] = r.error;
  return out;
}

/**
 * 只有真的動到驅動設定才需要記還原快照。
 *
 * 會寫入的結果有兩個：`exact`，以及 2026-09-06 起使用者開了「不檢查紙張尺寸」時的
 * `mismatch-applied`。其餘（`mismatch`／`skipped-virtual`／`not-found`／各種失敗）都只回報不寫入
 * （見 C# 的 `PrinterFormPolicy`）。helper 在不寫入時不回 `prev`，所以這裡的 `prev` 檢查是
 * 第二道保險，不是主要判準。
 *
 * ⚠️ **加新的「會寫入」結果時一定要回來改這裡**：漏掉的後果不是列印失敗，而是把一張
 * 已知尺寸不對的紙**永久留在使用者的每使用者預設 DEVMODE 裡**，外溢到 Word/Excel——
 * 而且沒有任何錯誤訊息。2026-09-06 加 `mismatch-applied` 時就差點漏掉。
 */
export function needsRestore(r: FormApplyResult): boolean {
  return (r.result === 'exact' || r.result === 'mismatch-applied') && r.prev !== undefined;
}

/** helper 的 restore 子命令參數。 */
export function restoreArgs(s: RestoreSnapshot): string[] {
  const args = ['restore', String(s.kind), String(s.fields), String(s.w), String(s.h)];
  if (s.printer) args.push(s.printer);
  return args;
}
