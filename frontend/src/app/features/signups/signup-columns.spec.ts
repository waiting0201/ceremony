import { describe, expect, it } from 'vitest';
import type { SignupListItem } from '../../core/api/signups/signup.models';
import {
  computeAutoFitWidth,
  SIGNUP_AUTO_FIT_COLUMNS,
  SIGNUP_AUTO_FIT_PADDING,
  SIGNUP_COLUMNS,
  SIGNUP_COL_MAX_WIDTH,
  SIGNUP_COL_MIN_WIDTH,
} from './signup-columns';

/**
 * 「編號」欄每次搜尋依結果自動調整欄寬（2026-08-29 客訴，對齊舊 DataGridView AllCells）的行為鎖。
 * 量測函式在正式流程走 canvas measureText（jsdom 沒有 canvas），這裡注入假的量測器：
 * 一律「1 個字元 = 10px」，資料列字重較細故比表頭窄一點，方便斷言算式。
 */
describe('computeAutoFitWidth（依結果自動調整欄寬）', () => {
  const numberCol = SIGNUP_COLUMNS.find((c) => c.id === 'number')!;

  const measure = (text: string, kind: 'label' | 'cell'): number =>
    text.length * (kind === 'label' ? 12 : 10);

  const row = (id: string, number: number | null): SignupListItem => ({
    id, year: 113, ceremonyCategoryId: 'c1', ceremonyTitle: null, signupType: 1,
    numberTitle: null, number, fee: null, employee: null, employeeType: 1,
    believerId: `b-${id}`, name: id, hallName: null, phone: null, isFixedNumber: false,
    livingNames: [], deadNames: [],
    mailCity: null, mailZone: null, mailZipcode: null, mailAddress: null,
    textCity: null, textZone: null, textZipcode: null, textAddress: null,
    prepayYear: null, prepayCeremonyCategoryId: null, prepayCeremonyTitle: null,
    remark: null, adminName: null, createDate: null,
  });

  it('只有短編號時由表頭「編號」兩個字決定寬度', () => {
    const w = computeAutoFitWidth(numberCol, [row('a', 1), row('b', 22)], measure);
    expect(w).toBe(2 * 12 + SIGNUP_AUTO_FIT_PADDING);
  });

  it('資料列比表頭寬時由最長的那筆決定（含避四的 `-1` 尾巴）', () => {
    const items = [row('a', 1), row('b', 12345), row('c', 4)]; // 4 → '3-1'
    const w = computeAutoFitWidth(numberCol, items, measure);
    expect(w).toBe(5 * 10 + SIGNUP_AUTO_FIT_PADDING);
  });

  it('空值不參與量測，換一批結果就跟著變窄', () => {
    const wide = computeAutoFitWidth(numberCol, [row('a', 123456)], measure)!;
    const narrow = computeAutoFitWidth(numberCol, [row('a', 7), row('b', null)], measure)!;
    expect(narrow).toBeLessThan(wide);
    expect(narrow).toBe(2 * 12 + SIGNUP_AUTO_FIT_PADDING); // 只剩表頭寬
  });

  it('寬度 clamp 在可拖曳的上下限之內', () => {
    const huge = computeAutoFitWidth(numberCol, [row('a', 1)], () => 9999);
    expect(huge).toBe(SIGNUP_COL_MAX_WIDTH);
    const tiny = computeAutoFitWidth(numberCol, [row('a', 1)], (t) => t.length);
    expect(tiny).toBe(SIGNUP_COL_MIN_WIDTH);
  });

  it('量不到（無 canvas context ⇒ 一律 0）就回 null，讓呼叫端維持原欄寬', () => {
    expect(computeAutoFitWidth(numberCol, [row('a', 1)], () => 0)).toBeNull();
  });

  it('沒有 accessor 的欄（勾選欄）不做自動欄寬', () => {
    const check = SIGNUP_COLUMNS.find((c) => c.id === 'check')!;
    expect(computeAutoFitWidth(check, [row('a', 1)], measure)).toBeNull();
  });

  it('自動欄寬只套用在「編號」欄——其餘欄維持預設寬 + 手動拖曳記憶', () => {
    expect([...SIGNUP_AUTO_FIT_COLUMNS]).toEqual(['number']);
  });
});
