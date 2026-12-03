namespace Ceremony.Domain.Reports;

/// <summary>
/// 普桌印在哪一種紙上（2026-12-03 / v2.7.3 起兩種並存，由使用者在列印時選）。
/// </summary>
/// <remarks>
/// <para>
/// <b>為什麼要兩種</b>：現場有兩種印法，而 1:1 送印之下一份 PDF 只能對得上其中一種——
/// </para>
/// <list type="bullet">
/// <item><see cref="HalfSheet"/>（report type <c>worship</c>）：小量單張，直接印在 10.5×15cm 的紙上。</item>
/// <item><see cref="A4"/>（report type <c>worshipa4</c>）：批次，A4 紙＋驅動「4 合 1」，印完裁成四份。
/// 驅動的 N-up 會把**每一頁**縮成 A4 的 1/4，所以送進去的頁面必須是 A4 全尺寸的設計；
/// 若送半張版（已縮 0.5），葫蘆會被縮兩次只剩 1/4 大——v2.7.1／v2.7.2 現場回報的就是這個。</item>
/// </list>
/// <para>
/// 兩者的設計座標完全相同（RDLC 的 A4 座標，positions §14–§19），只差最後一步的縮放與位移，
/// 見 <c>WorshipRenderer</c>。
/// </para>
/// </remarks>
public enum WorshipSheet
{
    /// <summary>10.5×15cm 單張（report type <c>worship</c>）。</summary>
    HalfSheet,

    /// <summary>A4 全尺寸，給驅動 4 合 1 用（report type <c>worshipa4</c>）。</summary>
    A4,
}
