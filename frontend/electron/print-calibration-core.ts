// 每台印表機的列印位置校正（S2）——純函式，與 C# 端的
// Ceremony.Domain.Reports.PrintCalibrationStore 是**同一份契約的兩個實作**。
//
// 為什麼兩邊各有一份：讀是 helper 做的（它才知道使用者在對話框裡真正選了哪一台印表機），
// 寫是「列印校正」那一頁做的（它在 Electron 這邊）。檔案格式必須一致，所以兩邊的行為
// 都由同一組規則描述，而且各自有測試鎖住（C# 在 PrintCalibrationTests，TS 在本檔的 spec）。

/** 單軸上限（mm）。與 C# 端的 PrintCalibration.LimitMm 必須相同。 */
export const CALIBRATION_LIMIT_MM = 10;

export interface Calibration {
  /** 正值＝內容往右移。 */
  dxMm: number;
  /** 正值＝內容往下移。 */
  dyMm: number;
}

export const NO_CALIBRATION: Calibration = { dxMm: 0, dyMm: 0 };

/**
 * 夾進合法範圍；NaN／Infinity／非數字一律當 0。
 *
 * 10mm 是刻意訂得小的：機械進紙誤差的量級是 1~2mm，需要超過 10mm 才對得準代表問題不在校正層
 * （多半是選錯紙或版面本身錯了），放行只會讓真正的病因更晚被發現。
 */
export function clampCalibration(c: Partial<Calibration> | null | undefined): Calibration {
  const clamp = (v: unknown): number =>
    typeof v === 'number' && Number.isFinite(v)
      ? Math.max(-CALIBRATION_LIMIT_MM, Math.min(CALIBRATION_LIMIT_MM, v))
      : 0;
  return { dxMm: clamp(c?.dxMm), dyMm: clamp(c?.dyMm) };
}

export function isZeroCalibration(c: Calibration): boolean {
  return c.dxMm === 0 && c.dyMm === 0;
}

function parseMap(json: string | null | undefined): Record<string, Calibration> {
  if (!json || !json.trim()) return {};

  let parsed: unknown;
  try {
    parsed = JSON.parse(json);
  } catch {
    // 現場可能手改這個檔。讀不懂就當成「沒有校正」——這條路上唯一比「印歪」更糟的是
    // 「整個列印流程炸掉」。
    return {};
  }
  if (typeof parsed !== 'object' || parsed === null || Array.isArray(parsed)) return {};

  const out: Record<string, Calibration> = {};
  for (const [k, v] of Object.entries(parsed as Record<string, unknown>)) {
    if (typeof v !== 'object' || v === null) continue;
    out[k.toLowerCase()] = clampCalibration(v as Partial<Calibration>);
  }
  return out;
}

/** 查某台印表機的校正值。找不到／讀不懂一律回沒有校正。 */
export function lookupCalibration(
  json: string | null | undefined,
  printerHash: string | null | undefined,
): Calibration {
  if (!printerHash?.trim()) return NO_CALIBRATION;
  // 雜湊我們產的是小寫，但現場手改時很容易貼成大寫。
  return parseMap(json)[printerHash.trim().toLowerCase()] ?? NO_CALIBRATION;
}

/**
 * 把一台印表機的校正值寫回既有內容，回傳新的 JSON 字串。
 *
 * 保留其他印表機的既有項目——一台電腦接多台印表機是常態，寫這一台不該把別台洗掉。
 * 校正歸零＝把這一台移除，而不是留一筆全 0：檔案要看得出「誰校正過」。
 */
export function upsertCalibration(
  json: string | null | undefined,
  printerHash: string,
  calibration: Partial<Calibration>,
): string {
  const map = parseMap(json);
  const key = printerHash.trim().toLowerCase();
  const value = clampCalibration(calibration);

  if (isZeroCalibration(value)) delete map[key];
  else map[key] = value;

  return JSON.stringify(map, null, 2);
}
