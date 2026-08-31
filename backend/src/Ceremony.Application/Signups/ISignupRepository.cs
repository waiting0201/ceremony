using Ceremony.Application.Prepay;

namespace Ceremony.Application.Signups;

public interface ISignupRepository
{
    /// <summary>
    /// 報名搜尋，**一律分頁**（page/pageSize 取自 <paramref name="query"/>，呼叫前須先過
    /// <see cref="SignupQueryNormalizer.Normalize"/> clamp）。
    /// </summary>
    /// <remarks>
    /// 分頁參數刻意非可空：API 表面就無法表達「無上限」。要拿全部結果請用
    /// <see cref="SearchAllAsync"/>——兩支分開命名，才不會有人把 controller 的 <c>?pageSize=</c>
    /// 一路傳下去、在缺參數時無警訊地退化成「回全部」。
    /// </remarks>
    Task<SignupPage> SearchAsync(SignupSearchQuery query, CancellationToken ct = default);

    /// <summary>
    /// 報名搜尋，**刻意無上限**：回傳所有符合條件的列。
    /// </summary>
    /// <remarks>
    /// ⚠️ 只有兩個合法呼叫點：匯出 Excel（<see cref="ExportSignupsHandler"/>）與
    /// 「依搜尋條件批次列印」（<c>BatchReportHandler</c>）。這兩條路徑**截斷就是資料錯誤**
    /// ——使用者按下匯出/列印時，看不見的那幾筆不會有任何提示。
    ///
    /// 新增呼叫點前先問：這條路徑少給幾筆，使用者看得出來嗎？看不出來就不該用這支。
    /// 排序與 <see cref="SearchAsync"/> 完全一致（含 SignupID tiebreaker），兩者共用同一組 WHERE builder。
    /// </remarks>
    Task<IReadOnlyList<SignupListItem>> SearchAllAsync(SignupSearchQuery query, CancellationToken ct = default);

    Task<SignupListItem?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>確認 keepNumber 路徑下，customNumber 沒被佔用。</summary>
    Task<bool> NumberExistsAsync(int year, Guid ceremonyCategoryId, int signupType, int number, CancellationToken ct = default);

    /// <summary>編輯時的 number 重複檢查（排除自己的 SignupID）。</summary>
    Task<bool> NumberExistsExcludingAsync(int year, Guid ceremonyCategoryId, int signupType, int number, Guid excludeSignupId, CancellationToken ct = default);

    /// <summary>
    /// 查某信眾在同一 (Year, CeremonyCategoryID) 既有的報名（忽略 SignupType，用於重複報名警示）。
    /// 編輯模式以 excludeSignupId 排除自己。查無回空清單。
    /// </summary>
    Task<IReadOnlyList<SignupDuplicateItem>> FindDuplicatesByBelieverAsync(
        int year, Guid ceremonyCategoryId, Guid believerId, Guid? excludeSignupId, CancellationToken ct = default);

    /// <summary>
    /// 在交易內 lock 編號 + 插入 Signup + 插入 SignupLog。
    /// 若 nextNumber 為 null 則由 repository 內部用 UPDLOCK + MAX+1 算；否則用呼叫端提供值（keepNumber 路徑）。
    /// </summary>
    Task InsertWithLogAsync(SignupWriteModel signup, SignupLogWriteModel log, int? explicitNumber, CancellationToken ct = default);

    /// <summary>
    /// 插入報名於指定編號 <paramref name="number"/>，並把同 (Year, CeremonyCategoryID, SignupType) 內
    /// 原本 <c>Number &gt;= number</c> 的既有報名整批 +1 順移。全程單一交易。
    /// </summary>
    /// <remarks>
    /// 用 <c>sp_getapplock</c>（resource <c>signup-number:{year}:{cat}:{type}</c>，與預繳載入共用）序列化同群組作業，
    /// UPDATE 加 UPDLOCK/HOLDLOCK 範圍鎖。順移的既有列只 UPDATE Number、不另 append SignupLog。
    /// applock 逾時（30s）丟 <c>DomainException("SIGNUP_BUSY")</c>。
    /// </remarks>
    Task InsertWithShiftAsync(SignupWriteModel signup, SignupLogWriteModel log, int number, CancellationToken ct = default);

    /// <summary>
    /// 把 <paramref name="signupId"/> 這筆移動到同群組 (Year, CeremonyCategoryID, SignupType) 內的
    /// <paramref name="targetNumber"/>，中間區段自動讓位：上移時 <c>[target, from-1]</c> 全部 +1、
    /// 下移時 <c>(from, target]</c> 全部 -1。總筆數不變、不留空號。全程單一交易。
    /// </summary>
    /// <remarks>
    /// 與 <see cref="InsertWithShiftAsync"/> 共用 <c>sp_getapplock</c> resource
    /// <c>signup-number:{year}:{cat}:{type}</c>（亦與預繳載入共用），UPDATE 加 UPDLOCK/HOLDLOCK 範圍鎖。
    /// **不寫任何 SignupLog**（移動那筆與被讓位的列都不寫，2026-08-21 使用者定案）：
    /// SignupLogs.Number 是歷史快照，且避免一次移動在大群組灌進上百筆 log。
    /// 目標編號超出該群組現有 MIN..MAX → <c>DomainException("VALIDATION_NUMBER_RANGE")</c>（不 clamp）。
    /// 找不到該筆 → <c>SIGNUP_NOT_FOUND</c>；該筆無編號 → <c>VALIDATION_INVALID</c>；
    /// applock 逾時（30s）→ <c>SIGNUP_BUSY</c>。target == 現號為 no-op（不報錯）。
    /// </remarks>
    Task MoveNumberAsync(Guid signupId, int targetNumber, CancellationToken ct = default);

    /// <summary>
    /// 編輯 Signup（全欄位覆寫，使用 signup.SignupId 為主鍵）+ 同交易插入 SignupLog。
    /// </summary>
    /// <remarks>
    /// 刻意不回寫 Believer 任何欄位：堂號/員工類型/固定編號皆為「信眾層級」屬性，只在信眾維護頁修改。
    /// （故意偏離 legacy EditSignupForm 的 believer 回寫，修正「改一筆報名堂號連動同信眾全部報名」缺陷；
    ///  見 docs/blueprints/signup-hallname-isolation.md）
    /// </remarks>
    /// <returns>true if updated; false if signupId not found.</returns>
    Task<bool> UpdateWithLogAsync(
        SignupWriteModel signup,
        SignupLogWriteModel log,
        int number,
        CancellationToken ct = default);

    /// <summary>硬刪除（無 IsEnabled）。</summary>
    /// <returns>true if deleted; false if not found.</returns>
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);

    Task<string?> GetCeremonyCategoryTitleAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// 批次列印用：按編號範圍 + 選填條件查 signups，ORDER BY Number。
    /// 對齊 <c>SignupForm.cs:462-475</c> btnPrint_Click 的 LINQ 串接。
    /// </summary>
    Task<IReadOnlyList<SignupListItem>> SearchByNumberRangeAsync(SignupRangeQuery query, CancellationToken ct = default);

    /// <summary>
    /// 批次列印用：依明確選取的 SignupId 清單查 signups（不論編號是否連續），
    /// 供「勾選任意幾筆只印這幾筆」使用。ORDER BY Number 與範圍列印輸出順序一致。
    /// </summary>
    Task<IReadOnlyList<SignupListItem>> SearchByIdsAsync(IReadOnlyList<Guid> ids, CancellationToken ct = default);

    /// <summary>
    /// 取某信眾「Year ≤ yearLte 的最新一筆報名」的預繳資訊（ORDER BY Year DESC, CeremonySort DESC）。
    /// 對應舊 NewSignupForm.BelieverSelected:1102-1115。查無報名回 null。
    /// </summary>
    Task<BelieverLatestPrepayResult?> GetLatestPrepayByBelieverAsync(Guid believerId, int yearLte, CancellationToken ct = default);
}

/// <summary>報名搜尋的一批結果（repository 層）。</summary>
/// <param name="Total">
/// 符合條件的真總數，**僅在 query.Page == 1 計算**；Page &gt; 1 為 null。
/// 刻意不用 <c>COUNT(*) OVER()</c>：那個視窗分割是整個結果集，執行計畫必須先產出並緩衝所有列
/// 才算得出計數，會直接抵銷掉 OFFSET/FETCH 買到的 Top-N Sort（見 docs/gotchas.md）。
/// </param>
public sealed record SignupPage(IReadOnlyList<SignupListItem> Items, int? Total);

/// <summary>批次列印查詢條件。對齊舊 nudStart / nudEnd / txtSearchYear / cbIsScope / dlSearchCeremony / dlSearchSignupType。</summary>
public sealed record SignupRangeQuery(
    int NumberStart,
    int NumberEnd,
    int? Year,
    bool YearGte,
    Guid? CeremonyCategoryId,
    int? SignupType);

/// <summary>Repository 內部 Signup 寫入 model。Number 在 InsertWithLogAsync 內賦值。</summary>
public sealed record SignupWriteModel(
    Guid SignupId,
    int Year,
    Guid CeremonyCategoryId,
    int SignupType,
    Guid? BelieverId,
    string NumberTitle,
    int? Fee,
    string Name,
    string? Phone,
    // per-signup 覆寫欄（2026-07-21）：寫入 dbo.Signups 自有欄；null → view COALESCE 回退信眾值
    string? HallName,
    int? EmployeeType,
    bool? IsFixedNumber,
    string?[] LivingNames,
    string?[] DeadNames,
    int? MailZipcodeId,
    string? MailAddress,
    int? TextZipcodeId,
    string? TextAddress,
    string? Remark,
    int? PrepayYear,
    Guid? PrepayCeremonyCategoryId,
    int AdminId,
    DateTime CreateDate);

/// <summary>Repository 內部 SignupLog 寫入 model（含已 join 的 title 快照）。Number 在 InsertWithLogAsync 內賦值。</summary>
public sealed record SignupLogWriteModel(
    Guid SignupLogId,
    Guid SignupId,
    int Year,
    string? CeremonyCategoryTitle,
    int SignupType,
    string? HallName,
    string Name,
    string? Phone,
    string NumberTitle,
    int? Fee,
    string?[] LivingNames,
    string?[] DeadNames,
    string? MailCity,
    string? MailZone,
    string? MailAddress,
    string? TextCity,
    string? TextZone,
    string? TextAddress,
    string? Remark,
    int? PrepayYear,
    string? PrepayCeremonyCategoryTitle,
    string Admin,
    DateTime CreateDate);
