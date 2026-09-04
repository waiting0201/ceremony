using Ceremony.Domain.Reports;
using FluentAssertions;

namespace Ceremony.Application.Tests.Domain;

/// <summary>
/// <see cref="PrintCalibration"/> 與 <see cref="PrintCalibrationStore"/>。
/// </summary>
/// <remarks>
/// 校正檔是**現場可能手改**的，所以這組測試的重點有一半在「壞掉的輸入不會炸」——
/// 這條路上唯一比「印歪」更糟的是「整個列印流程炸掉」。
/// </remarks>
public class PrintCalibrationTests
{
    private const string Hash = "a1b2c3d4";

    [Fact]
    public void 讀得到某台印表機的校正值()
    {
        var json = """{ "a1b2c3d4": { "dxMm": 1.5, "dyMm": -2.25 } }""";

        PrintCalibrationStore.Lookup(json, Hash).Should().Be(new PrintCalibration(1.5, -2.25));
    }

    [Fact]
    public void 雜湊比對忽略大小寫_現場手改很容易貼成大寫()
    {
        var json = """{ "A1B2C3D4": { "dxMm": 1, "dyMm": 2 } }""";

        PrintCalibrationStore.Lookup(json, Hash).Should().Be(new PrintCalibration(1, 2));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("這不是 JSON")]
    [InlineData("[1,2,3]")]
    [InlineData("""{ "a1b2c3d4": "不是物件" }""")]
    [InlineData("""{ "別台": { "dxMm": 5, "dyMm": 5 } }""")]
    [InlineData("""{ "a1b2c3d4": { "dxMm": "字串", "dyMm": null } }""")]
    public void 讀不懂或找不到一律回沒有校正_而不是丟例外(string? json)
    {
        PrintCalibrationStore.Lookup(json, Hash).Should().Be(PrintCalibration.None);
    }

    [Fact]
    public void 讀進來就夾在上限內_壞檔案也不會讓內容飛出紙外()
    {
        var json = """{ "a1b2c3d4": { "dxMm": 999, "dyMm": -999 } }""";

        PrintCalibrationStore.Lookup(json, Hash)
            .Should().Be(new PrintCalibration(PrintCalibration.LimitMm, -PrintCalibration.LimitMm));
    }

    [Fact]
    public void 寫入不會洗掉別台印表機的校正()
    {
        var json = """{ "deadbeef": { "dxMm": 3, "dyMm": 4 } }""";

        var updated = PrintCalibrationStore.Upsert(json, Hash, new PrintCalibration(1, 2));

        PrintCalibrationStore.Lookup(updated, "deadbeef").Should().Be(new PrintCalibration(3, 4));
        PrintCalibrationStore.Lookup(updated, Hash).Should().Be(new PrintCalibration(1, 2));
    }

    [Fact]
    public void 校正歸零等於移除_檔案要看得出誰校正過()
    {
        var json = PrintCalibrationStore.Upsert(null, Hash, new PrintCalibration(1, 2));

        var cleared = PrintCalibrationStore.Upsert(json, Hash, PrintCalibration.None);

        cleared.Should().NotContain(Hash);
        PrintCalibrationStore.Lookup(cleared, Hash).Should().Be(PrintCalibration.None);
    }

    [Fact]
    public void 舊內容壞掉時從空的開始_而不是把壞的傳下去()
    {
        var updated = PrintCalibrationStore.Upsert("{ 壞掉的", Hash, new PrintCalibration(1, 2));

        PrintCalibrationStore.Lookup(updated, Hash).Should().Be(new PrintCalibration(1, 2));
    }

    [Fact]
    public void 寫進去再讀出來要一致()
    {
        var json = PrintCalibrationStore.Upsert(null, Hash, new PrintCalibration(-1.25, 0.75));

        PrintCalibrationStore.Lookup(json, Hash).Should().Be(new PrintCalibration(-1.25, 0.75));
    }

    // ───────────── 驅動最後用了什麼紙 ─────────────

    [Fact]
    public void 紙張比對_相符與長寬對調要分得出來()
    {
        var tablet = ReportPageSizes.All["tablet"];

        ReportPageSizes.MatchPaper(tablet, 115, 255).Should().Be(ReportPageSizes.PaperMatch.Exact);
        ReportPageSizes.MatchPaper(tablet, 255, 115).Should().Be(ReportPageSizes.PaperMatch.Rotated);
        ReportPageSizes.MatchPaper(tablet, 210, 297).Should().Be(ReportPageSizes.PaperMatch.Mismatch);
    }

    [Fact]
    public void 紙張比對_容差要吃得下DPI取整的誤差()
    {
        var tablet = ReportPageSizes.All["tablet"];

        // 600dpi 下 PHYSICALWIDTH/LOGPIXELSX×25.4 反推本來就有零點幾 mm 的誤差。
        ReportPageSizes.MatchPaper(tablet, 114.3, 255.6).Should().Be(ReportPageSizes.PaperMatch.Exact);
        // 但 3mm 就該判不符——那不是取整誤差。
        ReportPageSizes.MatchPaper(tablet, 118, 255).Should().Be(ReportPageSizes.PaperMatch.Mismatch);
    }

    [Fact]
    public void 紙張比對_六種報表配自己那張紙都要相符()
    {
        foreach (var (type, size) in ReportPageSizes.All)
        {
            ReportPageSizes.MatchPaper(size, size.WidthMm, size.HeightMm)
                .Should().Be(ReportPageSizes.PaperMatch.Exact, $"報表 {type}");
        }
    }

    // ───────────── 不可列印邊界會不會吃到內容 ─────────────

    [Fact]
    public void 邊界檢查_薦牌是六張裡唯一有實際風險的()
    {
        // 薦牌墨跡最靠紙緣只有 4.1mm，而典型雷射機的不可列印邊界就是 4.2mm。
        // ⚠️ fit 時代看不到這件事：等比縮小置中憑空多出約 0.9cm 內縮。
        // ⚠️ 2026-09-04 起**不再是唯一的**（方法名保留，看下面那支）：普桌換 10.5×15cm 之後
        //    內縮跟著減半，4.2mm 與薦牌的 4.1 幾乎同級。
        var tablet = ReportPageSizes.All["tablet"];

        ReportPageSizes.CheckMargin(tablet, 4.2, 4.2).Should().Be(ReportPageSizes.MarginRisk.Clipped);
        ReportPageSizes.CheckMargin(tablet, 3.0, 3.0).Should().Be(ReportPageSizes.MarginRisk.Tight);
        ReportPageSizes.CheckMargin(tablet, 2.0, 2.0).Should().Be(ReportPageSizes.MarginRisk.Ok);
    }

    [Theory]
    [InlineData("text")]      // 30.2mm
    [InlineData("receipt")]   // 27.3mm
    [InlineData("datacard")]  // 7.5mm
    [InlineData("worshipcard")]
    public void 邊界檢查_其餘報表在典型邊界下都安全(string type)
    {
        ReportPageSizes.CheckMargin(ReportPageSizes.All[type], 4.2, 4.2)
            .Should().Be(ReportPageSizes.MarginRisk.Ok);
    }

    [Fact]
    public void 邊界檢查_普桌換半張紙之後跟薦牌同一級()
    {
        // 2026-09-04：普桌實體紙由 A4 21×29.6 改成 **10.5×15cm**（使用者確認），內容等比縮 0.5
        // ⇒ 墨跡內縮也跟著減半，**6.2mm → 4.2mm**（PrintSim --profile ideal 六變體實測，
        // 最小值在上緣的葫蘆紋飾）。4.2 恰好等於典型雷射機的不可列印邊界。
        //
        // ⚠️ 這支測試的語意因此**整個翻轉**：本來是「只有邊界特別大的機器才危險」，
        //    現在是「典型機器就已經在線上」。改紙張＝改風險等級，不是換個數字而已。
        var worship = ReportPageSizes.All["worship"];

        ReportPageSizes.CheckMargin(worship, 4.2, 4.2).Should().Be(ReportPageSizes.MarginRisk.Clipped);
        ReportPageSizes.CheckMargin(worship, 3.0, 3.0).Should().Be(ReportPageSizes.MarginRisk.Tight);
        ReportPageSizes.CheckMargin(worship, 2.0, 2.0).Should().Be(ReportPageSizes.MarginRisk.Ok);
    }

    [Fact]
    public void 邊界檢查_取四邊最大的那個_保守判斷()
    {
        var tablet = ReportPageSizes.All["tablet"];

        // X 小 Y 大也算危險——內容只要有一邊被吃到就是少印東西。
        ReportPageSizes.CheckMargin(tablet, 1.0, 4.2).Should().Be(ReportPageSizes.MarginRisk.Clipped);
    }

    [Fact]
    public void 邊界檢查_沒量過的報表不亂猜()
    {
        var unmeasured = new ReportPageSizes.PageSize(10, 10, "X");

        ReportPageSizes.CheckMargin(unmeasured, 50, 50).Should().Be(ReportPageSizes.MarginRisk.Ok);
    }

    [Fact]
    public void 邊界檢查_六種報表都要有量過的內縮值()
    {
        // 新增報表卻忘了量，失敗模式是「現場印出來少一欄而我們完全不知道」。
        foreach (var (type, size) in ReportPageSizes.All)
        {
            size.MinInkInsetMm.Should().BeLessThan(999, $"報表 {type} 的 MinInkInsetMm 沒量過");
        }
    }
}
