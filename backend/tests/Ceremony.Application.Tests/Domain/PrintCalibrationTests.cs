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
}
