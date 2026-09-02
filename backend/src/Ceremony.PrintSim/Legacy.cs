using Ceremony.Domain.Reports;

namespace Ceremony.PrintSim;

/// <summary>
/// 2026-09-02 之前的幾何（<c>FPDF_RenderPage</c> 的 rotate 寫死 0、Compute 不看方向）。
/// </summary>
/// <remarks>
/// ⚠️ **這是刻意保留的錯誤實作**，只給 <c>--legacy</c> 用來做修正前後對照。
/// 它不得被任何生產路徑呼叫；正式的幾何只有一個入口，就是 <see cref="PrintScalePolicy.Compute"/>。
/// 留著它的理由：「修好了」這句話要有對照組才成立，而現在唯一還印得出舊行為的地方是現場那台機器。
/// </remarks>
public static class Legacy
{
    public static PrintScalePolicy.DestRect ComputeWithoutRotation(
        double pageWidthPt, double pageHeightPt, PrintScalePolicy.DeviceMetrics d)
    {
        double wpx = pageWidthPt / 72.0 * d.DpiX;
        double hpx = pageHeightPt / 72.0 * d.DpiY;
        double scale = Math.Min(d.PrintableWidthPx / wpx, d.PrintableHeightPx / hpx);

        int w = Math.Min((int)Math.Round(wpx * scale), d.PrintableWidthPx);
        int h = Math.Min((int)Math.Round(hpx * scale), d.PrintableHeightPx);
        return new PrintScalePolicy.DestRect(
            (d.PrintableWidthPx - w) / 2, (d.PrintableHeightPx - h) / 2, w, h, 0);
    }
}
