using Ceremony.Domain.Reports;

namespace Ceremony.PrintSim;

/// <summary>
/// 一台「假想印表機」——把紙張尺寸 + DPI + 不可列印邊界換算成
/// <see cref="PrintScalePolicy.DeviceMetrics"/>。
/// </summary>
/// <remarks>
/// <para>
/// 為什麼要有具名 profile 而不是每次打一串數字：我們要問的問題其實只有四個，
/// 而每一個都對應一種現場已經發生過或可能發生的狀況。把它們命名，比對就變成「跑四次、看四張圖」。
/// </para>
/// <para>
/// ⚠️ 這些是**合成**的度量，不是任何一台真實印表機的 <c>GetDeviceCaps</c>。
/// 真實數字要從 <c>%APPDATA%\Ceremony\logs\print-*.log</c> 的
/// <c>dpi</c> / <c>printablePx</c> / <c>physicalPx</c> / <c>offsetPx</c> 拿，用 <c>--raw</c> 餵進來。
/// </para>
/// </remarks>
public sealed record PrinterProfile(string Name, string Description, int Dpi, double MarginMm, bool SwapPaper)
{
    public static readonly IReadOnlyList<PrinterProfile> All =
    [
        new("ideal", "紙張與內容完全相符、無不可列印邊界 ⇒ 縮放應為 100%", 600, 0, false),
        new("laser", "一般雷射機：紙張正確，四邊 4.2mm 不可列印邊界（正常的現場）", 600, 4.2, false),
        new("swapped", "紙張方向與內容相反 ⇒ B9「薦牌整份縮小、要改橫印」的重現條件", 600, 4.2, true),
        new("a4", "自動選紙失敗、退回 A4 直式 ⇒ not-found / not-listed 時的實際後果", 600, 4.2, false),
    ];

    public static PrinterProfile? Find(string name) =>
        All.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));

    /// <summary>這個 profile 在印某份報表時，驅動實際會拿到的紙張（cm）。</summary>
    public (double WidthCm, double HeightCm) PaperFor(ReportPageSizes.PageSize page)
    {
        // a4 代表「自動選紙沒生效」——驅動停在使用者當前的紙，實務上絕大多數是 A4 直式。
        if (Name == "a4") return (21.0, 29.7);
        return SwapPaper ? (page.HeightCm, page.WidthCm) : (page.WidthCm, page.HeightCm);
    }

    public PrintScalePolicy.DeviceMetrics MetricsFor(ReportPageSizes.PageSize page)
    {
        var (wCm, hCm) = PaperFor(page);

        int physW = (int)Math.Round(wCm / 2.54 * Dpi);
        int physH = (int)Math.Round(hCm / 2.54 * Dpi);
        int offset = (int)Math.Round(MarginMm / 25.4 * Dpi);

        return new PrintScalePolicy.DeviceMetrics(
            PrintableWidthPx: physW - offset * 2,
            PrintableHeightPx: physH - offset * 2,
            PhysicalWidthPx: physW,
            PhysicalHeightPx: physH,
            OffsetXPx: offset,
            OffsetYPx: offset,
            DpiX: Dpi,
            DpiY: Dpi);
    }
}
