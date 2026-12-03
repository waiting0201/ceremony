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
///
/// **FormName 不必唯一**（2026-09-06 起）：它回答的是「這份報表要印在哪一種紙上」，
/// 而不是「這是哪一份報表」。用同一種紙的報表就該指向同一張表單——datacard 與 worshipcard
/// 即是（見下表）。回歸鎖 <c>PrinterFormMatcherTests</c> 只允許**明列**的共用組合，
/// 手滑貼成同名仍然會紅。
/// </remarks>
public static class ReportPageSizes
{
    /// <summary>
    /// 報表紙張尺寸與驅動表單名稱。cm 為權威值，微米為 X-Report-Page-Size 用。
    /// </summary>
    /// <param name="MinInkInsetMm">
    /// 這份報表的墨跡**最靠近紙緣**的距離（mm，實測值）。
    /// </param>
    /// <remarks>
    /// <b>這一格是 2026-09-02 換成 1:1 送印之後才需要的。</b> fit 會把內容整體等比縮小並置中
    /// （薦牌 92.7%），憑空多出約 0.9cm 的內縮——那是一層**沒有人設計過、也沒有人知道存在**的安全邊界。
    /// 1:1 把它拿掉了，於是座標表裡真正的設計值第一次直接面對印表機的不可列印邊界。
    ///
    /// 量法（可重現）：<c>dotnet run --project backend/src/Ceremony.PrintSim --
    /// --pdf &lt;樣本&gt; --report &lt;type&gt; --profile ideal</c>，看「離紙緣」四個數字取最小。
    /// 值會隨座標改動而變 —— 動 renderer 常數時要回來重量一次。
    /// </remarks>
    public readonly record struct PageSize(
        double WidthCm, double HeightCm, string FormName, double MinInkInsetMm = 999)
    {
        // 1cm = 10000µm。各報表 cm 值最多 1 位小數 → 換微米必為整數，無捨入誤差。
        public int WidthMicrons => (int)Math.Round(WidthCm * 10_000);

        public int HeightMicrons => (int)Math.Round(HeightCm * 10_000);

        public double WidthMm => WidthCm * 10;

        public double HeightMm => HeightCm * 10;

        /// <summary>X-Report-Page-Size 的值，例：資料卡為 "210000x150000"。</summary>
        public string ToHeaderValue() => $"{WidthMicrons}x{HeightMicrons}";
    }

    private static readonly Dictionary<string, PageSize> Sizes = new(StringComparer.OrdinalIgnoreCase)
    {
        // MinInkInsetMm 為 2026-09-02 以 Ceremony.PrintSim --profile ideal 實測（見 PageSize 註解）。
        ["datacard"] = new(21.0, 15.0, "資料卡", 7.5),   // 210×150（2026-09-04 現場實測；A5 是 210×148，差 2mm）
        ["receipt"] = new(21.0, 29.7, "收據", 27.3),           // A4 直（雙聯，2 頁）
        ["tablet"] = new(11.5, 25.5, "薦牌", 4.1),            // 薦牌窄長；25.5 為 2026-07-05 使用者實測值（RDLC 原 25.4）
        ["text"] = new(36.5, 26.2, "文牒", 30.2),              // 文牒超寬
        // 普桌 105×150（2026-09-04 使用者確認實體紋飾紙尺寸）。RDLC 的設計稿是 A4 21×29.6，
        // renderer 保留那組座標字面值、在出口統一乘 WorshipRenderer.Scale(0.5) ＋ 垂直置中 0.1cm。
        // ⚠️ MinInkInsetMm 4.2 是**實測後填的**（PrintSim --profile ideal，六變體都是 上 0.42／左 0.49／
        // 下 0.53／右 1.01cm，最小值＝上緣的背景紋飾）。原 A4 版是 6.2——換半張紙之後內縮跟著減半。
        // 4.2mm **恰好等於典型雷射機的不可列印邊界** ⇒ CheckMargin 會判 clipped 並在送印當下警告。
        // 這是真的風險不是誤報：上緣的葫蘆紋飾會被吃掉。要救得往內縮座標，而那是業務決定。
        ["worship"] = new(10.5, 15.0, "普桌", 4.2),
        // 普桌 A4 版（2026-12-03 / v2.7.3）——給「驅動 4 合 1 批次印在 A4 上再裁四份」的習慣用。
        // 為什麼不能只有 10.5×15 那一份：驅動的 N-up 是把**每一頁**縮進 A4 的 1/4，
        // 而半張版的頁面本身就已經縮 0.5 了 ⇒ 葫蘆被縮兩次，只剩原本的 1/4 大（現場回報「葫蘆縮小」）。
        // 這一份就是 v2.7.0 以前的普桌（RDLC A4 設計座標、Scale 1、靠上不置中），只是高度
        // 29.6 → 29.7 ＝ 標準 A4 ⇒ **表單名用驅動內建的「A4」**，自動選紙一定命中，現場不必建表單。
        // MinInkInsetMm 6.2：2026-12-03 PrintSim --profile ideal 六變體實測（左 0.99／上 0.62／右 2.02／下 0.97cm），
        // 與換半張紙之前的 A4 版同值——座標本來就沒動。
        ["worshipa4"] = new(21.0, 29.7, "A4", 6.2),
        // 普桌資料卡 210×150。**表單名刻意與 datacard 共用「資料卡」**（2026-09-06 使用者提議）：
        // 兩者是同一種實體卡紙、同一個紙匣，兩張 renderer 都是白紙全印（2026-07-18 起不依賴預印卡紙）
        // ⇒ 驅動端沒有任何需要分辨的東西，多建一張同尺寸的表單只是多一個會建錯、會漏建的地方。
        // 換來的好處不只少一張：**紙匣指派的名額是硬限制**（見 print-channel-electron.md 決策 9f，
        // 現場只指派得了兩三張），六張變五張等於把一個名額還回去。
        // ⚠️ **唯一會讓這個共用失效的情況：這兩種卡改用不同的紙（不同卡紙、不同紙匣）。**
        // 真的發生時要做的是把名字改回「普桌資料卡」並請現場補建那張表單，不是在別處補丁。
        ["worshipcard"] = new(21.0, 15.0, "資料卡", 7.5),
        // 列印位置校正頁（2026-09-02 / S2）。**這是工具不是業務報表**，但它走同一條送印通道，
        // 所以必須有紙張尺寸與表單名。刻意用 A4：每台驅動都內建 ⇒ 自動選紙一定命中，
        // 校正頁本身不會因為選錯紙而測到假的偏差。
        ["calibration"] = new(21.0, 29.7, "A4", 12.0),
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

    /// <summary>這台印表機的不可列印邊界，會不會吃到這份報表的內容。</summary>
    public enum MarginRisk
    {
        /// <summary>還有餘裕。</summary>
        Ok,

        /// <summary>餘裕不到 1.5mm——換一台邊界大一點的印表機就會被裁。</summary>
        Tight,

        /// <summary>已經吃進去了：這幾邊的內容**印不出來**，而且不會有任何錯誤訊息。</summary>
        Clipped,
    }

    /// <summary>
    /// 拿 <c>GetDeviceCaps</c> 的不可列印邊界比對這份報表的墨跡內縮。
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>為什麼值得在送印當下算一次</b>：這個失敗模式在本專案發生過——2026-07-17 客訴
    /// 「薦牌 5 位陽上只印出 3 位」，根因就是最左欄落在印表機的不可列印邊界內
    /// （見 docs/gotchas.md）。它**不會報錯、PDF 本身完全正常**，只有實體列印才看得出來。
    /// </para>
    /// <para>
    /// 2026-09-02 換成 1:1 之後這個風險上升：fit 原本會把內容整體縮小置中，
    /// 憑空多出約 0.9cm 的內縮（薦牌）。那層保護消失了，所以要靠這一格把它變成印之前的警告。
    /// </para>
    /// <para>
    /// ⚠️ 這是**保守的近似**：只比對「整份報表最靠近紙緣的那一個值」與「四邊的邊界」，
    /// 不分辨是哪一邊。分辨得更細需要在送印當下量墨跡，代價遠高於它能多救的那一點。
    /// </para>
    /// </remarks>
    public static MarginRisk CheckMargin(PageSize page, double marginXMm, double marginYMm)
    {
        if (page.MinInkInsetMm >= 999) return MarginRisk.Ok;   // 沒量過的報表不亂猜

        double margin = Math.Max(marginXMm, marginYMm);
        if (margin <= 0) return MarginRisk.Ok;

        if (margin >= page.MinInkInsetMm) return MarginRisk.Clipped;
        return margin >= page.MinInkInsetMm - 1.5 ? MarginRisk.Tight : MarginRisk.Ok;
    }

    public static string ToResult(MarginRisk risk) => risk switch
    {
        MarginRisk.Clipped => "clipped",
        MarginRisk.Tight => "tight",
        _ => "ok",
    };

    /// <summary>寫進診斷紀錄的字串。</summary>
    public static string ToResult(PaperMatch match) => match switch
    {
        PaperMatch.Exact => "exact",
        PaperMatch.Rotated => "rotated",
        _ => "mismatch",
    };
}
