namespace Ceremony.Application.Prepay;

/// <summary>預繳載入請求 — 對應 <c>LoadPrepayForm</c> 的 5 個 dropdown。</summary>
public sealed record PrepayLoadRequest(
    int SourceYear,
    Guid SourceCeremonyId,
    int TargetYear,
    Guid TargetCeremonyId,
    int BelieverGroup);

/// <summary>載入結果摘要。</summary>
public sealed record PrepayLoadResponse(
    int Loaded,
    int Skipped,
    PrepayLoadDetails Details);

/// <summary>
/// 某信眾「今年(含)以前最新一筆報名」的預繳資訊 — 對應舊 NewSignupForm.BelieverSelected:1102-1115
/// （選信眾時自動帶入預繳年/法會）。全為 null 代表查無報名或最新報名無預繳。
/// </summary>
public sealed record BelieverLatestPrepayResult(
    int? PrepayYear,
    Guid? PrepayCeremonyCategoryId,
    string? PrepayCeremonyCategoryTitle);

public sealed record PrepayLoadDetails(
    int FixedLoaded,
    int NonFixedLoaded,
    int CarriedForwardPrepay,
    IReadOnlyList<int> FilledGaps);

/// <summary>
/// 一筆待載入的候選（已完成欄位映射與 PrepayYear 結轉判斷，但 <b>尚未配 Number</b>）。
/// Number 由 <c>InsertPrepayBatchAsync</c> 在 transaction 內、上鎖讀取 MAX 後才分配，
/// 以杜絕「讀 MAX 與 insert 之間」的並發配號碰撞。
/// </summary>
public sealed record PrepayCandidate(
    Guid BelieverId,
    bool IsFixedNumber,
    int? PreservedNumber,
    bool CarriedForward,
    Signups.SignupWriteModel Signup,
    Signups.SignupLogWriteModel Log);

/// <summary>
/// Repository 內部 — 一筆預繳源資料（已 join Believer + PrepayCeremonyCategory + Zipcodes）。
/// </summary>
/// <remarks>
/// 2026-09-04：載入預繳改為「原封搬那一季報名上的資料」。因此本 row 同時帶三種值：
/// <list type="bullet">
///   <item>per-signup 原始值（<c>Name</c> / <c>Phone</c> / <c>HallName</c> /
///         <c>SignupEmployeeType</c> / <c>SignupIsFixedNumber</c>）——原封寫進新報名，
///         null 代表「那一季本來就沒有自己的值」，新報名同樣留 null 讓 view 回退信眾主檔。</item>
///   <item>信眾主檔值（<c>BelieverName</c> / <c>BelieverPhone</c> / <c>BelieverHallName</c>）——
///         算 SignupLog 快照的有效值時當回退來源。</item>
///   <item>有效值（<c>IsFixedNumber</c> / <c>EmployeeType</c>，SQL 端 COALESCE(s, b)）——
///         分組篩選與配號保號用，等同那一季畫面上看到的值。</item>
/// </list>
/// </remarks>
public sealed record PrepaySourceRow(
    Guid SignupId,
    Guid BelieverId,
    int SignupType,
    string? NumberTitle,
    int? Number,
    int? Fee,
    string? Name,
    string? Phone,
    string? HallName,
    int? SignupEmployeeType,
    bool? SignupIsFixedNumber,
    string?[] LivingNames,
    string?[] DeadNames,
    int? MailZipcodeId,
    string? MailZipcode,
    string? MailCity,
    string? MailZone,
    string? MailAddress,
    int? TextZipcodeId,
    string? TextZipcode,
    string? TextCity,
    string? TextZone,
    string? TextAddress,
    string? Remark,
    int? PrepayYear,
    Guid? PrepayCeremonyCategoryId,
    int? PrepayCeremonySort,
    string? PrepayCeremonyTitle,
    bool IsFixedNumber,
    int? EmployeeType,
    string BelieverName,
    string? BelieverPhone,
    string? BelieverHallName)
{
    /// <summary>那一季畫面上看到的姓名（per-signup 覆寫優先，否則信眾主檔）。</summary>
    public string EffectiveName => Name ?? BelieverName;

    /// <summary>那一季畫面上看到的電話。</summary>
    public string? EffectivePhone => Phone ?? BelieverPhone;

    /// <summary>那一季畫面上看到的堂號（空字串＝該筆明確清空，不回退信眾主檔）。</summary>
    public string? EffectiveHallName => HallName ?? BelieverHallName;
}
