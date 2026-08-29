/**
 * 用 canvas measureText 量文字的像素寬度。
 *
 * 不塞暫時元素進 DOM，故不觸發 reflow，量幾千筆也很快；canvas / context 在模組層重用。
 * 目前用途：清單欄位「依內容自動調整欄寬」（對齊舊系統 DataGridView 的 AllCells autosize）。
 */

let ctx: CanvasRenderingContext2D | null | undefined;

function context(): CanvasRenderingContext2D | null {
  if (ctx === undefined) {
    try {
      ctx = document.createElement('canvas').getContext('2d');
    } catch {
      ctx = null; // 例如 jsdom（單元測試）沒實作 canvas
    }
  }
  return ctx;
}

/** font 為 CSS font shorthand（見 fontOf）。取不到 2d context 時回 0，呼叫端自行退回預設寬。 */
export function measureTextWidth(text: string, font: string): number {
  const c = context();
  if (!c) return 0;
  if (c.font !== font) c.font = font;
  return c.measureText(text).width;
}

/**
 * 由已渲染的元素組出 canvas 用的 font shorthand。
 * weight 可覆寫——表頭是 600、資料列是一般字重，量資料列時要傳資料列的字重。
 */
export function fontOf(el: Element, weight?: string): string {
  const s = getComputedStyle(el);
  return `${s.fontStyle} ${weight ?? s.fontWeight} ${s.fontSize} ${s.fontFamily}`;
}
