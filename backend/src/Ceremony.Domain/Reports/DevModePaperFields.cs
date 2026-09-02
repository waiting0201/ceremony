namespace Ceremony.Domain.Reports;

/// <summary>
/// DEVMODE 三個紙張欄位（<c>dmPaperSize</c> / <c>dmPaperWidth</c> / <c>dmPaperLength</c>）
/// 與 <c>dmFields</c> 旗標之間的一致性規則。
/// </summary>
/// <remarks>
/// **為什麼這幾行值得獨立成一個型別**：它們是 2026-08-05 客訴「選了印表機卻跳
/// 『您的印表機已發生未預期的設定問題 0x80010105』」的根因所在。真正寫入 DEVMODE 的
/// <c>Ceremony.PrintForm</c> 是 Windows-only exe，macOS 開發機連測都跑不了；
/// 而這裡是純位元運算，跟 <see cref="PrinterFormMatcher"/> 同樣平台中立、測得到。
///
/// **不變式：旗標與值必須同進退。** <c>dmFields</c> 的某個旗標沒設，代表對應欄位「未使用」，
/// 唯一合法的未使用值是 0。留下「旗標清掉、值還在」的組合會讓 DEVMODE 處於自相矛盾的狀態——
/// v4 驅動在做 DEVMODE → PrintTicket 轉換（列印對話框開啟、進「印表機內容」時都會做）
/// 可能因此丟例外，Windows 就顯示那句 <c>RPC_E_SERVERFAULT (0x80010105)</c>。
///
/// 決策見 docs/blueprints/print-channel-electron.md 決策 9。
/// </remarks>
public static class DevModePaperFields
{
    /// <summary>dmPaperSize 有效。</summary>
    public const uint PaperSize = 0x00000002;

    /// <summary>dmPaperLength 有效（0.1mm 為單位的自訂長度）。</summary>
    public const uint PaperLength = 0x00000004;

    /// <summary>dmPaperWidth 有效（0.1mm 為單位的自訂寬度）。</summary>
    public const uint PaperWidth = 0x00000008;

    /// <summary>本型別負責的三個位元；其餘位元一律不碰。</summary>
    public const uint Mask = PaperSize | PaperLength | PaperWidth;

    /// <summary><c>DMPAPER_USER</c>：dmPaperSize 的「自訂尺寸」保留值。</summary>
    public const short PaperKindUser = 256;

    /// <summary>
    /// 改用**自訂寬高**（<c>DMPAPER_USER</c> ＋ <c>dmPaperWidth</c>／<c>dmPaperLength</c>）時該有的 <c>dmFields</c>。
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>這是 <see cref="ForFormSelection"/> 的鏡像，而且兩者絕不可同時生效。</b>
    /// 選表單時寬高必須歸零（殘留的自訂寬高會與 dmPaperSize 打架，實務上寬高常會贏 ⇒
    /// 等同退回「驅動不認得的 Custom 尺寸」，正是 v2.3.7 讓三種報表同時失準的形狀）；
    /// 反過來走自訂尺寸時，三個旗標都要設，值也都要寫。不變式仍然是「旗標與值同進退」。
    /// </para>
    /// <para>
    /// <b>它解決什麼</b>（決策 9f 登記的根本解法）：<c>DC_PAPERNAMES</c> 只列出「驅動內建 ＋ 已做過
    /// 表單至紙匣指派 ＋ 目前選中的那一張」，而紙匣數量是硬限制（1 紙匣 + 1 手送 vs 六張表單）
    /// ⇒ 靠表單名比對的路，<c>not-listed</c> 治標治不完。直接給寬高就不需要表單 ID，
    /// 也就不需要現場建六張表單、做紙匣指派。
    /// </para>
    /// <para>
    /// <b>⚠️ 為什麼只能在對話框路徑用</b>：檢視器路徑改的是**每使用者預設 DEVMODE**（全域、持久化），
    /// 在那裡塞自訂尺寸會外溢到 Word/Excel；對話框路徑改的是我們自己帶進對話框的那份 copy，
    /// 用完即棄。同一段位元運算，代價差一個數量級。
    /// </para>
    /// <para>
    /// <b>⚠️ 寫完必須回讀驗證。</b> 不少驅動會靜默忽略自訂尺寸，或夾到最近的內建紙張——
    /// 那會變成「我們以為給了 11.5×25.5，驅動其實給 A4」，而 1:1 之下這種錯是整份跑掉。
    /// 回讀不符時要退回原本的行為並記 <c>custom-size-rejected</c>。
    /// </para>
    /// </remarks>
    public static uint ForCustomSize(uint currentFields) =>
        currentFields | PaperSize | PaperWidth | PaperLength;

    /// <summary>mm → DEVMODE 的 0.1mm 單位。超出 short 範圍回 0（呼叫端當成「不能用自訂尺寸」）。</summary>
    /// <remarks>
    /// 六種報表最大是文牒 365mm ⇒ 3650，離 short 上限 32767 很遠；回 0 是防呆，不是常態路徑。
    /// </remarks>
    public static short ToTenthsMm(double mm)
    {
        if (!double.IsFinite(mm) || mm <= 0) return 0;
        double tenths = Math.Round(mm * 10);
        return tenths is > 0 and <= short.MaxValue ? (short)tenths : (short)0;
    }

    /// <summary>回讀之後，這份 DEVMODE 是不是真的照我們給的自訂尺寸走。</summary>
    /// <remarks>
    /// 四個條件缺一不可：三個旗標都在、kind 是 <see cref="PaperKindUser"/>、寬高都對得上。
    /// 驅動只要動了其中任何一格（常見是把 kind 換回內建紙），這次自訂尺寸就是**沒生效**，
    /// 而沒生效卻以為生效，在 1:1 之下就是整份印歪。
    /// </remarks>
    public static bool IsCustomSizeApplied(
        short currentKind, uint currentFields, short currentWidth, short currentLength,
        short wantedWidth, short wantedLength) =>
        (currentFields & Mask) == Mask &&
        currentKind == PaperKindUser &&
        currentWidth == wantedWidth &&
        currentLength == wantedLength;

    /// <summary>
    /// 選定驅動表單（<c>dmPaperSize = kind</c>）之後該有的 <c>dmFields</c>。
    /// </summary>
    /// <remarks>
    /// 殘留的自訂寬高會與 <c>dmPaperSize</c> 打架（實務上寬高常會贏），那等同退回
    /// 「驅動不認得的 Custom 尺寸」——正是 v2.3.7 讓三種報表同時失準的形狀。
    /// **清掉旗標的同時，呼叫端必須把 <c>dmPaperWidth</c>/<c>dmPaperLength</c> 一併寫 0**
    /// （見 <see cref="DevModePaperFields"/> 的不變式），否則就是 0x80010105 那個 bug。
    /// </remarks>
    public static uint ForFormSelection(uint currentFields) =>
        (currentFields | PaperSize) & ~(PaperLength | PaperWidth);

    /// <summary>
    /// 還原時的 <c>dmFields</c>：只把三個紙張位元換回快照當時的值，**其餘位元保留現況**。
    /// </summary>
    /// <remarks>
    /// 不能整包 <c>dmFields</c> 蓋回去。apply 到 restore 之間，使用者完全可能在原生列印對話框按
    /// 「內容」改過方向／雙面／紙匣——那個 UI 寫的就是同一份每使用者預設 DEVMODE。
    /// 整包覆寫會把那些旗標清掉、對應的值卻留在結構裡，於是**還原這個動作本身**又生出一份
    /// 自相矛盾的 DEVMODE。這是同一個 bug 的第二個入口。
    /// </remarks>
    public static uint ForRestore(uint currentFields, uint snapshotFields) =>
        (currentFields & ~Mask) | (snapshotFields & Mask);

    /// <summary>
    /// 現況是否已經是我們要的表單，因而完全不必寫入。
    /// </summary>
    /// <remarks>
    /// 三個條件缺一不可：表單 ID 相同、<c>DM_PAPERSIZE</c> **有設**（沒設的話 <c>dmPaperSize</c>
    /// 只是一個被驅動忽略的殘值，「相同」不代表生效）、且沒有殘留的自訂寬高旗標。
    /// 回 <c>true</c> 時呼叫端會跳過 <c>SetPrinter</c>，也就不寫還原 journal——所以判斷太寬鬆
    /// 會讓真正該修的機器修不到，判斷太嚴則只是多寫一次驅動設定。
    /// </remarks>
    public static bool AlreadySelected(short currentKind, uint currentFields, short wantedKind) =>
        currentKind == wantedKind &&
        (currentFields & PaperSize) != 0 &&
        (currentFields & (PaperWidth | PaperLength)) == 0;
}
