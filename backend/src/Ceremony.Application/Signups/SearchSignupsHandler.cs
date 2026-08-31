namespace Ceremony.Application.Signups;

/// <summary>
/// 報名搜尋。
/// </summary>
/// <remarks>
/// Legacy: SignupForm.cs:71-74 (btnSearch_Click) + :807-864 (LoadSearchSignups PredicateBuilder AND/OR)
/// Blueprint: docs/blueprints/api-endpoints/get-signups.md
/// Coverage:  docs/blueprints/legacy-coverage/signup-form.md (rows 1, 2, 24)
/// </remarks>
public sealed class SearchSignupsHandler(ISignupRepository repo)
{
    public async Task<SignupListResponse> HandleAsync(SignupSearchQuery query, CancellationToken ct = default)
    {
        var normalized = SignupQueryNormalizer.Normalize(query);
        var page = await repo.SearchAsync(normalized, ct);
        return new SignupListResponse(page.Items, page.Total, normalized.Page, normalized.PageSize);
    }
}
