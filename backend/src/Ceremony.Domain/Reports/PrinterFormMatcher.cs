namespace Ceremony.Domain.Reports;

/// <summary>
/// 把「報表類型」對應到「印表機驅動裡的自訂表單」——復刻舊系統唯一會主動設定的那一格。
/// </summary>
/// <remarks>
/// 舊系統 reference/old/Ceremony/SignupForm.cs:1770-1787 在跳出 Windows 原生列印對話框之前，
/// 會拿報表的中文名去驅動回報的 PaperSizes 撈同名表單：
///
///     foreach (PaperSize ps in printDialog.PrinterSettings.PaperSizes)
///         if (ps.PaperName == paperSize.PaperName) { pss = ps; break; }   // 註解原文：取得印表機尺寸設定
///
/// 撈到的物件帶著驅動的 RawKind（＝ DEVMODE 的 dmPaperSize 表單 ID），驅動因此會自動套用該表單
/// 綁定的尺寸與紙匣。這就是客訴「舊系統送出列印會自動找到印表機的設定」的全部機制。
///
/// 本類別只做「比對」這件純邏輯（平台中立，macOS 開發機測得到）；真正把結果寫進
/// 每使用者預設 DEVMODE 的 Win32 呼叫在 Ceremony.PrintForm（Windows-only）。
///
/// 決策見 docs/blueprints/print-channel-electron.md 決策 9。
/// </remarks>
public static class PrinterFormMatcher
{
    /// <summary>
    /// 尺寸相符的容差（單邊 mm，寬高各自判定）。
    /// </summary>
    /// <remarks>
    /// 下界：驅動表單尺寸經 System.Drawing 的 PaperSize 回報時單位是 1/100 吋，量化步階 0.254mm；
    /// 0.5mm ≈ 2 個步階，正確建立的表單不會被誤判成不符。
    /// 上界：必須小於 1.0mm，才抓得到舊系統留下的薦牌表單（254.0mm vs 現在的 255mm，差 −1.0mm）。
    /// 這個值恰好把 5 張舊表單切成 docs/design/infrastructure.md runbook 要求的兩組
    /// （收據／普桌本來就對；資料卡／薦牌／文牒必須重建）——PrinterFormMatcherTests 用真實舊值鎖住。
    /// </remarks>
    public const double ToleranceMm = 0.5;

    /// <summary>驅動回報的一張表單。WidthMm/HeightMm 由呼叫端從 1/100 吋換算而來。</summary>
    public readonly record struct DriverForm(string Name, short Kind, double WidthMm, double HeightMm);

    /// <summary>
    /// 列印伺服器上的一張表單（<c>EnumForms</c>）。WidthMm/HeightMm 由呼叫端從微米換算而來。
    /// </summary>
    /// <remarks>
    /// **與 <see cref="DriverForm"/> 是兩份不同的清單，這正是重點**——見 <see cref="FormMatch.NotListed"/>。
    /// 沒有 <c>Kind</c>：伺服器表單不帶驅動的 <c>dmPaperSize</c> 表單 ID，那也正是它選不了的原因。
    /// </remarks>
    public readonly record struct ServerForm(string Name, double WidthMm, double HeightMm);

    public enum FormMatch
    {
        /// <summary>找到同名表單，尺寸也在容差內。</summary>
        Exact,

        /// <summary>找到同名表單，但尺寸不符（多半是舊系統留下的錯誤 form）。</summary>
        SizeMismatch,

        /// <summary>驅動的可選紙張清單裡沒有同名表單，列印伺服器上也沒有——就是真的沒建。</summary>
        NotFound,

        /// <summary>
        /// **表單建好了、尺寸也對，但驅動沒有把它列進可選紙張清單。**
        /// </summary>
        /// <remarks>
        /// 2026-08-29 現場回報的形狀：使用者在「列印伺服器內容 → 表單」建了六張，
        /// 但程式只讀得到其中兩張，而且**會隨「列印喜好設定」目前選哪張紙而變**——
        /// 喜好設定選薦牌就讀得到薦牌、改選普桌就換成讀得到普桌。
        ///
        /// 原因是兩份清單不同：我們比對的是 <c>DeviceCapabilities(DC_PAPERNAMES)</c>，
        /// 那只包含**驅動內建的紙張 ＋ 已做「表單至紙匣指派」的 ＋ 目前被選為喜好設定的那一張**；
        /// 而「列印喜好設定」的紙張下拉是驅動自己的 UI，走另一條路，所以那裡六張全看得到。
        /// 使用者因此看到的是「明明建了、下拉選得到，系統卻說沒有」。
        ///
        /// 分出這一格**不會**讓那張紙變得選得到（沒有 <c>Kind</c> 就寫不進 <c>dmPaperSize</c>），
        /// 它解決的是另一件事：<see cref="NotFound"/> 的訊息會叫現場去「建立表單」，
        /// 而表單明明已經建好——重建幾次都一樣。這一格讓訊息改指向真正該做的動作
        /// （印表機內容 → 裝置設定 → 表單至紙匣指派）。
        /// </remarks>
        NotListed,
    }

    /// <param name="Match">比對結果。</param>
    /// <param name="FormName">我們要找的表單名（不論找到與否都會填，診斷紀錄要用）。</param>
    /// <param name="Form">命中的驅動表單；NotFound 時為 null。</param>
    /// <param name="WidthDiffMm">實際寬 − 期望寬；SizeMismatch 時才有意義。</param>
    /// <param name="HeightDiffMm">實際高 − 期望高；SizeMismatch 時才有意義。</param>
    public readonly record struct MatchResult(
        FormMatch Match,
        string FormName,
        DriverForm? Form,
        double WidthDiffMm,
        double HeightDiffMm);

    /// <summary>
    /// 依報表類型在驅動表單清單裡找對應的表單。
    /// </summary>
    /// <remarks>
    /// 幾個刻意的行為：
    /// - 同名多張只取第一張（逐行對齊舊系統的 <c>break</c>）。
    /// - 找不到就是 NotFound，**絕不**退回尺寸相近的別張表單：收據與校正頁都是 21×29.7、
    ///   名稱卻不同（「收據」／「A4」），靜默代換會變成「印在別種報表的紙上而沒有任何訊號」。
    ///   ⚠️ 這條原本的例子是 datacard／worshipcard，2026-09-06 那兩者改成**刻意共用**
    ///   同一個表單名之後不再適用——**但規則本身沒變**：共用是 <see cref="ReportPageSizes"/>
    ///   裡明列的決定，不是本函式在尺寸吻合時自己代換出來的。兩者的差別就是「宣告」與「猜測」。
    /// - 尺寸不符**仍然回傳該表單**與差值：本類別只回答「驅動裡有沒有這張紙、對不對」，
    ///   要不要拿它去寫每使用者預設 DEVMODE 是另一個問題，答案在 <see cref="PrinterFormPolicy"/>
    ///   （2026-08-06 起是「不寫」）。兩件事分開的理由是它們的取捨基準不同：這裡只看比對，
    ///   那裡要權衡「動全域共用狀態」的代價。
    /// </remarks>
    /// <exception cref="ArgumentException">reportType 不在 ReportPageSizes 表內。</exception>
    public static MatchResult Match(string? reportType, IReadOnlyList<DriverForm> forms)
    {
        if (!ReportPageSizes.TryGet(reportType, out var size))
            throw new ArgumentException($"未知的報表類型：{reportType}", nameof(reportType));

        ArgumentNullException.ThrowIfNull(forms);

        foreach (var form in forms)
        {
            // 驅動表單名以序數比對：這是要送進 DEVMODE 的識別字串，不做文化相關的正規化。
            if (!string.Equals(form.Name, size.FormName, StringComparison.Ordinal)) continue;

            var dw = form.WidthMm - size.WidthMm;
            var dh = form.HeightMm - size.HeightMm;
            var ok = Math.Abs(dw) <= ToleranceMm && Math.Abs(dh) <= ToleranceMm;
            return new MatchResult(ok ? FormMatch.Exact : FormMatch.SizeMismatch, size.FormName, form, dw, dh);
        }

        return new MatchResult(FormMatch.NotFound, size.FormName, null, 0, 0);
    }

    /// <summary>
    /// 用列印伺服器的表單清單把 <see cref="FormMatch.NotFound"/> 再分一次類。
    /// </summary>
    /// <remarks>
    /// <para>
    /// **只在驅動清單找不到時才有事做**，其餘結果原樣回傳——驅動清單裡有的那張才是真正選得到的，
    /// 伺服器清單不該有機會推翻它。
    /// </para>
    /// <para>
    /// 三種分法對應三個完全不同的現場動作，這正是分開的理由：
    /// <list type="bullet">
    /// <item><b>伺服器也沒有</b> → 維持 <see cref="FormMatch.NotFound"/>：照 runbook **建立表單**。</item>
    /// <item><b>伺服器有、尺寸不符</b> → <see cref="FormMatch.SizeMismatch"/>：**重建**那張表單。
    /// 尺寸錯是更該先修的問題，指派紙匣也救不了它，所以優先於 NotListed。</item>
    /// <item><b>伺服器有、尺寸也對</b> → <see cref="FormMatch.NotListed"/>：表單沒問題，
    /// 要做的是**表單至紙匣指派**（或本次自己在對話框選紙）。</item>
    /// </list>
    /// </para>
    /// <para>
    /// 回傳的 <c>Form</c> 一律是 null：伺服器表單沒有驅動的表單 ID，拿不到 <c>Kind</c> 就寫不進
    /// <c>dmPaperSize</c>。**這支函式改的是我們怎麼「說」，不是我們能怎麼「做」。**
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentException">reportType 不在 ReportPageSizes 表內。</exception>
    public static MatchResult Refine(
        string? reportType, MatchResult driverResult, IReadOnlyList<ServerForm> serverForms)
    {
        if (!ReportPageSizes.TryGet(reportType, out var size))
            throw new ArgumentException($"未知的報表類型：{reportType}", nameof(reportType));

        ArgumentNullException.ThrowIfNull(serverForms);

        if (driverResult.Match != FormMatch.NotFound) return driverResult;

        foreach (var form in serverForms)
        {
            // 與驅動清單同一套序數比對：這是同一個名字契約的兩份來源。
            if (!string.Equals(form.Name, size.FormName, StringComparison.Ordinal)) continue;

            var dw = form.WidthMm - size.WidthMm;
            var dh = form.HeightMm - size.HeightMm;
            var ok = Math.Abs(dw) <= ToleranceMm && Math.Abs(dh) <= ToleranceMm;
            return new MatchResult(
                ok ? FormMatch.NotListed : FormMatch.SizeMismatch, size.FormName, null, dw, dh);
        }

        return driverResult;
    }
}
