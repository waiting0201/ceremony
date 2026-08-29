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
   * 走決策 11 的送印路徑（自己叫舊版列印對話框）而不是 Chromium 檢視器。undefined = 關閉。
   *
   * **per-machine，不是 per-click**：絕不做成「這次要用哪條路」的按鈕——那會讓客服永遠答不出
   * 「這張紙是哪條路印的」。
   *
   * ⚠️ **2026-08-29 起這是唯一入口，畫面上沒有開關了。** 原本報表預覽頁排障列有一顆
   * 「列印方式：檢視器／對話框」，但 B9 對照組量出兩條路徑**幾何不等價**（薦牌整份縮小、
   * 位置偏掉、要改橫印才對），而那顆鈕是 per-machine 持久化的 ⇒ 現場按一次就一直印歪，
   * 而且沒人知道自己按過。修好幾何之前，這條路只留給**印表機根本印不出來**的那種機器
   * （KYOCERA PA2000：走檢視器路徑列印鈕是灰的，決策 11 整條路就是為它而生），
   * 由我們遠端在這個檔案裡打開。細節見 docs/blueprints/print-channel-electron.md 決策 11。
   *
   * ⚠️ 一定要走 `mergeConfig` 寫入：v2.4.8 的教訓是出廠種子整包 assign 會把種子沒提到的
   * 本機欄位每次開機清掉（`printFormPreselect` 就中過一次）。止血／驗收用的開關必須活得比故障久。
   */
  printViaDialog?: boolean;

  /**
   * 「列印方式已一次性歸位」的標記——只為了把**舊版按鈕留下的殘值**掃掉。
   *
   * 拿掉 UI 開關本身救不了已經被切成「對話框」的機器：那個值寫在這個檔裡、活過重開機，
   * 而入口沒了就再也切不回來。所以升上這一版時無條件寫一次 `printViaDialog: false`，
   * 並用這個標記確保**只做一次**——否則我們日後為了 PA2000 手動打開的那個 true
   * 會在下次開機被自己清掉。
   */
  printPathResetV1?: boolean;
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
