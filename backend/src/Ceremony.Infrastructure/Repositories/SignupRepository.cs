using System.Text;
using Ceremony.Application.Prepay;
using Ceremony.Application.Signups;
using Ceremony.Domain.Exceptions;
using Ceremony.Infrastructure.Persistence;
using Dapper;

namespace Ceremony.Infrastructure.Repositories;

/// <summary>
/// Dapper-based 報名搜尋（讀自既有 <c>dbo.SignupView</c>）。
/// </summary>
/// <remarks>
/// Legacy: SignupForm.cs:807-864 (LoadSearchSignups PredicateBuilder)
/// </remarks>
public sealed class SignupRepository(IDbConnectionFactory factory) : ISignupRepository
{
    /// <summary>
    /// 搜尋用的 SELECT 投影清單（40 欄，對應 <see cref="SignupListItem"/>）。
    /// </summary>
    private const string SelectColumns = """
        SELECT
          SignupID, Year, CeremonyCategoryID, CeremonyTitle, SignupType, NumberTitle, Number, Fee,
          Employee, EmployeeType, BelieverID, Name, HallName, Phone, IsFixedNumber,
          LivingNameOne, LivingNameTwo, LivingNameThree, LivingNameFour, LivingNameFive, LivingNameSix,
          DeadNameOne,   DeadNameTwo,   DeadNameThree,   DeadNameFour,   DeadNameFive,   DeadNameSix,
          MailCity, MailZone, MailZipcode, MailAddress,
          TextCity, TextZone, TextZipcode, TextAddress,
          PrepayYear, PrepayCeremonyCategoryID, PrepayCeremonyTitle,
          Remark, AdminName, Createdate
        FROM dbo.SignupView
        """;

    /// <summary>
    /// 搜尋排序。**`SignupID` 是必要的 tiebreaker**，不是裝飾。
    /// </summary>
    /// <remarks>
    /// 前四欄（Year / CeremonySort / NumberTitle / Number）都可能重複也都可能為 NULL
    /// ⇒ 沒有全序（total order），OFFSET 分頁就會漏列或重複列。<c>SignupID</c> 是 PK ⇒ 唯一 ⇒ 全序成立。
    ///
    /// <c>CeremonySort</c> 來自 view 內 join 的 <c>CeremonyCategorys.Sort</c>，刻意**不** SELECT 出來
    /// （只是排序鍵，加進 DTO 要動四個檔案的位置式建構、換來零使用者價值）。
    /// 日後若改 keyset pagination，那時才需要把它投影出來當游標的一部分。
    /// </remarks>
    private const string OrderByAsc = " ORDER BY Year, CeremonySort, NumberTitle, Number, SignupID";
    private const string OrderByDesc = " ORDER BY Year DESC, CeremonySort DESC, NumberTitle DESC, Number DESC, SignupID DESC";

    /// <summary>
    /// 依查詢條件組出 WHERE 子句與參數。
    /// </summary>
    /// <remarks>
    /// <see cref="SearchAsync"/>（分頁）與 <see cref="SearchAllAsync"/>（匯出/依條件列印，無上限）
    /// **必須共用這一份**，否則「搜尋看到 100 筆、匯出出來 98 筆」這種 bug 會在半年後才被發現。
    /// </remarks>
    private static (string Where, DynamicParameters Parameters) BuildSearchWhere(SignupSearchQuery query)
    {
        var sql = new StringBuilder(" WHERE 1=1");
        var p = new DynamicParameters();

        // AND group — 對齊舊 line 815-820
        if (query.Year is { } y)
        {
            sql.AppendLine(query.IsScope ? " AND Year >= @Year" : " AND Year = @Year");
            p.Add("@Year", y);
        }
        if (query.CeremonyCategoryId is { } cid)
        {
            sql.AppendLine(" AND CeremonyCategoryID = @CeremonyCategoryId");
            p.Add("@CeremonyCategoryId", cid);
        }
        // 對齊舊 SignupForm.cs:828：SignupType == -1 視為「全部」不過濾
        if (query.SignupType is { } st && st != -1)
        {
            sql.AppendLine(" AND SignupType = @SignupType");
            p.Add("@SignupType", st);
        }
        // 編號區間（2026-07-31）：兩端皆空＝不過濾（對齊舊 SignupForm.cs:829 的 Number 空白/0 語意）；
        // 只給一端時 SearchSignupsHandler.Normalize 已補成兩端同值，這裡就退化成 `= 該編號`。
        if (query.NumberStart is { } ns && ns != 0)
        {
            sql.AppendLine(" AND Number >= @NumberStart");
            p.Add("@NumberStart", ns);
        }
        if (query.NumberEnd is { } ne && ne != 0)
        {
            sql.AppendLine(" AND Number <= @NumberEnd");
            p.Add("@NumberEnd", ne);
        }

        // OR group — 對齊舊 line 822-830
        var orClauses = new List<string>();
        var key = query.SearchKey;
        if (!string.IsNullOrEmpty(key))
        {
            if (query.ScopeName)
                orClauses.Add("Name LIKE @SearchKey");
            if (query.ScopeLivingName)
                orClauses.Add("(LivingNameOne LIKE @SearchKey OR LivingNameTwo LIKE @SearchKey OR LivingNameThree LIKE @SearchKey OR LivingNameFour LIKE @SearchKey OR LivingNameFive LIKE @SearchKey OR LivingNameSix LIKE @SearchKey)");
            if (query.ScopeDeadName)
                orClauses.Add("(DeadNameOne LIKE @SearchKey OR DeadNameTwo LIKE @SearchKey OR DeadNameThree LIKE @SearchKey OR DeadNameFour LIKE @SearchKey OR DeadNameFive LIKE @SearchKey OR DeadNameSix LIKE @SearchKey)");
            if (query.ScopePhone)
                orClauses.Add("Phone LIKE @SearchKey");
            if (query.ScopeRemark)
                orClauses.Add("Remark LIKE @SearchKey");
            if (orClauses.Count > 0)
                p.Add("@SearchKey", Like(key));
        }
        if (query.IsFixedNumber)
            orClauses.Add("IsFixedNumber = 1");

        if (orClauses.Count > 0)
            sql.AppendLine($" AND ({string.Join(" OR ", orClauses)})");

        return (sql.ToString(), p);
    }

    public async Task<SignupPage> SearchAsync(SignupSearchQuery query, CancellationToken ct = default)
    {
        var (where, p) = BuildSearchWhere(query);
        var withCount = query.Page <= 1;

        p.Add("@Offset", (query.Page - 1) * query.PageSize);
        p.Add("@PageSize", query.PageSize);

        // 對齊舊 line 837 排序，末尾多一個 SignupID tiebreaker（見 OrderByAsc 註解）。
        //
        // total 刻意用「另一個沒有 ORDER BY 的 COUNT(*)」而不是 COUNT(*) OVER()：
        // 後者的視窗分割是整個結果集 ⇒ 執行計畫必須先產出並緩衝全部符合條件的列才算得出計數，
        // 等於把 OFFSET/FETCH 剛買到的 Top-N Sort 又還回去。而 COUNT(*) 不排序、不投影那 40 欄，
        // 是這裡最便宜的一次掃描；且只在第一批跑（續載時 total 已經定住不動）。
        var sql = new StringBuilder();
        if (withCount)
            sql.AppendLine($"SELECT COUNT(*) FROM dbo.SignupView{where};");
        sql.AppendLine(SelectColumns);
        sql.AppendLine(where);
        sql.AppendLine(query.SortDesc ? OrderByDesc : OrderByAsc);
        sql.AppendLine(" OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;");

        await using var conn = await factory.CreateOpenAsync(ct);
        await using var grid = await conn.QueryMultipleAsync(
            new CommandDefinition(sql.ToString(), p, cancellationToken: ct));

        var total = withCount ? await grid.ReadSingleAsync<int>() : (int?)null;
        var rows = await grid.ReadAsync();

        var list = new List<SignupListItem>();
        foreach (var r in rows)
            list.Add(MapRow(r));
        return new SignupPage(list, total);
    }

    public async Task<IReadOnlyList<SignupListItem>> SearchAllAsync(SignupSearchQuery query, CancellationToken ct = default)
    {
        var (where, p) = BuildSearchWhere(query);

        var sql = new StringBuilder(SelectColumns);
        sql.AppendLine(where);
        sql.AppendLine(query.SortDesc ? OrderByDesc : OrderByAsc);

        await using var conn = await factory.CreateOpenAsync(ct);
        var rows = await conn.QueryAsync(new CommandDefinition(sql.ToString(), p, cancellationToken: ct));

        var list = new List<SignupListItem>();
        foreach (var r in rows)
            list.Add(MapRow(r));
        return list;
    }

    private static string Like(string value)
    {
        var escaped = value
            .Replace("[", "[[]")
            .Replace("%", "[%]")
            .Replace("_", "[_]");
        return $"%{escaped}%";
    }

    public async Task<SignupListItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        const string sql = """
            SELECT TOP 1
              SignupID, Year, CeremonyCategoryID, CeremonyTitle, SignupType, NumberTitle, Number, Fee,
              Employee, EmployeeType, BelieverID, Name, HallName, Phone, IsFixedNumber,
              LivingNameOne, LivingNameTwo, LivingNameThree, LivingNameFour, LivingNameFive, LivingNameSix,
              DeadNameOne,   DeadNameTwo,   DeadNameThree,   DeadNameFour,   DeadNameFive,   DeadNameSix,
              MailCity, MailZone, MailZipcode, MailAddress,
              TextCity, TextZone, TextZipcode, TextAddress,
              PrepayYear, PrepayCeremonyCategoryID, PrepayCeremonyTitle,
              Remark, AdminName, Createdate
            FROM dbo.SignupView
            WHERE SignupID = @Id
            """;

        await using var conn = await factory.CreateOpenAsync(ct);
        var row = await conn.QuerySingleOrDefaultAsync(new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
        return row is null ? null : MapRow(row);
    }

    public async Task<bool> NumberExistsAsync(int year, Guid ceremonyCategoryId, int signupType, int number, CancellationToken ct = default)
    {
        const string sql = """
            SELECT COUNT(1) FROM dbo.Signups
            WHERE Year = @Year AND CeremonyCategoryID = @Cat AND SignupType = @Type AND Number = @Number
            """;

        await using var conn = await factory.CreateOpenAsync(ct);
        var n = await conn.ExecuteScalarAsync<int>(
            new CommandDefinition(sql, new { Year = year, Cat = ceremonyCategoryId, Type = signupType, Number = number }, cancellationToken: ct));
        return n > 0;
    }

    public async Task<bool> NumberExistsExcludingAsync(int year, Guid ceremonyCategoryId, int signupType, int number, Guid excludeSignupId, CancellationToken ct = default)
    {
        const string sql = """
            SELECT COUNT(1) FROM dbo.Signups
            WHERE Year = @Year AND CeremonyCategoryID = @Cat AND SignupType = @Type AND Number = @Number
              AND SignupID <> @ExcludeId
            """;
        await using var conn = await factory.CreateOpenAsync(ct);
        var n = await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql,
            new { Year = year, Cat = ceremonyCategoryId, Type = signupType, Number = number, ExcludeId = excludeSignupId },
            cancellationToken: ct));
        return n > 0;
    }

    public async Task<IReadOnlyList<SignupDuplicateItem>> FindDuplicatesByBelieverAsync(
        int year, Guid ceremonyCategoryId, Guid believerId, Guid? excludeSignupId, CancellationToken ct = default)
    {
        const string sql = """
            SELECT SignupID, SignupType, NumberTitle, Number, Name
            FROM dbo.Signups
            WHERE Year = @Year AND CeremonyCategoryID = @Cat AND BelieverID = @Believer
              AND (@Exclude IS NULL OR SignupID <> @Exclude)
            ORDER BY SignupType, Number
            """;

        await using var conn = await factory.CreateOpenAsync(ct);
        var rows = await conn.QueryAsync(new CommandDefinition(sql,
            new { Year = year, Cat = ceremonyCategoryId, Believer = believerId, Exclude = excludeSignupId },
            cancellationToken: ct));

        var list = new List<SignupDuplicateItem>();
        foreach (var r in rows)
        {
            var d = (IDictionary<string, object?>)r;
            list.Add(new SignupDuplicateItem(
                SignupId: (Guid)d["SignupID"]!,
                SignupType: (int)d["SignupType"]!,
                NumberTitle: d["NumberTitle"] as string,
                Number: d["Number"] as int?,
                Name: d["Name"] as string));
        }
        return list;
    }

    public async Task<bool> UpdateWithLogAsync(
        SignupWriteModel s,
        SignupLogWriteModel l,
        int number,
        CancellationToken ct = default)
    {
        await using var conn = await factory.CreateOpenAsync(ct);
        using var tx = await ((Microsoft.Data.SqlClient.SqlConnection)conn).BeginTransactionAsync(ct);
        try
        {
            // 注意：刻意不更新 Believer。堂號/員工類型/固定編號為信眾層級屬性，僅於信眾維護頁修改；
            // 報名編輯回寫 Believer 會連動同信眾全部報名（legacy EditSignupForm 缺陷），此處不重演。
            // 見 docs/blueprints/signup-hallname-isolation.md

            // 1. Update Signup（全欄位覆寫）
            const string updS = """
                UPDATE dbo.Signups SET
                  Year=@Year, CeremonyCategoryID=@CeremonyCategoryId, SignupType=@SignupType, BelieverID=@BelieverId,
                  NumberTitle=@NumberTitle, Number=@Number, Fee=@Fee, Name=@Name, Phone=@Phone,
                  HallName=@HallName, EmployeeType=@EmployeeType, IsFixedNumber=@IsFixedNumber,
                  LivingNameOne=@L1, LivingNameTwo=@L2, LivingNameThree=@L3, LivingNameFour=@L4, LivingNameFive=@L5, LivingNameSix=@L6,
                  DeadNameOne=@D1, DeadNameTwo=@D2, DeadNameThree=@D3, DeadNameFour=@D4, DeadNameFive=@D5, DeadNameSix=@D6,
                  MailZipcodeID=@MailZipcodeId, MailAddress=@MailAddress,
                  TextZipcodeID=@TextZipcodeId, TextAddress=@TextAddress,
                  -- 郵遞區號「文字快照」必須跟著 FK 一起寫（SignupView 曝的 MailZipcode/TextZipcode
                  -- 就是這兩欄，不是 join Zipcodes 來的）。由 FK 現查而非由 client 傳，才不會漂移；
                  -- FK 為 NULL / 查無 → 子查詢回 NULL。見 docs/gotchas.md「Signups 郵遞區號有兩欄」
                  MailZipcode=(SELECT Zipcode FROM dbo.Zipcodes WHERE ZipcodeID=@MailZipcodeId),
                  TextZipcode=(SELECT Zipcode FROM dbo.Zipcodes WHERE ZipcodeID=@TextZipcodeId),
                  Remark=@Remark, PrepayYear=@PrepayYear, PrepayCeremonyCategoryID=@PrepayCeremonyCategoryId,
                  AdminID=@AdminId, Createdate=@CreateDate
                WHERE SignupID = @SignupId
                """;
            var rows = await conn.ExecuteAsync(new CommandDefinition(updS, new
            {
                s.SignupId, s.Year, s.CeremonyCategoryId, s.SignupType, s.BelieverId,
                s.NumberTitle, Number = number, s.Fee, s.Name, s.Phone,
                s.HallName, s.EmployeeType, s.IsFixedNumber,
                L1 = s.LivingNames[0], L2 = s.LivingNames[1], L3 = s.LivingNames[2],
                L4 = s.LivingNames[3], L5 = s.LivingNames[4], L6 = s.LivingNames[5],
                D1 = s.DeadNames[0], D2 = s.DeadNames[1], D3 = s.DeadNames[2],
                D4 = s.DeadNames[3], D5 = s.DeadNames[4], D6 = s.DeadNames[5],
                s.MailZipcodeId, s.MailAddress, s.TextZipcodeId, s.TextAddress,
                s.Remark, s.PrepayYear, s.PrepayCeremonyCategoryId, s.AdminId, s.CreateDate,
            }, transaction: tx, cancellationToken: ct));

            if (rows == 0)
            {
                await tx.RollbackAsync(ct);
                return false;
            }

            // 2. Insert SignupLog（audit 紀錄編輯；HallName 仍記當下快照值）
            const string insLog = """
                INSERT INTO dbo.SignupLogs (
                  SignupLogID, SignupID, Year, CeremonyCategoryTitle, SignupType,
                  HallName, Name, Phone, NumberTitle, Number, Fee,
                  LivingNameOne, LivingNameTwo, LivingNameThree, LivingNameFour, LivingNameFive, LivingNameSix,
                  DeadNameOne, DeadNameTwo, DeadNameThree, DeadNameFour, DeadNameFive, DeadNameSix,
                  MailCity, MailZone, MailAddress, TextCity, TextZone, TextAddress,
                  Remark, PrepayYear, PrepayCeremonyCategoryTitle, Admin, Createdate
                ) VALUES (
                  @SignupLogId, @SignupId, @Year, @CeremonyCategoryTitle, @SignupType,
                  @HallName, @Name, @Phone, @NumberTitle, @Number, @Fee,
                  @L1, @L2, @L3, @L4, @L5, @L6,
                  @D1, @D2, @D3, @D4, @D5, @D6,
                  @MailCity, @MailZone, @MailAddress, @TextCity, @TextZone, @TextAddress,
                  @Remark, @PrepayYear, @PrepayCeremonyCategoryTitle, @Admin, @CreateDate
                )
                """;
            await conn.ExecuteAsync(new CommandDefinition(insLog, new
            {
                l.SignupLogId, l.SignupId, l.Year, l.CeremonyCategoryTitle, l.SignupType,
                l.HallName, l.Name, l.Phone, l.NumberTitle, Number = number, l.Fee,
                L1 = l.LivingNames[0], L2 = l.LivingNames[1], L3 = l.LivingNames[2],
                L4 = l.LivingNames[3], L5 = l.LivingNames[4], L6 = l.LivingNames[5],
                D1 = l.DeadNames[0], D2 = l.DeadNames[1], D3 = l.DeadNames[2],
                D4 = l.DeadNames[3], D5 = l.DeadNames[4], D6 = l.DeadNames[5],
                l.MailCity, l.MailZone, l.MailAddress, l.TextCity, l.TextZone, l.TextAddress,
                l.Remark, l.PrepayYear, l.PrepayCeremonyCategoryTitle, l.Admin, l.CreateDate,
            }, transaction: tx, cancellationToken: ct));

            await tx.CommitAsync(ct);
            return true;
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM dbo.Signups WHERE SignupID = @Id";
        await using var conn = await factory.CreateOpenAsync(ct);
        var rows = await conn.ExecuteAsync(new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
        return rows > 0;
    }

    public async Task<string?> GetCeremonyCategoryTitleAsync(Guid id, CancellationToken ct = default)
    {
        const string sql = "SELECT TOP 1 Title FROM dbo.CeremonyCategorys WHERE CeremonyCategoryID = @Id";
        await using var conn = await factory.CreateOpenAsync(ct);
        return await conn.ExecuteScalarAsync<string?>(new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
    }

    public async Task<BelieverLatestPrepayResult?> GetLatestPrepayByBelieverAsync(Guid believerId, int yearLte, CancellationToken ct = default)
    {
        // 對齊舊 NewSignupForm.BelieverSelected:1102-1108：取該信眾今年(含)以前最新一筆報名。
        // SignupView 已 join CeremonyCategorys → 直接用 CeremonySort（即該報名自身法會的 Sort）。
        const string sql = """
            SELECT TOP 1 PrepayYear, PrepayCeremonyCategoryID, PrepayCeremonyTitle
            FROM dbo.SignupView
            WHERE BelieverID = @BelieverId AND Year <= @Year
            ORDER BY Year DESC, CeremonySort DESC
            """;
        await using var conn = await factory.CreateOpenAsync(ct);
        var row = await conn.QuerySingleOrDefaultAsync(new CommandDefinition(sql, new { BelieverId = believerId, Year = yearLte }, cancellationToken: ct));
        if (row is null) return null;
        var d = (IDictionary<string, object?>)row;
        return new BelieverLatestPrepayResult(
            PrepayYear: d["PrepayYear"] as int?,
            PrepayCeremonyCategoryId: d["PrepayCeremonyCategoryID"] as Guid?,
            PrepayCeremonyCategoryTitle: d["PrepayCeremonyTitle"] as string);
    }

    public async Task InsertWithLogAsync(SignupWriteModel s, SignupLogWriteModel l, int? explicitNumber, CancellationToken ct = default)
    {
        await using var conn = await factory.CreateOpenAsync(ct);
        using var tx = await ((Microsoft.Data.SqlClient.SqlConnection)conn).BeginTransactionAsync(ct);

        try
        {
            int number;
            if (explicitNumber is { } provided)
            {
                number = provided;
            }
            else
            {
                // UPDLOCK + HOLDLOCK 序列化並發 insert，保證下一個編號唯一
                const string nextSql = """
                    SELECT ISNULL(MAX(Number), 0) + 1
                    FROM dbo.Signups WITH (UPDLOCK, HOLDLOCK)
                    WHERE Year = @Year AND CeremonyCategoryID = @Cat AND SignupType = @Type
                    """;
                number = await conn.ExecuteScalarAsync<int>(new CommandDefinition(
                    nextSql,
                    new { Year = s.Year, Cat = s.CeremonyCategoryId, Type = s.SignupType },
                    transaction: tx,
                    cancellationToken: ct));
            }

            await InsertSignupWithLogRowsAsync(conn, tx, s, l, number, ct);

            await tx.CommitAsync(ct);
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }

    public async Task InsertWithShiftAsync(SignupWriteModel s, SignupLogWriteModel l, int number, CancellationToken ct = default)
    {
        await using var conn = await factory.CreateOpenAsync(ct);
        using var tx = await ((Microsoft.Data.SqlClient.SqlConnection)conn).BeginTransactionAsync(ct);

        try
        {
            // 群組互斥鎖：序列化同 (Year, Ceremony, SignupType) 的配號/順移/預繳載入，避免並發互踩。
            // 與 PrepayRepository 共用 "signup-number:" 命名空間。逾時 30s → -1 → SIGNUP_BUSY。
            var lockRc = await conn.ExecuteScalarAsync<int>(new CommandDefinition("""
                DECLARE @rc int;
                EXEC @rc = sp_getapplock @Resource = @Resource, @LockMode = 'Exclusive',
                     @LockOwner = 'Transaction', @LockTimeout = 30000;
                SELECT @rc;
                """,
                new { Resource = $"signup-number:{s.Year}:{s.CeremonyCategoryId}:{s.SignupType}" },
                transaction: tx, cancellationToken: ct));
            if (lockRc < 0)
                throw new DomainException("SIGNUP_BUSY", "另一筆報名編號作業進行中，請稍後再試");

            // 插入點其後（含）的既有編號整批 +1 順移。(Year,Cat,Type,Number) 無 unique index → 一句 set-based UPDATE 即可，無中間衝突。
            const string shiftSql = """
                UPDATE dbo.Signups WITH (UPDLOCK, HOLDLOCK)
                SET Number = Number + 1
                WHERE Year = @Year AND CeremonyCategoryID = @Cat AND SignupType = @Type AND Number >= @Number
                """;
            await conn.ExecuteAsync(new CommandDefinition(
                shiftSql,
                new { Year = s.Year, Cat = s.CeremonyCategoryId, Type = s.SignupType, Number = number },
                transaction: tx, cancellationToken: ct));

            // 插入新報名於指定編號（順移列不另 append SignupLog：Number 為歷史快照、避免大群組 log 爆量）。
            await InsertSignupWithLogRowsAsync(conn, tx, s, l, number, ct);

            await tx.CommitAsync(ct);
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }

    /// <summary>
    /// 移動編號並讓中間區段自動遞補（右鍵「移動插入至…」）。骨架與 <see cref="InsertWithShiftAsync"/> 相同，
    /// 差別：不新增資料列、不寫 SignupLog，且移動前先在鎖內驗證目標編號落在該群組現有範圍內。
    /// </summary>
    public async Task MoveNumberAsync(Guid signupId, int targetNumber, CancellationToken ct = default)
    {
        await using var conn = await factory.CreateOpenAsync(ct);
        using var tx = await ((Microsoft.Data.SqlClient.SqlConnection)conn).BeginTransactionAsync(ct);

        try
        {
            // 1. 先取該筆的群組 —— applock 的 resource 名要用到 year/cat/type，故必須先讀。
            //    ⚠️ 這一句**刻意不加 UPDLOCK/HOLDLOCK**：本表在 (Year,Cat,Type) 上沒有索引，
            //    所有配號路徑（InsertWithLogAsync / InsertWithShiftAsync / 預繳）都是「先掃群組、再動自己的列」
            //    這個順序取鎖。先鎖住單列再去掃描等於反序，與並行的配號交易互等 → 死結
            //    （實測：整套測試併行跑時，預繳載入會偶發 500）。現號改在下面同一次群組掃描裡拿。
            var row = await conn.QuerySingleOrDefaultAsync<MoveNumberRow>(new CommandDefinition("""
                SELECT Year, CeremonyCategoryID AS CeremonyCategoryId, SignupType, Number
                FROM dbo.Signups
                WHERE SignupID = @SignupId
                """,
                new { SignupId = signupId },
                transaction: tx, cancellationToken: ct));

            if (row is null)
                throw new DomainException("SIGNUP_NOT_FOUND", "找不到報名資料");
            if (row.Number is null)
                throw new DomainException("VALIDATION_INVALID", "此筆報名沒有編號，無法移動");

            // 2. 群組互斥鎖：與 InsertWithShiftAsync / 預繳載入共用 "signup-number:" 命名空間。
            var lockRc = await conn.ExecuteScalarAsync<int>(new CommandDefinition("""
                DECLARE @rc int;
                EXEC @rc = sp_getapplock @Resource = @Resource, @LockMode = 'Exclusive',
                     @LockOwner = 'Transaction', @LockTimeout = 30000;
                SELECT @rc;
                """,
                new { Resource = $"signup-number:{row.Year}:{row.CeremonyCategoryId}:{row.SignupType}" },
                transaction: tx, cancellationToken: ct));
            if (lockRc < 0)
                throw new DomainException("SIGNUP_BUSY", "另一筆報名編號作業進行中，請稍後再試");

            // 3. 一次掃描同時拿到「群組現有 MIN..MAX」與「該筆在鎖內的現號」——與其他配號路徑一樣
            //    以群組掃描作為第一個取鎖對象（見上）。目標編號必須落在 MIN..MAX 內
            //    （2026-08-21 使用者定案：超出就擋下、不 clamp——照字面搬會留下一段空號，與需求相反）。
            var range = await conn.QuerySingleAsync<NumberRangeRow>(new CommandDefinition("""
                SELECT
                  MIN(Number) AS MinNumber,
                  MAX(Number) AS MaxNumber,
                  MAX(CASE WHEN SignupID = @SignupId THEN Number END) AS CurrentNumber
                FROM dbo.Signups WITH (UPDLOCK, HOLDLOCK)
                WHERE Year = @Year AND CeremonyCategoryID = @Cat AND SignupType = @Type AND Number IS NOT NULL
                """,
                new { row.Year, Cat = row.CeremonyCategoryId, Type = row.SignupType, SignupId = signupId },
                transaction: tx, cancellationToken: ct));

            if (range.CurrentNumber is not { } currentNumber)
                throw new DomainException("SIGNUP_NOT_FOUND", "找不到報名資料");
            if (range.MinNumber is not { } min || range.MaxNumber is not { } max)
                throw new DomainException("VALIDATION_NUMBER_RANGE", "此群組沒有可移動的編號");
            if (targetNumber < min || targetNumber > max)
                throw new DomainException("VALIDATION_NUMBER_RANGE", $"目標編號超出範圍（目前 {min}–{max}）");

            if (targetNumber != currentNumber)
            {
                // 4. 中間區段讓位（set-based 一句；(Year,Cat,Type,Number) 無 unique index 故無中間衝突）。
                //    上移 [target, from-1] +1、下移 (from, target] -1。DB 允許重號，故明確排除自己。
                var shiftSql = targetNumber < currentNumber
                    ? """
                      UPDATE dbo.Signups WITH (UPDLOCK, HOLDLOCK)
                      SET Number = Number + 1
                      WHERE Year = @Year AND CeremonyCategoryID = @Cat AND SignupType = @Type
                        AND Number >= @Target AND Number < @Current AND SignupID <> @SignupId
                      """
                    : """
                      UPDATE dbo.Signups WITH (UPDLOCK, HOLDLOCK)
                      SET Number = Number - 1
                      WHERE Year = @Year AND CeremonyCategoryID = @Cat AND SignupType = @Type
                        AND Number > @Current AND Number <= @Target AND SignupID <> @SignupId
                      """;
                await conn.ExecuteAsync(new CommandDefinition(
                    shiftSql,
                    new
                    {
                        row.Year,
                        Cat = row.CeremonyCategoryId,
                        Type = row.SignupType,
                        Target = targetNumber,
                        Current = currentNumber,
                        SignupId = signupId,
                    },
                    transaction: tx, cancellationToken: ct));

                // 5. 該筆佔據目標編號。刻意不 append SignupLog（同順移列的取捨）。
                await conn.ExecuteAsync(new CommandDefinition("""
                    UPDATE dbo.Signups SET Number = @Target WHERE SignupID = @SignupId
                    """,
                    new { Target = targetNumber, SignupId = signupId },
                    transaction: tx, cancellationToken: ct));
            }

            await tx.CommitAsync(ct);
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }

    private sealed record MoveNumberRow(int Year, Guid CeremonyCategoryId, int SignupType, int? Number);

    private sealed record NumberRangeRow(int? MinNumber, int? MaxNumber, int? CurrentNumber);

    /// <summary>在既有交易內插入 Signup + 對應 SignupLog（共用於 InsertWithLogAsync / InsertWithShiftAsync）。</summary>
    private static async Task InsertSignupWithLogRowsAsync(
        System.Data.Common.DbConnection conn,
        System.Data.Common.DbTransaction tx,
        SignupWriteModel s,
        SignupLogWriteModel l,
        int number,
        CancellationToken ct)
    {
        const string insertSignup = """
            INSERT INTO dbo.Signups (
              SignupID, Year, CeremonyCategoryID, SignupType, BelieverID,
              NumberTitle, Number, Fee, Name, Phone,
              HallName, EmployeeType, IsFixedNumber,
              LivingNameOne, LivingNameTwo, LivingNameThree, LivingNameFour, LivingNameFive, LivingNameSix,
              DeadNameOne, DeadNameTwo, DeadNameThree, DeadNameFour, DeadNameFive, DeadNameSix,
              MailZipcodeID, MailAddress, TextZipcodeID, TextAddress,
              -- 郵遞區號文字快照，與 FK 一起寫（SignupView 的 MailZipcode/TextZipcode 讀的是這兩欄）
              MailZipcode, TextZipcode,
              Remark, PrepayYear, PrepayCeremonyCategoryID, AdminID, Createdate
            ) VALUES (
              @SignupId, @Year, @CeremonyCategoryId, @SignupType, @BelieverId,
              @NumberTitle, @Number, @Fee, @Name, @Phone,
              @HallName, @EmployeeType, @IsFixedNumber,
              @L1, @L2, @L3, @L4, @L5, @L6,
              @D1, @D2, @D3, @D4, @D5, @D6,
              @MailZipcodeId, @MailAddress, @TextZipcodeId, @TextAddress,
              (SELECT Zipcode FROM dbo.Zipcodes WHERE ZipcodeID=@MailZipcodeId),
              (SELECT Zipcode FROM dbo.Zipcodes WHERE ZipcodeID=@TextZipcodeId),
              @Remark, @PrepayYear, @PrepayCeremonyCategoryId, @AdminId, @CreateDate
            )
            """;
        await conn.ExecuteAsync(new CommandDefinition(insertSignup, new
        {
            s.SignupId, s.Year, s.CeremonyCategoryId, s.SignupType, s.BelieverId,
            s.NumberTitle, Number = number, s.Fee, s.Name, s.Phone,
            s.HallName, s.EmployeeType, s.IsFixedNumber,
            L1 = s.LivingNames[0], L2 = s.LivingNames[1], L3 = s.LivingNames[2],
            L4 = s.LivingNames[3], L5 = s.LivingNames[4], L6 = s.LivingNames[5],
            D1 = s.DeadNames[0], D2 = s.DeadNames[1], D3 = s.DeadNames[2],
            D4 = s.DeadNames[3], D5 = s.DeadNames[4], D6 = s.DeadNames[5],
            s.MailZipcodeId, s.MailAddress, s.TextZipcodeId, s.TextAddress,
            s.Remark, s.PrepayYear, s.PrepayCeremonyCategoryId, s.AdminId, s.CreateDate,
        }, transaction: tx, cancellationToken: ct));

        const string insertLog = """
            INSERT INTO dbo.SignupLogs (
              SignupLogID, SignupID, Year, CeremonyCategoryTitle, SignupType,
              HallName, Name, Phone, NumberTitle, Number, Fee,
              LivingNameOne, LivingNameTwo, LivingNameThree, LivingNameFour, LivingNameFive, LivingNameSix,
              DeadNameOne, DeadNameTwo, DeadNameThree, DeadNameFour, DeadNameFive, DeadNameSix,
              MailCity, MailZone, MailAddress, TextCity, TextZone, TextAddress,
              Remark, PrepayYear, PrepayCeremonyCategoryTitle, Admin, Createdate
            ) VALUES (
              @SignupLogId, @SignupId, @Year, @CeremonyCategoryTitle, @SignupType,
              @HallName, @Name, @Phone, @NumberTitle, @Number, @Fee,
              @L1, @L2, @L3, @L4, @L5, @L6,
              @D1, @D2, @D3, @D4, @D5, @D6,
              @MailCity, @MailZone, @MailAddress, @TextCity, @TextZone, @TextAddress,
              @Remark, @PrepayYear, @PrepayCeremonyCategoryTitle, @Admin, @CreateDate
            )
            """;
        await conn.ExecuteAsync(new CommandDefinition(insertLog, new
        {
            l.SignupLogId, l.SignupId, l.Year, l.CeremonyCategoryTitle, l.SignupType,
            l.HallName, l.Name, l.Phone, l.NumberTitle, Number = number, l.Fee,
            L1 = l.LivingNames[0], L2 = l.LivingNames[1], L3 = l.LivingNames[2],
            L4 = l.LivingNames[3], L5 = l.LivingNames[4], L6 = l.LivingNames[5],
            D1 = l.DeadNames[0], D2 = l.DeadNames[1], D3 = l.DeadNames[2],
            D4 = l.DeadNames[3], D5 = l.DeadNames[4], D6 = l.DeadNames[5],
            l.MailCity, l.MailZone, l.MailAddress, l.TextCity, l.TextZone, l.TextAddress,
            l.Remark, l.PrepayYear, l.PrepayCeremonyCategoryTitle, l.Admin, l.CreateDate,
        }, transaction: tx, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<SignupListItem>> SearchByNumberRangeAsync(SignupRangeQuery query, CancellationToken ct = default)
    {
        var sql = new StringBuilder("""
            SELECT
              SignupID, Year, CeremonyCategoryID, CeremonyTitle, SignupType, NumberTitle, Number, Fee,
              Employee, EmployeeType, BelieverID, Name, HallName, Phone, IsFixedNumber,
              LivingNameOne, LivingNameTwo, LivingNameThree, LivingNameFour, LivingNameFive, LivingNameSix,
              DeadNameOne,   DeadNameTwo,   DeadNameThree,   DeadNameFour,   DeadNameFive,   DeadNameSix,
              MailCity, MailZone, MailZipcode, MailAddress,
              TextCity, TextZone, TextZipcode, TextAddress,
              PrepayYear, PrepayCeremonyCategoryID, PrepayCeremonyTitle,
              Remark, AdminName, Createdate
            FROM dbo.SignupView
            WHERE Number >= @Start AND Number <= @End
            """);

        var p = new DynamicParameters();
        p.Add("@Start", query.NumberStart);
        p.Add("@End", query.NumberEnd);

        if (query.Year is { } y)
        {
            sql.AppendLine(query.YearGte ? " AND Year >= @Year" : " AND Year = @Year");
            p.Add("@Year", y);
        }
        if (query.CeremonyCategoryId is { } cid)
        {
            sql.AppendLine(" AND CeremonyCategoryID = @CeremonyCategoryId");
            p.Add("@CeremonyCategoryId", cid);
        }
        if (query.SignupType is { } st && st != -1)
        {
            sql.AppendLine(" AND SignupType = @SignupType");
            p.Add("@SignupType", st);
        }

        sql.AppendLine(" ORDER BY Number");

        await using var conn = await factory.CreateOpenAsync(ct);
        var rows = await conn.QueryAsync(new CommandDefinition(sql.ToString(), p, cancellationToken: ct));
        var list = new List<SignupListItem>();
        foreach (var r in rows)
            list.Add(MapRow(r));
        return list;
    }

    /// <summary>
    /// <c>WHERE SignupID IN @Ids</c> 的單批 id 數上限。
    /// </summary>
    /// <remarks>
    /// Dapper 把 <c>IN @Ids</c> 展開成一個 id 一個參數，而 SQL Server 單一敘述的參數硬上限是 2100
    /// ⇒ 勾選超過 2100 筆列印會直接炸（2026-08-31 前的既有 bug，非分頁帶來的）。分批查再合併。
    /// 刻意不用 TVP：那需要 <c>CREATE TYPE</c> migration，而本專案對 DB 變更保守（見 migration 0005
    /// 的「升版要排非法會時段」）；chunk 完全不動 schema。
    /// </remarks>
    private const int IdChunkSize = 1000;

    public async Task<IReadOnlyList<SignupListItem>> SearchByIdsAsync(IReadOnlyList<Guid> ids, CancellationToken ct = default)
    {
        if (ids.Count == 0) return Array.Empty<SignupListItem>();

        const string sql = """
            SELECT
              SignupID, Year, CeremonyCategoryID, CeremonyTitle, SignupType, NumberTitle, Number, Fee,
              Employee, EmployeeType, BelieverID, Name, HallName, Phone, IsFixedNumber,
              LivingNameOne, LivingNameTwo, LivingNameThree, LivingNameFour, LivingNameFive, LivingNameSix,
              DeadNameOne,   DeadNameTwo,   DeadNameThree,   DeadNameFour,   DeadNameFive,   DeadNameSix,
              MailCity, MailZone, MailZipcode, MailAddress,
              TextCity, TextZone, TextZipcode, TextAddress,
              PrepayYear, PrepayCeremonyCategoryID, PrepayCeremonyTitle,
              Remark, AdminName, Createdate
            FROM dbo.SignupView
            WHERE SignupID IN @Ids
            """;

        await using var conn = await factory.CreateOpenAsync(ct);

        var list = new List<SignupListItem>();
        foreach (var chunk in ids.Chunk(IdChunkSize))
        {
            var rows = await conn.QueryAsync(new CommandDefinition(sql, new { Ids = chunk }, cancellationToken: ct));
            foreach (var r in rows)
                list.Add(MapRow(r));
        }

        // 排序移到記憶體：分批查之後 SQL 端的 ORDER BY 只在各批內成立。
        // 維持既有的 ORDER BY Number 語意（與範圍列印的輸出順序一致），null 編號排最前對齊 SQL Server ASC。
        // Id tiebreaker 讓同編號（跨法會勾選時會發生）的順序在多次列印之間固定，List.Sort 本身不穩定。
        list.Sort((a, b) =>
        {
            var c = Nullable.Compare(a.Number, b.Number);
            return c != 0 ? c : a.Id.CompareTo(b.Id);
        });
        return list;
    }

    private static SignupListItem MapRow(dynamic r)
    {
        var d = (IDictionary<string, object?>)r;
        return new SignupListItem(
            Id: (Guid)d["SignupID"]!,
            Year: (int)d["Year"]!,
            CeremonyCategoryId: (Guid)d["CeremonyCategoryID"]!,
            CeremonyTitle: d["CeremonyTitle"] as string,
            SignupType: (int)d["SignupType"]!,
            NumberTitle: d["NumberTitle"] as string,
            Number: d["Number"] as int?,
            Fee: d["Fee"] as int?,
            Employee: d["Employee"] as string,
            EmployeeType: d["EmployeeType"] as int?,
            BelieverId: d["BelieverID"] as Guid?,
            Name: d["Name"] as string,
            HallName: d["HallName"] as string,
            Phone: d["Phone"] as string,
            IsFixedNumber: d["IsFixedNumber"] is bool b && b,
            LivingNames:
            [
                d["LivingNameOne"] as string, d["LivingNameTwo"] as string, d["LivingNameThree"] as string,
                d["LivingNameFour"] as string, d["LivingNameFive"] as string, d["LivingNameSix"] as string,
            ],
            DeadNames:
            [
                d["DeadNameOne"] as string, d["DeadNameTwo"] as string, d["DeadNameThree"] as string,
                d["DeadNameFour"] as string, d["DeadNameFive"] as string, d["DeadNameSix"] as string,
            ],
            MailCity: d["MailCity"] as string,
            MailZone: d["MailZone"] as string,
            MailZipcode: d["MailZipcode"] as string,
            MailAddress: d["MailAddress"] as string,
            TextCity: d["TextCity"] as string,
            TextZone: d["TextZone"] as string,
            TextZipcode: d["TextZipcode"] as string,
            TextAddress: d["TextAddress"] as string,
            PrepayYear: d["PrepayYear"] as int?,
            PrepayCeremonyCategoryId: d["PrepayCeremonyCategoryID"] as Guid?,
            PrepayCeremonyTitle: d["PrepayCeremonyTitle"] as string,
            Remark: d["Remark"] as string,
            AdminName: d["AdminName"] as string,
            CreateDate: d["Createdate"] as DateTime?);
    }
}
