namespace Ceremony.Application.Signups;

/// <summary>
/// 報名查詢條件 — 對應 <c>SignupForm.LoadSearchSignups</c> 的 UI 控件。
/// </summary>
/// <remarks>
/// AND 群組：Year/Ceremony/SignupType/NumberStart..NumberEnd；OR 群組：scope* + IsFixedNumber。
/// 詳見 docs/blueprints/api-endpoints/get-signups.md OR 群組規則。
///
/// 2026-07-31：編號由單值改為起迄區間。只給一端＝該端當起也當迄（只查那一筆編號）；
/// 兩端皆空＝不過濾（沿用舊系統 Number 空白/0 的語意）。正規化在 <see cref="SignupQueryNormalizer"/>。
///
/// 2026-08-31：加入分頁（Page/PageSize）與整組反向排序（SortDesc）。三者皆置於尾端且帶預設值，
/// 既有位置式/具名建構點免改。分頁的取捨見 docs/blueprints/api-endpoints/get-signups.md。
/// </remarks>
public sealed record SignupSearchQuery(
    int? Year = null,
    bool IsScope = false,
    Guid? CeremonyCategoryId = null,
    int? SignupType = null,
    int? NumberStart = null,
    int? NumberEnd = null,
    string? SearchKey = null,
    bool ScopeName = false,
    bool ScopeLivingName = false,
    bool ScopeDeadName = false,
    bool ScopePhone = false,
    bool ScopeRemark = false,
    bool IsFixedNumber = false,
    int Page = 1,
    int PageSize = SignupQueryNormalizer.DefaultPageSize,
    bool SortDesc = false);

/// <summary>
/// 報名列表項，欄位對應既有 <c>dbo.SignupView</c>。
/// </summary>
public sealed record SignupListItem(
    Guid Id,
    int Year,
    Guid CeremonyCategoryId,
    string? CeremonyTitle,
    int SignupType,
    string? NumberTitle,
    int? Number,
    int? Fee,
    string? Employee,
    Guid? BelieverId,
    string? Name,
    string? HallName,
    string? Phone,
    bool IsFixedNumber,
    string?[] LivingNames,
    string?[] DeadNames,
    string? MailCity,
    string? MailZone,
    string? MailZipcode,
    string? MailAddress,
    string? TextCity,
    string? TextZone,
    string? TextZipcode,
    string? TextAddress,
    int? PrepayYear,
    Guid? PrepayCeremonyCategoryId,
    string? PrepayCeremonyTitle,
    string? Remark,
    string? AdminName,
    DateTime? CreateDate,
    // per-signup 員工類型數值（2026-07-21）：前端 select 載入需 1/2/3；字串 Employee 為對應顯示 title。
    // 置於尾端且帶預設值，既有位置式建構點免改。SignupView 以 COALESCE(S.EmployeeType, B.EmployeeType) 提供。
    int? EmployeeType = null);

/// <summary>報名搜尋的一批結果。</summary>
/// <remarks>
/// <paramref name="Total"/> **只在 Page == 1 保證為符合條件的真總數；Page &gt; 1 一律為 null（未計算）**。
/// 續載 UX 下 total 只在第一批需要（畫面上的「結果 N 筆」定住不動），而每批重算一次 COUNT 是白花的掃描。
/// 前端在 Page &gt; 1 時必須忽略此欄、不覆寫已有的值。
/// </remarks>
public sealed record SignupListResponse(
    IReadOnlyList<SignupListItem> Items,
    int? Total,
    int Page = 1,
    int PageSize = SignupQueryNormalizer.DefaultPageSize);

/// <summary>
/// 重複報名警示項：某信眾在同一 (Year, CeremonyCategoryID) 既有的報名摘要（忽略 SignupType）。
/// </summary>
/// <remarks>新版增強，legacy 無此檢查。詳見 docs/blueprints/api-endpoints/get-signup-duplicates.md。</remarks>
public sealed record SignupDuplicateItem(
    Guid SignupId,
    int SignupType,
    string? NumberTitle,
    int? Number,
    string? Name);

public sealed record SignupDuplicateListResponse(IReadOnlyList<SignupDuplicateItem> Items, int Total);

/// <summary>
/// 「移動插入至…」的 request body：把某筆報名移動到同群組內的指定編號，中間區段自動 ±1 讓位。
/// </summary>
/// <remarks>新版增強，legacy 無。詳見 docs/blueprints/api-endpoints/post-signups-move-number.md。</remarks>
public sealed record MoveSignupNumberRequest(int? TargetNumber);
