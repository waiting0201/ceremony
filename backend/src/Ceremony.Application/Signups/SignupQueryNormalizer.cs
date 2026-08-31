namespace Ceremony.Application.Signups;

/// <summary>
/// 報名查詢條件的正規化（sentinel → null）與分頁參數 clamp。
/// </summary>
/// <remarks>
/// 原本住在 <c>SearchSignupsHandler.Normalize</c>，2026-08-31 抽出成靜態類別。
/// 動機：<see cref="ExportSignupsHandler"/> 與批次列印的「依搜尋條件」模式改成直接打 repository
/// （不能被分頁截斷，見 <c>ISignupRepository.SearchAllAsync</c>），若各自重寫一套正規化，
/// 就會出現「搜尋看到 100 筆、匯出出來 98 筆」這種半年後才被發現的 bug。
/// 三個呼叫點（搜尋 / 匯出 / 依條件列印）共用這一份。
///
/// Blueprint: docs/blueprints/api-endpoints/get-signups.md
/// </remarks>
public static class SignupQueryNormalizer
{
    /// <summary>續載 UX 的預設批次大小。</summary>
    /// <remarks>
    /// 刻意大於 performance.md 舊約定的 50：捲到底續載時 pageSize 直接決定 round trip 次數
    /// （21,607 筆時 200 → 109 批、50 → 433 批），而每一批都是一次重新掃描。
    /// 200 列 × 40 欄 ≈ 100–200 KB，區網內可忽略。
    /// </remarks>
    public const int DefaultPageSize = 200;

    /// <summary>單批上限。超過一律 clamp，不回 400（搜尋不該因分頁參數壞掉而整個失敗）。</summary>
    public const int MaxPageSize = 500;

    public static SignupSearchQuery Normalize(SignupSearchQuery q)
    {
        // 編號區間：0 視同未填（沿用舊系統語意）；只填一端 → 兩端同值＝只查那一筆編號。
        // 起 > 迄 不在這裡擋（前端已擋並提示「編號錯誤」，對齊批次列印）；真的送進來就是 >=/<= 交集為空。
        var start = q.NumberStart is 0 ? null : q.NumberStart;
        var end = q.NumberEnd is 0 ? null : q.NumberEnd;
        start ??= end;
        end ??= start;

        // 對齊舊系統的「空值/sentinel = 不加 WHERE」邏輯
        return q with
        {
            SearchKey = string.IsNullOrWhiteSpace(q.SearchKey) ? null : q.SearchKey.Trim(),
            CeremonyCategoryId = q.CeremonyCategoryId == Guid.Empty ? null : q.CeremonyCategoryId,
            SignupType = q.SignupType is -1 ? null : q.SignupType,
            NumberStart = start,
            NumberEnd = end,
            Page = q.Page < 1 ? 1 : q.Page,
            PageSize = q.PageSize switch
            {
                < 1 => DefaultPageSize,
                > MaxPageSize => MaxPageSize,
                _ => q.PageSize,
            },
        };
    }
}
