using Ceremony.Domain.Reports;
using FluentAssertions;

namespace Ceremony.Application.Tests.Domain;

/// <summary>
/// 鎖住「什麼情況才准去動每使用者預設 DEVMODE」。
/// </summary>
/// <remarks>
/// 這組測試存在的理由跟 <c>DevModePaperFieldsTests</c> 一樣：真正寫 DEVMODE 的
/// Ceremony.PrintForm 是 net10.0-windows 的 exe，macOS 開發機與 CI 都跑不到，
/// 邏輯留在那裡等於沒有測試（2026-08-05 客訴 0x80010105 的成因）。
///
/// 核心不變式只有一條，也是 2026-08-06「縮小爆炸半徑」的全部內容：
/// <b>只有 Exact + 實體印表機會寫入，其餘一律不碰。</b>
/// </remarks>
public sealed class PrinterFormPolicyTests
{
    [Fact]
    public void Exact_match_on_a_physical_printer_is_the_only_case_that_writes()
    {
        var all = Enum.GetValues<PrinterFormMatcher.FormMatch>()
            .SelectMany(m => new[] { (Match: m, Virtual: true), (Match: m, Virtual: false) })
            .Where(c => PrinterFormPolicy.Decide(c.Match, c.Virtual) == PrinterFormPolicy.FormApplyDecision.Apply)
            .ToList();

        all.Should().ContainSingle("動全域共用狀態的入口只能有一個")
            .Which.Should().Be((PrinterFormMatcher.FormMatch.Exact, false));
    }

    [Fact]
    public void Size_mismatch_no_longer_writes()
    {
        // 2026-08-06 推翻 2026-08-04：尺寸不符改成不寫，使用者在原生對話框自己選紙。
        // 不寫 ≠ 停在 A4，而是停在他目前的預設紙，且檢視器標題會請他選——最壞是多按幾下。
        PrinterFormPolicy.Decide(PrinterFormMatcher.FormMatch.SizeMismatch, isVirtualPrinter: false)
            .Should().Be(PrinterFormPolicy.FormApplyDecision.SkipSizeMismatch);
    }

    [Fact]
    public void Virtual_printer_wins_over_every_match_result()
    {
        // 就算 Print to PDF 上剛好有同名且尺寸相符的表單也不碰：預選拿不到好處，
        // 卻會改掉使用者的 PDF 輸出設定。
        foreach (var match in Enum.GetValues<PrinterFormMatcher.FormMatch>())
        {
            PrinterFormPolicy.Decide(match, isVirtualPrinter: true)
                .Should().Be(PrinterFormPolicy.FormApplyDecision.SkipVirtualPrinter,
                    "虛擬印表機的判斷優先於比對結果（match={0}）", match);
        }
    }

    [Fact]
    public void Not_found_skips()
    {
        PrinterFormPolicy.Decide(PrinterFormMatcher.FormMatch.NotFound, isVirtualPrinter: false)
            .Should().Be(PrinterFormPolicy.FormApplyDecision.SkipNotFound);
    }

    // ───────────────────────── 與 Electron 端的契約 ─────────────────────────

    [Theory]
    [InlineData(PrinterFormPolicy.FormApplyDecision.SkipVirtualPrinter, "skipped-virtual")]
    [InlineData(PrinterFormPolicy.FormApplyDecision.SkipNotFound, "not-found")]
    [InlineData(PrinterFormPolicy.FormApplyDecision.SkipSizeMismatch, "mismatch")]
    public void Skip_decisions_map_to_the_result_strings_electron_knows(
        PrinterFormPolicy.FormApplyDecision decision, string expected)
    {
        // 這些字串是跨語言契約：electron/print-form-core.ts 的 HELPER_RESULTS 少一個，
        // parseHelperOutput 就會把整包退成 helper-error。
        PrinterFormPolicy.ToResult(decision).Should().Be(expected);
    }

    [Fact]
    public void Apply_has_no_result_string_of_its_own()
    {
        // 寫入之後還可能被驅動拒絕，result 要由實際寫入結果決定，不能在這裡先講死。
        var act = () => PrinterFormPolicy.ToResult(PrinterFormPolicy.FormApplyDecision.Apply);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Every_skip_decision_has_a_result_string()
    {
        // 2026-09-06：判準從「不是 Apply」換成 WillApply——加了第二種 Apply 之後，
        // 舊寫法會把 ApplyIgnoringSize 當成 skip，然後在這裡炸掉。
        var skips = Enum.GetValues<PrinterFormPolicy.FormApplyDecision>()
            .Where(d => !PrinterFormPolicy.WillApply(d));

        foreach (var skip in skips)
        {
            var act = () => PrinterFormPolicy.ToResult(skip);
            act.Should().NotThrow($"新增 skip 理由時必須同時給 electron 端一個看得懂的 result（{skip}）");
        }
    }

    // ───────────── 自訂寬高退路（S3，只有對話框路徑可以用） ─────────────

    [Theory]
    [InlineData(PrinterFormPolicy.FormApplyDecision.SkipNotFound)]
    [InlineData(PrinterFormPolicy.FormApplyDecision.SkipNotListed)]
    [InlineData(PrinterFormPolicy.FormApplyDecision.SkipSizeMismatch)]
    public void 表單名選不到的三格_全部走自訂寬高退路(PrinterFormPolicy.FormApplyDecision formDecision)
    {
        // 表單沒建／建了驅動列不出來／建錯尺寸——三種現場最常見的狀態，
        // 「靠表單 ID」那條路都已經走不通。
        PrinterFormPolicy.DecideCustomSize(formDecision)
            .Should().Be(PrinterFormPolicy.CustomSizeDecision.Apply);
    }

    [Fact]
    public void 表單名選到了就不走退路_先試表單是刻意的順序()
    {
        PrinterFormPolicy.DecideCustomSize(PrinterFormPolicy.FormApplyDecision.Apply)
            .Should().Be(PrinterFormPolicy.CustomSizeDecision.SkipFormSelected);
    }

    [Fact]
    public void 虛擬印表機連退路都不走()
    {
        PrinterFormPolicy.DecideCustomSize(PrinterFormPolicy.FormApplyDecision.SkipVirtualPrinter)
            .Should().Be(PrinterFormPolicy.CustomSizeDecision.SkipVirtualPrinter);
    }

    [Fact]
    public void 每個FormApplyDecision都要在DecideCustomSize有明確歸屬()
    {
        // 日後新增 skip 理由時，這條會逼人回來想「那一格要不要走退路」。
        foreach (var d in Enum.GetValues<PrinterFormPolicy.FormApplyDecision>())
        {
            var act = () => PrinterFormPolicy.DecideCustomSize(d);
            act.Should().NotThrow($"{d} 沒有被 DecideCustomSize 涵蓋");
        }
    }

    // ───────── 「不檢查紙張尺寸」開關（2026-09-06，使用者要求，預設關） ─────────

    [Fact]
    public void 開關預設是關的_不傳等於維持9b的保守行為()
    {
        // 這條鎖的是「預設值」本身。開關的整個安全性建立在「沒人打開就什麼都沒變」，
        // 所以預設值必須是測試看得見的斷言，不能只是簽名裡的一個 = false。
        PrinterFormPolicy.Decide(PrinterFormMatcher.FormMatch.SizeMismatch, isVirtualPrinter: false)
            .Should().Be(PrinterFormPolicy.FormApplyDecision.SkipSizeMismatch);
    }

    [Fact]
    public void 開了不檢查尺寸_名稱對上就選它()
    {
        PrinterFormPolicy.Decide(
                PrinterFormMatcher.FormMatch.SizeMismatch, isVirtualPrinter: false, ignoreSizeMismatch: true)
            .Should().Be(PrinterFormPolicy.FormApplyDecision.ApplyIgnoringSize);
    }

    [Fact]
    public void 開關只鬆綁尺寸_沒有表單就是沒有表單()
    {
        // 這是本開關唯一的邊界：它把「尺寸不符」變成可接受，**不會**憑空生出一張表單。
        // not-found / not-listed 拿不到 dmPaperSize 要的表單 ID，想選也選不了。
        foreach (var match in new[]
                 {
                     PrinterFormMatcher.FormMatch.NotFound,
                     PrinterFormMatcher.FormMatch.NotListed,
                 })
        {
            PrinterFormPolicy.Decide(match, isVirtualPrinter: false, ignoreSizeMismatch: true)
                .Should().NotBe(PrinterFormPolicy.FormApplyDecision.ApplyIgnoringSize,
                    "{0} 是拿不到表單 ID，不是尺寸問題", match);
        }
    }

    [Fact]
    public void 開關管不到虛擬印表機()
    {
        PrinterFormPolicy.Decide(
                PrinterFormMatcher.FormMatch.SizeMismatch, isVirtualPrinter: true, ignoreSizeMismatch: true)
            .Should().Be(PrinterFormPolicy.FormApplyDecision.SkipVirtualPrinter);
    }

    [Fact]
    public void 開關打開後不再走自訂寬高退路()
    {
        // ⚠️ 這正是「由我們設定的尺寸為主」與「只讀名稱」互斥的地方：
        // 選了表單 ⇒ dmPaperSize 指向表單 ID ⇒ 尺寸以表單為準，我們的寬高不再有發言權。
        PrinterFormPolicy.DecideCustomSize(PrinterFormPolicy.FormApplyDecision.ApplyIgnoringSize)
            .Should().Be(PrinterFormPolicy.CustomSizeDecision.SkipFormSelected);
    }

    [Fact]
    public void 明知不符而選用時_紀錄不可以寫成exact()
    {
        // 診斷紀錄要分得出「量過、對的」與「知道不對、使用者要我照做」。
        // 合併成 exact 會讓下一次的「印出來少一截」查不出根因（2026-09-03 那份 log 就是靠這格）。
        PrinterFormPolicy.AppliedResult(PrinterFormPolicy.FormApplyDecision.ApplyIgnoringSize)
            .Should().Be("mismatch-applied");
        PrinterFormPolicy.AppliedResult(PrinterFormPolicy.FormApplyDecision.Apply)
            .Should().Be("exact");
    }

    [Fact]
    public void 兩種Apply都不由ToResult決定結果字串()
    {
        foreach (var d in Enum.GetValues<PrinterFormPolicy.FormApplyDecision>()
                     .Where(PrinterFormPolicy.WillApply))
        {
            var act = () => PrinterFormPolicy.ToResult(d);
            act.Should().Throw<ArgumentOutOfRangeException>($"{d} 的結果要看實際寫入成敗");
        }
    }
}
