using Ceremony.Domain.Reports;
using FluentAssertions;

namespace Ceremony.Application.Tests.Domain;

/// <summary>
/// 鎖住「報表 → 驅動自訂表單」的比對行為。
/// </summary>
/// <remarks>
/// 這組測試的核心資產是 <see cref="LegacyForms"/>：它用**舊系統實際寫死的表單尺寸**當 fixture，
/// 斷言 ±0.5mm 的容差恰好把它們切成 docs/design/infrastructure.md runbook 要求的兩組
/// （**只有收據本來就對**、資料卡／薦牌／文牒／普桌必須重建）。任何人調整容差都會打破這幾筆，
/// 也就必須先讀懂為什麼是 0.5mm。
/// ⚠️ 2026-09-04：普桌從「本來就對」那一組移到「必須重建」——實體紙確認是 10.5×15cm，
/// 而舊系統寫死的 827×1165（＝210.06×295.91mm）是 RDLC 的 A4 設計稿尺寸，不是那張紙。
/// </remarks>
public sealed class PrinterFormMatcherTests
{
    /// <summary>1/100 吋 → mm。System.Drawing 的 PaperSize.Width/Height 就是這個單位。</summary>
    private static double Mm(int hundredthsOfInch) => hundredthsOfInch * 25.4 / 100.0;

    private static PrinterFormMatcher.DriverForm Form(string name, int w, int h, short kind = 257)
        => new(name, kind, Mm(w), Mm(h));

    // ───────────────────────── 對照表完整性 ─────────────────────────

    [Fact]
    public void Every_report_type_has_a_non_empty_form_name()
    {
        ReportPageSizes.All.Values.Select(v => v.FormName)
            .Should().OnlyContain(n => !string.IsNullOrWhiteSpace(n));
    }

    [Fact]
    public void 只有明列的組合可以共用表單名()
    {
        // 2026-09-06 起 FormName **不必唯一**——它回答的是「印在哪一種紙上」，不是「這是哪份報表」。
        // 但共用必須是**明列**的決定：這條把「刻意共用」與「手滑貼成同名」分開，
        // 後者仍然會紅（那會讓兩種報表搶同一張紙，而且沒有任何訊號）。
        var shared = ReportPageSizes.All
            .GroupBy(kv => kv.Value.FormName, StringComparer.Ordinal)
            .Where(g => g.Count() > 1)
            .ToDictionary(g => g.Key, g => g.Select(kv => kv.Key).OrderBy(k => k, StringComparer.Ordinal).ToList());

        shared.Should().HaveCount(2, "目前只有資料卡與 A4 兩組是刻意共用的");
        shared["資料卡"].Should().BeEquivalentTo(["datacard", "worshipcard"]);
        // 2026-12-03（v2.7.3）：普桌 A4 版就是印在一般 A4 白紙上（再交給驅動 4 合 1），
        // 與校正頁同為驅動內建的「A4」——共用內建表單，現場不必多建任何東西。
        shared["A4"].Should().BeEquivalentTo(["calibration", "worshipa4"]);
    }

    [Fact]
    public void Datacard_and_worshipcard_share_both_the_size_and_the_form()
    {
        // **2026-09-06 推翻先前的「尺寸相同卻是不同的紙、名稱是唯一能分辨的東西」。**
        // 那句話的前提是「兩張是不同的紙」，而它從來沒有成立過：兩者同尺寸、同一種白卡紙、
        // 同一個紙匣，兩支 renderer 也都是 template 全印（2026-07-18 起不依賴預印卡紙）
        // ⇒ 驅動端沒有任何需要分辨的東西。共用之後現場少建一張表單，
        // 也把一個**紙匣指派名額**還回去（決策 9f：那是硬限制）。
        ReportPageSizes.TryGet("datacard", out var card).Should().BeTrue();
        ReportPageSizes.TryGet("worshipcard", out var worshipCard).Should().BeTrue();

        card.WidthCm.Should().Be(worshipCard.WidthCm);
        card.HeightCm.Should().Be(worshipCard.HeightCm);
        card.FormName.Should().Be(worshipCard.FormName);
        card.FormName.Should().Be("資料卡");
    }

    [Fact]
    public void 共用表單名不會讓兩種報表撈到不同的紙()
    {
        // 共用之後最該確認的一件事：同一張驅動表單，兩個 reportType 都要命中同一格 Kind。
        var forms = new[] { Form("資料卡", 827, 591, kind: 301) };

        foreach (var reportType in new[] { "datacard", "worshipcard" })
        {
            var r = PrinterFormMatcher.Match(reportType, forms);
            r.Match.Should().Be(PrinterFormMatcher.FormMatch.Exact, "{0} 應該命中共用的那張表單", reportType);
            r.Form!.Value.Kind.Should().Be(301);
        }
    }

    // ───────────────────────── 舊表單分類（容差的行為鎖） ─────────────────────────

    /// <summary>舊系統寫死的 PaperSize（1/100 吋）——見 reference/old/Ceremony/SignupForm.cs。</summary>
    public static TheoryData<string, string, int, int, PrinterFormMatcher.FormMatch> LegacyForms => new()
    {
        // reportType,   表單名,   舊寬,  舊高,  期望判定
        { "datacard", "資料卡", 794, 560, PrinterFormMatcher.FormMatch.SizeMismatch },   // −8.32 / −7.76
        { "receipt", "收據", 827, 1170, PrinterFormMatcher.FormMatch.Exact },            // +0.06 / +0.18
        { "tablet", "薦牌", 453, 1000, PrinterFormMatcher.FormMatch.SizeMismatch },      // +0.06 / −1.00
        { "text", "文牒", 1370, 990, PrinterFormMatcher.FormMatch.SizeMismatch },        // −17.02 / −10.54
        { "worship", "普桌", 827, 1165, PrinterFormMatcher.FormMatch.SizeMismatch },     // +105.06 / +145.91
    };

    [Theory]
    [MemberData(nameof(LegacyForms))]
    public void Legacy_forms_are_classified_per_the_runbook(
        string reportType, string formName, int w, int h, PrinterFormMatcher.FormMatch expected)
    {
        var result = PrinterFormMatcher.Match(reportType, [Form(formName, w, h)]);

        result.Match.Should().Be(expected);
        result.FormName.Should().Be(formName);
        result.Form.Should().NotBeNull("同名表單一定要回傳，尺寸不符也照選——拒選只會讓客訴原封不動");
    }

    [Fact]
    public void Legacy_datacard_reports_the_actual_millimetre_gap()
    {
        var result = PrinterFormMatcher.Match("datacard", [Form("資料卡", 794, 560)]);

        // 這兩個數字會直接進診斷紀錄的 formMismatchMm，對得上 runbook 的重建清單。
        result.WidthDiffMm.Should().BeApproximately(-8.32, 0.01);
        result.HeightDiffMm.Should().BeApproximately(-7.76, 0.01);
    }

    // ───────────────────────── 容差邊界 ─────────────────────────

    [Theory]
    [InlineData(0.49, PrinterFormMatcher.FormMatch.Exact)]
    [InlineData(0.50, PrinterFormMatcher.FormMatch.Exact)]
    [InlineData(0.51, PrinterFormMatcher.FormMatch.SizeMismatch)]
    [InlineData(-0.51, PrinterFormMatcher.FormMatch.SizeMismatch)]
    public void Tolerance_boundary_is_inclusive_at_half_a_millimetre(
        double deltaMm, PrinterFormMatcher.FormMatch expected)
    {
        var form = new PrinterFormMatcher.DriverForm("資料卡", 257, 210 + deltaMm, 150);

        PrinterFormMatcher.Match("datacard", [form]).Match.Should().Be(expected);
    }

    [Fact]
    public void Quantisation_noise_of_hundredths_of_an_inch_does_not_trip_the_tolerance()
    {
        // 正確建立的 210×150mm 表單，驅動經 1/100 吋量化後回報 827×591 → 210.06×150.11mm。
        PrinterFormMatcher.Match("datacard", [Form("資料卡", 827, 591)])
            .Match.Should().Be(PrinterFormMatcher.FormMatch.Exact);
    }

    // ───────────────────────── 找不到 ─────────────────────────

    [Fact]
    public void Missing_form_is_not_found()
    {
        var result = PrinterFormMatcher.Match("text", [Form("A4", 827, 1170), Form("資料卡", 827, 591)]);

        result.Match.Should().Be(PrinterFormMatcher.FormMatch.NotFound);
        result.FormName.Should().Be("文牒");
        result.Form.Should().BeNull();
    }

    [Fact]
    public void Same_size_form_with_a_different_name_is_never_substituted()
    {
        // 尺寸吻合**不構成**代換的理由：靜默換一張紙會讓報表印在別種紙上而沒有任何訊號。
        // 這條的原始例子是「資料卡」對「普桌資料卡」，2026-09-06 那兩張改成刻意共用同一個表單名
        // 之後不再適用——**但規則本身沒有變**，所以改用另一組同尺寸異名的真實配對：
        // 收據與校正頁都是 21×29.7，名字分別是「收據」與「A4」。
        PrinterFormMatcher.Match("receipt", [Form("A4", 827, 1170)])
            .Match.Should().Be(PrinterFormMatcher.FormMatch.NotFound);

        // 反過來也一樣：校正頁不會去用「收據」那張紙。
        PrinterFormMatcher.Match("calibration", [Form("收據", 827, 1170)])
            .Match.Should().Be(PrinterFormMatcher.FormMatch.NotFound);
    }

    [Fact]
    public void Empty_form_list_is_not_found()
    {
        PrinterFormMatcher.Match("datacard", []).Match.Should().Be(PrinterFormMatcher.FormMatch.NotFound);
    }

    // ───────────────────────── 其他 ─────────────────────────

    [Fact]
    public void Duplicate_names_take_the_first_one()
    {
        // 逐行對齊舊系統的 foreach + break。
        var result = PrinterFormMatcher.Match(
            "datacard",
            [Form("資料卡", 827, 591, kind: 301), Form("資料卡", 794, 560, kind: 302)]);

        result.Form!.Value.Kind.Should().Be(301);
        result.Match.Should().Be(PrinterFormMatcher.FormMatch.Exact);
    }

    [Fact]
    public void Form_name_matching_is_case_and_whitespace_sensitive()
    {
        // 驅動表單名是要送進 DEVMODE 的識別字串，不做正規化；runbook 因此要求名稱完全一致。
        PrinterFormMatcher.Match("datacard", [Form(" 資料卡", 827, 583)])
            .Match.Should().Be(PrinterFormMatcher.FormMatch.NotFound);
    }

    [Theory]
    [InlineData("nope")]
    [InlineData(null)]
    public void Unknown_report_type_throws(string? reportType)
    {
        var act = () => PrinterFormMatcher.Match(reportType, []);

        act.Should().Throw<ArgumentException>();
    }

    // ───────────────── Refine：驅動清單找不到時，再問一次列印伺服器 ─────────────────
    //
    // 2026-08-29 現場：使用者在「列印伺服器內容 → 表單」建了六張，程式卻只讀得到兩張，
    // 而且**會隨「列印喜好設定」目前選哪張紙而變**。原因是我們比對的 DC_PAPERNAMES 只含
    // 驅動內建 ＋ 已做紙匣指派 ＋ 目前選中的那一張。Refine 不會讓那張紙變得選得到
    // （沒有 Kind 就寫不進 dmPaperSize），它只是把「沒建」與「建了但驅動沒列出」分開講。

    private static PrinterFormMatcher.ServerForm Server(string name, double wMm, double hMm)
        => new(name, wMm, hMm);

    /// <summary>現場那台的形狀：驅動只列得出資料卡與普桌資料卡，伺服器上六張都在。</summary>
    private static readonly PrinterFormMatcher.ServerForm[] AllSixOnServer =
    [
        Server("資料卡", 210, 150),
        Server("普桌資料卡", 210, 150),
        Server("薦牌", 115, 255),
        Server("收據", 210, 297),
        Server("文牒", 365, 262),
        Server("普桌", 105, 150),
    ];

    [Fact]
    public void Refine_reports_not_listed_when_the_form_exists_on_the_server_but_the_driver_omits_it()
    {
        // 驅動只回報資料卡 ⇒ 薦牌是 NotFound；但伺服器上薦牌建得好好的、尺寸也對。
        var driver = PrinterFormMatcher.Match("tablet", [Form("資料卡", 827, 591)]);
        driver.Match.Should().Be(PrinterFormMatcher.FormMatch.NotFound);

        var refined = PrinterFormMatcher.Refine("tablet", driver, AllSixOnServer);

        refined.Match.Should().Be(
            PrinterFormMatcher.FormMatch.NotListed,
            "表單建對了，該做的是紙匣指派而不是重建");
        refined.FormName.Should().Be("薦牌");
        refined.Form.Should().BeNull("伺服器表單沒有驅動的表單 ID，拿不到 Kind 就寫不進 dmPaperSize");
    }

    [Fact]
    public void Refine_keeps_not_found_when_the_server_has_no_such_form()
    {
        var driver = PrinterFormMatcher.Match("tablet", []);

        var refined = PrinterFormMatcher.Refine("tablet", driver, [Server("資料卡", 210, 150)]);

        refined.Match.Should().Be(PrinterFormMatcher.FormMatch.NotFound, "這才是真的沒建，訊息要叫他去建");
    }

    [Fact]
    public void Refine_reports_mismatch_when_the_server_form_has_the_wrong_size()
    {
        // 舊系統留下的薦牌是 254.0mm（現在要 255）——尺寸錯是更該先修的問題，
        // 指派紙匣也救不了它，所以優先於 NotListed。
        var driver = PrinterFormMatcher.Match("tablet", []);

        var refined = PrinterFormMatcher.Refine("tablet", driver, [Server("薦牌", 115.1, 254.0)]);

        refined.Match.Should().Be(PrinterFormMatcher.FormMatch.SizeMismatch);
        refined.HeightDiffMm.Should().BeApproximately(-1.0, 0.01);
    }

    [Fact]
    public void Refine_never_overrides_a_driver_hit()
    {
        // 驅動清單裡有的那張才是真正選得到的——伺服器清單不該有機會推翻它。
        var driver = PrinterFormMatcher.Match("datacard", [Form("資料卡", 827, 591, kind: 301)]);
        driver.Match.Should().Be(PrinterFormMatcher.FormMatch.Exact);

        var refined = PrinterFormMatcher.Refine("datacard", driver, []);

        refined.Should().Be(driver);
    }

    [Fact]
    public void Refine_does_not_downgrade_a_size_mismatch_found_in_the_driver_list()
    {
        var driver = PrinterFormMatcher.Match("tablet", [Form("薦牌", 453, 1000)]);
        driver.Match.Should().Be(PrinterFormMatcher.FormMatch.SizeMismatch);

        PrinterFormMatcher.Refine("tablet", driver, AllSixOnServer).Should().Be(driver);
    }
}
