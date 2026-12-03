using Ceremony.Application.Signups;
using Ceremony.Domain.Exceptions;

namespace Ceremony.Application.Reports;

/// <summary>
/// 批次列印的「選取」：按編號範圍、勾選的 id、或搜尋條件查出要印哪些報名。
/// </summary>
/// <remarks>
/// Legacy: SignupForm.cs:447-653 (btnPrint_Click)
/// Blueprint: docs/blueprints/api-endpoints/post-reports-batch-jobs.md
/// Coverage:  docs/blueprints/legacy-coverage/signup-form.md rows 16, 33
///
/// 只做驗證＋查詢（同步、錯誤碼明確），渲染＋合併由 <see cref="BatchReportComposer.Render"/>
/// 在背景 job 裡做（可回報進度／可取消）。
/// 2026-08-02 移除同步版 <c>HandleAsync</c>：<c>POST /reports/batch</c> 端點連同它一起刪除，
/// 前端早已只走 job 版，留著等於維護第二條渲染路徑。
/// </remarks>
public sealed class BatchReportHandler(ISignupRepository repo)
{
    /// <summary>
    /// 驗證請求、查出要印的 signups、決定檔名。不做任何渲染。
    /// </summary>
    /// <exception cref="DomainException">
    /// VALIDATION_INVALID（編號錯誤／報表類型錯誤）、BATCH_NO_SIGNUPS（查無符合條件的報名資料）
    /// </exception>
    public async Task<BatchReportPlan> ResolveAsync(BatchReportRequest req, CancellationToken ct = default)
    {
        // 三種選取模式，優先序 SignupIds > SearchQuery > 編號區間。
        // SignupIds 維持最高優先序＝既有兩種模式的行為逐字不變（向後相容）。
        var useIds = req.SignupIds is { Count: > 0 };
        var useSearch = !useIds && req.SearchQuery is not null;

        // 編號區間（2026-07-31）：只填一端＝該端當起也當迄，只印那一筆編號；兩端皆空才算「編號錯誤」。
        var numberStart = req.NumberStart ?? req.NumberEnd;
        var numberEnd = req.NumberEnd ?? req.NumberStart;

        if (!useIds && !useSearch && (numberStart is null || numberEnd is null || numberEnd < numberStart))
            throw new DomainException("VALIDATION_INVALID", "編號錯誤");

        var reportType = (req.ReportType ?? string.Empty).Trim().ToLowerInvariant();
        if (reportType is not ("datacard" or "receipt" or "tablet" or "text" or "worship" or "worshipa4" or "worshipcard"))
            throw new DomainException("VALIDATION_INVALID", "報表類型錯誤");

        IReadOnlyList<SignupListItem> signups;
        string fileName;

        if (useIds)
        {
            signups = await repo.SearchByIdsAsync(req.SignupIds!, ct);
            fileName = $"batch-{reportType}-selected-{signups.Count}.pdf";
        }
        else if (useSearch)
        {
            // 「選取符合條件的全部 N 筆」→ 前端不送 id 陣列（可能上萬筆），改送搜尋條件由後端重查。
            // 必須走 SearchAllAsync（無上限）：這條路徑被分頁截斷就是少印，而使用者看不出來。
            // ⚠️ 輸出順序刻意是**列表順序**（Year, CeremonySort, NumberTitle, Number, SignupID），
            // 不是另外兩種模式的 ORDER BY Number：全選可跨年份/跨法會，單純依 Number 會把不同法會的
            // 編號序列交錯成無意義的疊法；使用者的心智模型是「印我看到的那些、照我看到的順序」。
            signups = await repo.SearchAllAsync(SignupQueryNormalizer.Normalize(req.SearchQuery!), ct);
            fileName = $"batch-{reportType}-search-{signups.Count}.pdf";
        }
        else
        {
            // 普桌不另限 SignupType — 對齊舊系統批次 case 5：只跟隨呼叫端的搜尋篩選
            var query = new SignupRangeQuery(
                NumberStart: numberStart!.Value,
                NumberEnd: numberEnd!.Value,
                Year: req.Year,
                YearGte: req.YearGte,
                CeremonyCategoryId: req.CeremonyCategoryId,
                SignupType: req.SignupType);

            signups = await repo.SearchByNumberRangeAsync(query, ct);
            fileName = $"batch-{reportType}-{numberStart}-{numberEnd}.pdf";
        }

        if (signups.Count == 0)
            throw new DomainException("BATCH_NO_SIGNUPS", "查無符合條件的報名資料");

        return new BatchReportPlan(reportType, fileName, signups);
    }
}

public sealed record BatchReportRequest(
    string ReportType,
    int? NumberStart = null,
    int? NumberEnd = null,
    int? Year = null,
    bool YearGte = false,
    Guid? CeremonyCategoryId = null,
    int? SignupType = null,
    IReadOnlyList<Guid>? SignupIds = null,
    // 「選取符合條件的全部 N 筆」模式：前端送搜尋條件、後端重查（2026-08-31）。
    // 存在的理由是報名搜尋改成分頁續載後，前端手上不再有完整的 id 集合。
    SignupSearchQuery? SearchQuery = null);
