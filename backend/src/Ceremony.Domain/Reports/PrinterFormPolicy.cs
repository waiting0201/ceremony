namespace Ceremony.Domain.Reports;

/// <summary>
/// 決定「這次列印該不該去動驅動的每使用者預設 DEVMODE」。
/// </summary>
/// <remarks>
/// <para>
/// 為什麼這個判斷值得獨立一個類別：舊系統（reference/old/Ceremony/SignupForm.cs:1770-1787）
/// 把比對到的 PaperSize 塞進**自己那份** PrintDocument 的 PageSettings——process-local、隨程式結束消失、
/// 值還是驅動自己給的現成物件。新系統送印走 Chromium PDF 檢視器 → PrintDlgEx，手上沒有 PrintDocument
/// 可綁，唯一的注入點是**每使用者預設 DEVMODE**（SetPrinter Level 9），那是全域且持久化的：
/// 寫壞會外溢到 Word/Excel，還原沒跑到就留在那裡。
/// </para>
/// <para>
/// 也就是說，同樣一個「自動選對紙」的功能，新系統的失敗代價比舊系統高一個數量級——
/// 2026-08-05 的客訴 <c>0x80010105</c> 就是這條路徑上的第一發。既然代價不對稱，門檻就必須不對稱：
/// <b>只有「確定會讓列印變好」的情況才動那份共用狀態，其餘一律不碰。</b>
/// </para>
/// <para>
/// 元教訓照 2026-08-05 辦理：Ceremony.PrintForm 是 net10.0-windows 的 exe，macOS 開發機與 CI 都跑不到，
/// 任何不需要 Win32 handle 的邏輯留在那裡等於沒有測試。這裡是純函式，
/// <c>PrinterFormPolicyTests</c> 在 macOS 上就鎖得住。
/// 決策見 docs/blueprints/print-channel-electron.md 決策 9b。
/// </para>
/// </remarks>
public static class PrinterFormPolicy
{
    /// <summary>要不要寫入每使用者預設 DEVMODE，以及不寫的話是為什麼。</summary>
    public enum FormApplyDecision
    {
        /// <summary>找到同名表單且尺寸相符——預設之下唯一會去動共用狀態的情況。</summary>
        Apply,

        /// <summary>
        /// 找到同名表單、尺寸**不符**，但使用者開了「不檢查紙張尺寸」⇒ 照樣選它（2026-09-06）。
        /// </summary>
        /// <remarks>
        /// <para>
        /// 與 <see cref="Apply"/> 分成兩格而不是共用一格，理由只有一個：**診斷紀錄不能說謊**。
        /// 兩者對驅動做的事完全相同（寫 <c>dmPaperSize</c> ＝該表單 ID），但一個是「量過、對的」，
        /// 另一個是「知道不對、使用者要我照做」。合併成 <c>exact</c> 會讓下一個看 log 的人
        /// （很可能是幾個月後的我們自己）以為尺寸已經對上了——2026-09-03 那份 log 之所以能把
        /// 「普桌資料卡 5mm」查出來，靠的就是 <c>mismatch</c> 這格沒有被寫成 <c>exact</c>。
        /// </para>
        /// <para>
        /// ⚠️ **選了表單就是以「表單的尺寸」為準，不是我們的**：<c>dmPaperSize</c> 一旦指向表單 ID，
        /// <c>dmPaperWidth/Length</c> 就必須歸零（決策 9a 的旗標與值同進退），
        /// 我們在 <c>ReportPageSizes</c> 的值只剩「畫多大」的作用。所以這一格的代價是
        /// **表單比內容小的部分會被靜默裁掉**（同 2026-07-17「薦牌 5 位只印出 3 位」的形狀）。
        /// </para>
        /// </remarks>
        ApplyIgnoringSize,

        /// <summary>預設印表機是虛擬印表機（Print to PDF／XPS／OneNote…）。</summary>
        SkipVirtualPrinter,

        /// <summary>驅動沒有同名表單。</summary>
        SkipNotFound,

        /// <summary>找到同名表單，但尺寸不符。</summary>
        SkipSizeMismatch,

        /// <summary>
        /// 表單建好了、尺寸也對，但驅動沒把它列進可選紙張清單（<see cref="PrinterFormMatcher.FormMatch.NotListed"/>）。
        /// </summary>
        SkipNotListed,
    }

    /// <summary>
    /// 依比對結果與印表機性質決定是否寫入。
    /// </summary>
    /// <param name="match">
    /// <see cref="PrinterFormMatcher.Match(string?, IReadOnlyList{PrinterFormMatcher.DriverForm})"/> 的結果。
    /// </param>
    /// <param name="isVirtualPrinter">預設印表機是否為虛擬印表機。</param>
    /// <param name="ignoreSizeMismatch">
    /// 使用者開了「自動選紙：不檢查紙張尺寸」（2026-09-06，預設 <c>false</c>）。
    /// </param>
    /// <remarks>
    /// 三條 Skip 的理由各自不同，不要合併成一個布林：
    /// <list type="bullet">
    /// <item>
    /// <b>虛擬印表機</b>：Print to PDF 這類機器上的「紙張」跟實體套印無關，預選拿不到任何好處，
    /// 卻照樣把使用者的 PDF 輸出設定改掉。優先於比對結果判斷——就算它剛好有同名表單也不碰。
    /// </item>
    /// <item>
    /// <b>NotFound</b>：本來就沒東西可選（現況即如此，這裡只是把它寫成明確的一格）。
    /// </item>
    /// <item>
    /// <b>NotListed</b>（2026-08-29）：表單存在且尺寸正確，但驅動的可選紙張清單裡沒有它
    /// ⇒ **我們拿不到 <c>dmPaperSize</c> 要的表單 ID，想寫也寫不了**。所以它與 NotFound 一樣是 Skip，
    /// 差別**完全在於要告訴現場什麼**：NotFound 是「去建表單」，NotListed 是「表單沒問題，
    /// 去做表單至紙匣指派」。合併成同一格就等於把現場推去重建一張已經建對的表單。
    /// </item>
    /// <item>
    /// <b>SizeMismatch</b>：<b>2026-08-06 推翻 2026-08-04 的決定</b>。原本的理由是「選錯尺寸的同名表單
    /// 頂多等比縮幾 %，停在 A4 則整份位移數公分完全不能用」——那個比較忽略了第三個選項：
    /// 不寫入 ≠ 停在 A4，而是停在使用者目前的預設紙，且我們會在檢視器標題請他手動選紙
    /// （他仍然選得到那張表單）。所以最壞情況是多按幾下，不是印壞。
    /// 用「多按幾下」去換掉「動全域 DEVMODE」這個高代價動作，在尺寸本來就已經錯了的前提下划算。
    /// 而且 SizeMismatch 幾乎都代表現場表單建錯（多半是舊系統留下的），正解是照 runbook 重建，
    /// 靜默替他套一張已知不對的紙只會讓那件事更晚被發現。
    /// </item>
    /// </list>
    /// <para>
    /// <b>2026-09-06：SizeMismatch 那條加了一個使用者可開的例外</b>（<paramref name="ignoreSizeMismatch"/>，
    /// 預設關）。使用者的要求是「自動選紙只讀名稱就好」。上面那段推理**沒有被推翻**——
    /// 它說的是「預設值該站哪一邊」，而預設值仍然站在「不碰」。加開關是因為那段推理有一個前提：
    /// 「最壞情況只是多按幾下」。當現場那張表單短期內改不了、而每一份都要手動選紙時，
    /// 「多按幾下」乘上一場法會的列印量就不再是小事，而那個代價由現場承擔、也只有現場算得出來。
    /// </para>
    /// <para>
    /// ⚠️ 開關**不會**讓「我們的尺寸為主」——正好相反，見 <see cref="FormApplyDecision.ApplyIgnoringSize"/>。
    /// 真正「以我們的尺寸為主」的是 <see cref="DecideCustomSize"/> 那條退路，
    /// 而開關打開之後那條退路就**不會**再走（表單已經選到了）。兩者互斥是 DEVMODE 的規則，不是我們的選擇。
    /// </para>
    /// <para>
    /// 虛擬印表機仍然優先：開關管的是「尺寸對不對」，不是「這台機器該不該碰」。
    /// </para>
    /// </remarks>
    public static FormApplyDecision Decide(
        PrinterFormMatcher.FormMatch match, bool isVirtualPrinter, bool ignoreSizeMismatch = false)
    {
        if (isVirtualPrinter) return FormApplyDecision.SkipVirtualPrinter;

        return match switch
        {
            PrinterFormMatcher.FormMatch.Exact => FormApplyDecision.Apply,
            PrinterFormMatcher.FormMatch.SizeMismatch when ignoreSizeMismatch
                => FormApplyDecision.ApplyIgnoringSize,
            PrinterFormMatcher.FormMatch.SizeMismatch => FormApplyDecision.SkipSizeMismatch,
            PrinterFormMatcher.FormMatch.NotFound => FormApplyDecision.SkipNotFound,
            PrinterFormMatcher.FormMatch.NotListed => FormApplyDecision.SkipNotListed,
            _ => FormApplyDecision.SkipNotFound,
        };
    }

    /// <summary>走不走「自訂寬高」那條退路（**只有對話框路徑可以用**）。</summary>
    public enum CustomSizeDecision
    {
        /// <summary>表單名比對沒選到，改用 <c>DMPAPER_USER</c> ＋ 自訂寬高。</summary>
        Apply,

        /// <summary>虛擬印表機——與 <see cref="FormApplyDecision.SkipVirtualPrinter"/> 同理，不碰。</summary>
        SkipVirtualPrinter,

        /// <summary>表單名已經選到了，不需要退路。</summary>
        SkipFormSelected,
    }

    /// <summary>
    /// 表單名比對之後，要不要退到自訂寬高。
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>順序是刻意的：先試表單名，選不到才給寬高。</b> 表單那條是現行行為、已經驗過，風險最低；
    /// 自訂寬高會改變幾何輸入（驅動可能夾到最近的內建紙），所以它是**退路**不是首選。
    /// </para>
    /// <para>
    /// <c>not-found</c>／<c>not-listed</c>／<c>mismatch</c> 三格全部走退路，理由各自不同但結論相同：
    /// 表單沒建、建了驅動列不出來、建錯尺寸——三種情況下「靠表單 ID」這條路都已經走不通，
    /// 而它們正是現場最常見的三種狀態。9b 當年之所以在 <c>mismatch</c> 選擇不寫，
    /// 是因為唯一的替代動作是**動全域 DEVMODE**；退路不碰全域狀態，那個取捨不成立。
    /// </para>
    /// </remarks>
    public static CustomSizeDecision DecideCustomSize(FormApplyDecision formDecision) => formDecision switch
    {
        FormApplyDecision.Apply or FormApplyDecision.ApplyIgnoringSize
            => CustomSizeDecision.SkipFormSelected,
        FormApplyDecision.SkipVirtualPrinter => CustomSizeDecision.SkipVirtualPrinter,
        _ => CustomSizeDecision.Apply,
    };

    /// <summary>
    /// 決策對應到 helper 輸出的 <c>result</c> 字串。
    /// </summary>
    /// <remarks>
    /// 這些字串是 helper 與 Electron 端的契約，electron/print-form-core.ts 的 <c>HELPER_RESULTS</c>
    /// 必須逐一對得上（多一個少一個都會讓 parseHelperOutput 退成 helper-error）。
    /// <c>Apply</c>／<c>ApplyIgnoringSize</c> 沒有對應字串：實際寫入還可能被驅動拒絕，
    /// 結果由呼叫端在寫入後決定（成功時分別是 <c>exact</c> 與 <c>mismatch-applied</c>）。
    /// </remarks>
    public static string ToResult(FormApplyDecision decision) => decision switch
    {
        FormApplyDecision.SkipVirtualPrinter => "skipped-virtual",
        FormApplyDecision.SkipNotFound => "not-found",
        FormApplyDecision.SkipSizeMismatch => "mismatch",
        FormApplyDecision.SkipNotListed => "not-listed",
        _ => throw new ArgumentOutOfRangeException(
            nameof(decision), decision, "Apply 的結果要看實際寫入成敗，不由本函式決定"),
    };

    /// <summary>這個決策要不要真的去選那張表單（兩種 Apply 都算）。</summary>
    /// <remarks>
    /// 存在的理由是**呼叫端不要再寫 <c>!= Apply</c>**：2026-09-06 加第二種 Apply 時，
    /// 兩條送印路徑各有一處那樣的比較，漏改任何一處就會變成「決定要選、卻走進不選的分支」。
    /// 收成一支函式之後，未來再加第三種 Apply 只要改這裡。
    /// </remarks>
    public static bool WillApply(FormApplyDecision decision)
        => decision is FormApplyDecision.Apply or FormApplyDecision.ApplyIgnoringSize;

    /// <summary>寫入成功之後的 <c>result</c> 字串（<c>exact</c> ／ <c>mismatch-applied</c>）。</summary>
    /// <remarks>
    /// **兩條送印路徑共用**，否則同一台機器會依「用哪條路印」在 log 裡得到兩種說法——
    /// 那正是 <see cref="PrinterFormMatcher.FormMatch.NotListed"/> 當初被迫兩邊同步的原因。
    /// </remarks>
    public static string AppliedResult(FormApplyDecision decision)
        => decision == FormApplyDecision.ApplyIgnoringSize ? "mismatch-applied" : "exact";
}
