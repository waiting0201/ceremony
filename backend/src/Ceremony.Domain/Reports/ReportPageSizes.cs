namespace Ceremony.Domain.Reports;

/// <summary>
/// 每種報表的實體紙張尺寸 —— 列印通道的 single source of truth。
/// </summary>
/// <remarks>
/// 為什麼要有這張表：尺寸原本只散在各 renderer 的 const 裡，而 API / Electron 主行程送印時需要同一組值
/// 才能指定 pageSize。若兩邊各寫一份，不同步的失敗模式是「PDF 正確但實印縮放跑掉」——靜默印歪、不會報錯。
/// 因此 (1) 這裡是唯一權威 (2) Ceremony.Infrastructure.Tests 的 ReportPageSizeConsistencyTests 斷言
/// 本表與每個 renderer 的 PageWidthCm/PageHeightCm 完全相同 (3) API 用 X-Report-Page-Size header 帶給前端。
///
/// 尺寸不可隨意更動：座標系以此為基準，見 docs/blueprints/printing-reports-positions.md。
/// 列印通道契約見 docs/blueprints/print-channel-electron.md。
///
/// FormName 是「使用者要在 Windows 驅動裡建立的自訂表單名稱」，與尺寸放在一起是刻意的：
/// 名字用來比對驅動回報的表單清單（Ceremony.PrintForm），尺寸用來驗證命中的那張紙是不是對的，
/// 兩者分開存放就會製造第二個真相來源。名稱沿用舊系統 SignupForm.cs 寫死的中文字串。
/// </remarks>
public static class ReportPageSizes
{
    /// <summary>
    /// 報表紙張尺寸與驅動表單名稱。cm 為權威值，微米為 X-Report-Page-Size 用。
    /// </summary>
    public readonly record struct PageSize(double WidthCm, double HeightCm, string FormName)
    {
        // 1cm = 10000µm。各報表 cm 值最多 1 位小數 → 換微米必為整數，無捨入誤差。
        public int WidthMicrons => (int)Math.Round(WidthCm * 10_000);

        public int HeightMicrons => (int)Math.Round(HeightCm * 10_000);

        public double WidthMm => WidthCm * 10;

        public double HeightMm => HeightCm * 10;

        /// <summary>X-Report-Page-Size 的值，例：資料卡為 "210000x148000"。</summary>
        public string ToHeaderValue() => $"{WidthMicrons}x{HeightMicrons}";
    }

    private static readonly Dictionary<string, PageSize> Sizes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["datacard"] = new(21.0, 14.8, "資料卡"),        // A5 橫
        ["receipt"] = new(21.0, 29.7, "收據"),           // A4 直（雙聯，2 頁）
        ["tablet"] = new(11.5, 25.5, "薦牌"),            // 薦牌窄長；25.5 為 2026-07-05 使用者實測值（RDLC 原 25.4）
        ["text"] = new(36.5, 26.2, "文牒"),              // 文牒超寬
        ["worship"] = new(21.0, 29.6, "普桌"),           // 普桌（比 A4 少 0.1cm，沿用 RDLC 值）
        ["worshipcard"] = new(21.0, 14.8, "普桌資料卡"),  // 普桌資料卡，A5 橫（舊系統無此報表，名稱來自現場 runbook）
        // 列印位置校正頁（2026-09-02 / S2）。**這是工具不是業務報表**，但它走同一條送印通道，
        // 所以必須有紙張尺寸與表單名。刻意用 A4：每台驅動都內建 ⇒ 自動選紙一定命中，
        // 校正頁本身不會因為選錯紙而測到假的偏差。
        ["calibration"] = new(21.0, 29.7, "A4"),
    };

    /// <summary>report type（datacard / receipt / …）→ 紙張尺寸。key 比對忽略大小寫。</summary>
    public static IReadOnlyDictionary<string, PageSize> All => Sizes;

    public static bool TryGet(string? reportType, out PageSize size)
    {
        if (reportType is not null) return Sizes.TryGetValue(reportType, out size);
        size = default;
        return false;
    }

    /// <summary>驅動實際採用的紙，跟這份報表要的紙對不對得上。</summary>
    public enum PaperMatch
    {
        /// <summary>尺寸相符。</summary>
        Exact,

        /// <summary>尺寸相符但長寬對調——我們會自動旋轉，所以這不是錯誤。</summary>
        Rotated,

        /// <summary>不是這張紙。1:1 之下代表整份會印在錯的位置上。</summary>
        Mismatch,
    }

    /// <summary>
    /// 拿 <c>GetDeviceCaps</c> 量到的實體紙尺寸（mm）比對這份報表要的紙。
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>這是「自動選紙到底有沒有生效」唯一直接的證據。</b>
    /// <c>formResult</c> 說的是「我們寫了什麼」，這裡說的是「驅動最後用了什麼」——
    /// 兩者可以不一致（驅動靜默忽略自訂尺寸、或夾到最近的內建紙）。
    /// 而在 <see cref="PrintScalePolicy.ScaleMode.ActualSize"/> 之下，紙錯了就是整份印在錯的位置，
    /// 沒有 fit 幫忙把它縮進紙裡遮掩過去。
    /// </para>
    /// <para>
    /// 容差 1.5mm 比表單比對的 ±0.5mm 寬：這裡的值是從
    /// <c>PHYSICALWIDTH / LOGPIXELSX × 25.4</c> 反推的，本身就有 DPI 取整的誤差
    /// （600dpi 下一個像素就是 0.042mm，而寬高各自四捨五入）。太緊會把正確的紙誤判成不符。
    /// </para>
    /// </remarks>
    public static PaperMatch MatchPaper(PageSize page, double paperWidthMm, double paperHeightMm)
    {
        const double ToleranceMm = 1.5;

        if (paperWidthMm <= 0 || paperHeightMm <= 0) return PaperMatch.Mismatch;

        bool Near(double a, double b) => Math.Abs(a - b) <= ToleranceMm;

        if (Near(paperWidthMm, page.WidthMm) && Near(paperHeightMm, page.HeightMm)) return PaperMatch.Exact;
        if (Near(paperWidthMm, page.HeightMm) && Near(paperHeightMm, page.WidthMm)) return PaperMatch.Rotated;
        return PaperMatch.Mismatch;
    }

    /// <summary>寫進診斷紀錄的字串。</summary>
    public static string ToResult(PaperMatch match) => match switch
    {
        PaperMatch.Exact => "exact",
        PaperMatch.Rotated => "rotated",
        _ => "mismatch",
    };
}
