// %APPDATA%/Ceremony/config.json 讀寫 + 連線字串組裝（sidecar 方案 C：純文字 JSON）。
// 決策見 docs/design/security.md「Sidecar 模式 DB 認證決策」、infrastructure.md「Sidecar 模式設定流程」。
import { app } from 'electron';
import { promises as fs } from 'fs';
import path from 'path';
import crypto from 'crypto';

export interface CeremonyConfig {
  dbHost: string;
  dbPort: number;
  dbName: string;
  dbUser: string;
  dbPassword: string;
  /** 0 / undefined = 每次啟動動態指派空閒 port */
  apiPort?: number;
  /** 每機隨機 JWT 簽章 key（首次寫入產生）；不入 repo、僅存本機 user profile */
  jwtKey?: string;
  /**
   * 列印前要不要幫使用者預選驅動自訂表單（決策 9）。undefined = 開啟。
   *
   * 2026-08-10 加入：現場遇到「自動選紙把驅動弄卡」時，這是**使用者自己按得到**的止血開關
   * （報表預覽頁的「自動選紙」）。原本只有 `CEREMONY_PRINTFORM_EXE` 那個環境變數開關，
   * 寺方按不到，等於每次都要遠端協助。見 blueprint 決策 9d。
   */
  printFormPreselect?: boolean;
  /**
   * 自動選紙只比對表單名稱、**不檢查紙張尺寸**（2026-09-06 使用者要求）。undefined = 關閉。
   *
   * 現場的情境：驅動裡那張自訂表單的尺寸一時改不掉（或沒人有權限改），而每一份報表都要
   * 手動選紙。打開之後名稱對上就選用，代價是**超出那張表單的內容會被靜默裁掉**。
   *
   * ⚠️ 打開**不等於**「以我們設定的尺寸為主」——正好相反：選了表單就以表單的尺寸為準，
   * 自訂寬高那條退路也不再走（見 C# 的 PrinterFormPolicy.ApplyIgnoringSize）。
   * 與 `printFormPreselect` 是兩個獨立的軸：那個是「要不要選紙」，這個是「選紙時看不看尺寸」。
   */
  printFormIgnoreSize?: boolean;
  /**
   * **逃生口**：改回舊的 Chromium 檢視器送印路徑。undefined = 走對話框路徑（正式路徑）。
   *
   * ⚠️ **2026-09-02（S4）起預設路徑反過來了。** 在此之前是 `printViaDialog`（預設關閉、
   * 只給印不出來的機器打開）；現在對話框路徑是唯一的正式路徑，理由：
   * ① KYOCERA PA2000 走檢視器路徑列印鈕是灰的、完全印不出來
   * ② 只有自己掌握送印那一步，才可能做 1:1、每台校正、自訂紙張寬高這三件事
   * ③ 它不寫全域的每使用者預設 DEVMODE，不會外溢到 Word/Excel
   *
   * ⚠️ **為什麼換一個新 key 而不是把 `printViaDialog` 的預設翻過來**：
   * `resetPrintPathOnce()`（v2.6.0）已經在**每一台升過那一版的機器**上寫下了顯式的
   * `printViaDialog: false`，而顯式的 false 會打敗任何新預設。沿用舊 key 就得再寫一個
   * `printPathResetV2` 去把那個 false 掃掉——用同一個補丁修同一個補丁。換新 key 讓殘值問題
   * **結構上不存在**：舊 key 不再被讀，留在檔案裡的 true/false 都變成無害的死欄位。
   *
   * ⚠️ 這個開關**沒有畫面入口，也不會再有**。2026-08-29 下架「列印方式」切換鈕的教訓
   * （一個還沒證明等價的路徑不可以做成使用者按得到的持久化開關）在方向相反時同樣成立。
   * 需要切回去時由我們遠端改這個檔案。
   *
   * ⚠️ 一定要走 `mergeConfig` 寫入：v2.4.8 的教訓是出廠種子整包 assign 會把種子沒提到的
   * 本機欄位每次開機清掉。
   */
  printViaViewer?: boolean;
}

export function configDir(): string {
  return path.join(app.getPath('appData'), 'Ceremony');
}

export function configPath(): string {
  return path.join(configDir(), 'config.json');
}

/** 出廠預寫連線種子檔路徑：packaged 在 resources/，dev 在 build/。 */
function defaultConfigPath(): string {
  return app.isPackaged
    ? path.join(process.resourcesPath, 'default-config.json')
    : path.join(app.getAppPath(), 'build', 'default-config.json');
}

/**
 * 讀打包進安裝檔的出廠連線種子（build/default-config.json）。
 * 首次啟動無 %APPDATA% config.json 時，main 用它寫出 config 並跳過 /setup。
 * 缺檔 / 壞檔 / 無 dbHost → 回 null（main 退回 /setup 首次設定流程）。
 */
export async function readDefaultConfig(): Promise<Partial<CeremonyConfig> | null> {
  try {
    const raw = await fs.readFile(defaultConfigPath(), 'utf-8');
    const cfg = JSON.parse(raw) as Partial<CeremonyConfig>;
    return cfg.dbHost ? cfg : null;
  } catch {
    return null;
  }
}

export async function readConfig(): Promise<CeremonyConfig | null> {
  try {
    const raw = await fs.readFile(configPath(), 'utf-8');
    return JSON.parse(raw) as CeremonyConfig;
  } catch {
    return null; // 不存在 / 壞檔 → 視為首次啟動
  }
}

/** 寫入 config；缺 jwtKey 時自動產生並持久化（每機唯一，token 簽章一致）。 */
export async function writeConfig(cfg: CeremonyConfig): Promise<CeremonyConfig> {
  const withKey: CeremonyConfig = {
    ...cfg,
    jwtKey:
      cfg.jwtKey && cfg.jwtKey.length >= 32
        ? cfg.jwtKey
        : crypto.randomBytes(32).toString('base64'),
  };
  await fs.mkdir(configDir(), { recursive: true });
  await fs.writeFile(configPath(), JSON.stringify(withKey, null, 2), 'utf-8');
  return withKey;
}

/** 組 MSSQL 連線字串（對齊 infrastructure.md 範例）。 */
export function buildConnectionString(cfg: CeremonyConfig): string {
  const server = cfg.dbPort ? `${cfg.dbHost},${cfg.dbPort}` : cfg.dbHost;
  return (
    `Server=${server};Database=${cfg.dbName};User Id=${cfg.dbUser};Password=${cfg.dbPassword};` +
    `TrustServerCertificate=true;MultipleActiveResultSets=True`
  );
}
