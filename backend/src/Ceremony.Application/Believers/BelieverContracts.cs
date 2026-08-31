namespace Ceremony.Application.Believers;

/// <summary>
/// 搜尋條件。對應 BelieverForm.cs:35-44 (btnSearch_Click)。
/// </summary>
/// <param name="SearchKey">
/// 單一關鍵字（2026-07-27 加）：OR 比對 Name/Phone/陽上 1-6/往生 1-6 共 14 欄，
/// 對應舊 NewSignupForm.cs:715-722 (LoadBelievers 的 txtQ)。與其餘欄位條件為 AND。
/// </param>
public sealed record BelieverSearchQuery(
    string? Name = null,
    string? Phone = null,
    string? HallName = null,
    string? LivingName = null,
    string? DeadName = null,
    string? SearchKey = null,
    // 2026-08-31：分頁（捲到底續載）。置於尾端且帶預設值，既有建構點免改。
    // clamp 規則與 signups 共用 SignupQueryNormalizer 的常數，見 SearchBelieversHandler。
    int Page = 1,
    int PageSize = BelieverPaging.DefaultPageSize);

/// <summary>信眾搜尋的分頁常數。刻意與 signups 同值，兩頁的續載節奏一致。</summary>
public static class BelieverPaging
{
    public const int DefaultPageSize = 200;
    public const int MaxPageSize = 500;
}

/// <summary>
/// 信眾列表 read-model。對應舊 BelieverViewModel (BelieverForm.cs:368-396)。
/// EmployeeTypeTitle 為計算欄位（1=非員工, 2=大殿, 3=地藏殿）。
/// </summary>
public sealed record BelieverListItem(
    Guid Id,
    int EmployeeType,
    string EmployeeTypeTitle,
    string? HallName,
    string Name,
    string? Phone,
    bool IsFixedNumber,
    int? MailZipcodeId,
    string? MailCity,
    string? MailArea,
    string? MailAddress,
    int? TextZipcodeId,
    string? TextCity,
    string? TextArea,
    string? TextAddress,
    string?[] LivingNames,
    string?[] DeadNames);

/// <summary>信眾搜尋的一批結果。</summary>
/// <remarks>
/// <paramref name="Total"/> **僅在 Page == 1 為真總數；Page &gt; 1 為 null（未計算）**——
/// 與 <c>SignupListResponse</c> 同語意，理由見該處。
/// </remarks>
public sealed record BelieverListResponse(
    IReadOnlyList<BelieverListItem> Items,
    int? Total,
    int Page = 1,
    int PageSize = BelieverPaging.DefaultPageSize);

/// <summary>信眾搜尋的一批結果（repository 層）。</summary>
public sealed record BelieverPage(IReadOnlyList<BelieverListItem> Items, int? Total);

/// <summary>
/// 新增 / 更新請求。POST 與 PUT 共用結構。
/// 對應 BelieverForm.cs:101-185 (btnConfirm_Click 雙路徑)。
/// </summary>
public sealed record BelieverUpsertRequest(
    int EmployeeType,
    string Name,
    string MailAddress,
    string? HallName = null,
    string? Phone = null,
    bool IsFixedNumber = false,
    int? MailZipcodeId = null,
    int? TextZipcodeId = null,
    string? TextAddress = null,
    IReadOnlyList<string?>? LivingNames = null,
    IReadOnlyList<string?>? DeadNames = null);
