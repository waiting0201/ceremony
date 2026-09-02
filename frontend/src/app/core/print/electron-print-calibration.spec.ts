import { describe, expect, it } from 'vitest';
import {
  CALIBRATION_LIMIT_MM,
  clampCalibration,
  lookupCalibration,
  upsertCalibration,
} from '../../../../electron/print-calibration-core';

/**
 * 每台印表機的列印位置校正（S2）——TS 端。
 *
 * ⚠️ 這個檔案格式與 C# 端的 `Ceremony.Domain.Reports.PrintCalibrationStore` 是**同一份契約
 * 的兩個實作**（讀的是 helper、寫的是這一頁），所以兩邊的規則必須逐條相同。
 * 對應的 C# 測試在 `PrintCalibrationTests`；改任何一邊的行為都要同時改另一邊。
 *
 * 這組測試有一半在鎖「壞掉的輸入不會炸」：這個檔現場可能手改，
 * 而這條路上唯一比「印歪」更糟的是「整個列印流程炸掉」。
 */
describe('print-calibration-core', () => {
  const hash = 'a1b2c3d4';

  it('讀得到某台印表機的校正值', () => {
    const json = '{ "a1b2c3d4": { "dxMm": 1.5, "dyMm": -2.25 } }';
    expect(lookupCalibration(json, hash)).toEqual({ dxMm: 1.5, dyMm: -2.25 });
  });

  it('雜湊比對忽略大小寫（現場手改很容易貼成大寫）', () => {
    expect(lookupCalibration('{ "A1B2C3D4": { "dxMm": 1, "dyMm": 2 } }', hash)).toEqual({
      dxMm: 1,
      dyMm: 2,
    });
  });

  it.each([
    ['null', null],
    ['空字串', ''],
    ['不是 JSON', '這不是 JSON'],
    ['陣列', '[1,2,3]'],
    ['值不是物件', '{ "a1b2c3d4": "不是物件" }'],
    ['別台印表機', '{ "deadbeef": { "dxMm": 5, "dyMm": 5 } }'],
    ['欄位型別錯', '{ "a1b2c3d4": { "dxMm": "字串", "dyMm": null } }'],
  ])('讀不懂或找不到一律回沒有校正而不是丟例外：%s', (_name, json) => {
    expect(lookupCalibration(json, hash)).toEqual({ dxMm: 0, dyMm: 0 });
  });

  it('讀進來就夾在上限內（壞檔案不會讓內容飛出紙外）', () => {
    const json = '{ "a1b2c3d4": { "dxMm": 999, "dyMm": -999 } }';
    expect(lookupCalibration(json, hash)).toEqual({
      dxMm: CALIBRATION_LIMIT_MM,
      dyMm: -CALIBRATION_LIMIT_MM,
    });
  });

  it('NaN / Infinity 當成 0', () => {
    expect(clampCalibration({ dxMm: NaN, dyMm: Infinity })).toEqual({ dxMm: 0, dyMm: 0 });
  });

  it('寫入不會洗掉別台印表機的校正（一台電腦接多台是常態）', () => {
    const json = '{ "deadbeef": { "dxMm": 3, "dyMm": 4 } }';
    const updated = upsertCalibration(json, hash, { dxMm: 1, dyMm: 2 });

    expect(lookupCalibration(updated, 'deadbeef')).toEqual({ dxMm: 3, dyMm: 4 });
    expect(lookupCalibration(updated, hash)).toEqual({ dxMm: 1, dyMm: 2 });
  });

  it('校正歸零等於移除（檔案要看得出誰校正過）', () => {
    const json = upsertCalibration(null, hash, { dxMm: 1, dyMm: 2 });
    const cleared = upsertCalibration(json, hash, { dxMm: 0, dyMm: 0 });

    expect(cleared).not.toContain(hash);
    expect(lookupCalibration(cleared, hash)).toEqual({ dxMm: 0, dyMm: 0 });
  });

  it('舊內容壞掉時從空的開始，而不是把壞的傳下去', () => {
    const updated = upsertCalibration('{ 壞掉的', hash, { dxMm: 1, dyMm: 2 });
    expect(lookupCalibration(updated, hash)).toEqual({ dxMm: 1, dyMm: 2 });
  });

  it('寫進去再讀出來要一致（跨 C#／TS 的格式契約）', () => {
    const json = upsertCalibration(null, hash, { dxMm: -1.25, dyMm: 0.75 });
    expect(lookupCalibration(json, hash)).toEqual({ dxMm: -1.25, dyMm: 0.75 });
  });

  it('上限值與 C# 端必須相同', () => {
    // C# 是 PrintCalibration.LimitMm = 10。兩邊不同會讓「畫面說存好了、實際被夾掉」。
    expect(CALIBRATION_LIMIT_MM).toBe(10);
  });
});
