using Ceremony.Application.Prepay;
using Ceremony.Application.Signups;
using Ceremony.Domain.Exceptions;
using FluentAssertions;
using Moq;

namespace Ceremony.Application.Tests.Prepay;

public sealed class PrepayLoadHandlerTests
{
    private readonly Mock<IPrepayRepository> _repo = new();
    private readonly CallerContext _caller = new(AdminId: 1, AdminName: "alice");

    private static readonly Guid TargetCat = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid SourceCat = Guid.Parse("22222222-2222-2222-2222-222222222222");

    private PrepayLoadHandler CreateSut() => new(_repo.Object);

    private static PrepayLoadRequest Req(int group = 1) => new(
        SourceYear: 114, SourceCeremonyId: SourceCat,
        TargetYear: 115, TargetCeremonyId: TargetCat,
        BelieverGroup: group);

    private static PrepaySourceRow Src(Guid? bid = null, int? num = null, bool fixedNum = false,
        int signupType = 1, int? prepayYear = null, Guid? prepayCat = null, int? prepaySort = null,
        string? prepayTitle = null, string? name = "來源姓名", string? phone = "0912",
        string? hallName = "來源堂號", int? signupEmployeeType = 1, bool? signupIsFixedNumber = null) =>
        new(
            SignupId: Guid.NewGuid(),
            BelieverId: bid ?? Guid.NewGuid(),
            SignupType: signupType,
            NumberTitle: "No", Number: num, Fee: 100, Name: name, Phone: phone,
            HallName: hallName,
            SignupEmployeeType: signupEmployeeType,
            SignupIsFixedNumber: signupIsFixedNumber ?? fixedNum,
            LivingNames: [null, null, null, null, null, null],
            DeadNames: [null, null, null, null, null, null],
            MailZipcodeId: null, MailZipcode: null, MailCity: "台北市", MailZone: "中正區", MailAddress: "a",
            TextZipcodeId: null, TextZipcode: null, TextCity: null, TextZone: null, TextAddress: null,
            Remark: null,
            PrepayYear: prepayYear, PrepayCeremonyCategoryId: prepayCat,
            PrepayCeremonySort: prepaySort, PrepayCeremonyTitle: prepayTitle,
            IsFixedNumber: fixedNum, EmployeeType: 1,
            BelieverName: "信眾姓名", BelieverPhone: "0900", BelieverHallName: "信眾堂號");

    /// <summary>攔截傳給 repo 的候選清單並回傳 canned 結果。</summary>
    private (List<PrepayCandidate> fixedC, List<PrepayCandidate> nonFixedC) CaptureBatch(PrepayLoadResponse canned)
    {
        List<PrepayCandidate> fixedC = [];
        List<PrepayCandidate> nonFixedC = [];
        _repo.Setup(r => r.InsertPrepayBatchAsync(115, TargetCat, It.IsAny<int>(),
                It.IsAny<IReadOnlyList<PrepayCandidate>>(), It.IsAny<IReadOnlyList<PrepayCandidate>>(), default))
            .Callback<int, Guid, int, IReadOnlyList<PrepayCandidate>, IReadOnlyList<PrepayCandidate>, CancellationToken>(
                (_, _, _, f, nf, _) => { fixedC.AddRange(f); nonFixedC.AddRange(nf); })
            .ReturnsAsync(canned);
        return (fixedC, nonFixedC);
    }

    private static PrepayLoadResponse Canned(int loaded = 0, int skipped = 0) =>
        new(loaded, skipped, new PrepayLoadDetails(0, 0, 0, []));

    [Fact]
    public async Task TargetYearZero_throws_REQUIRED_verbatim()
    {
        var act = () => CreateSut().HandleAsync(Req() with { TargetYear = 0 }, _caller);
        await act.Should().ThrowAsync<DomainException>()
            .Where(e => e.ErrorCode == "VALIDATION_REQUIRED" && e.Message == "請選擇年份");
    }

    [Fact]
    public async Task TargetCeremonyEmpty_throws_REQUIRED_verbatim()
    {
        var act = () => CreateSut().HandleAsync(Req() with { TargetCeremonyId = Guid.Empty }, _caller);
        await act.Should().ThrowAsync<DomainException>()
            .Where(e => e.ErrorCode == "VALIDATION_REQUIRED" && e.Message == "請選擇法會");
    }

    [Fact]
    public async Task InvalidGroup_throws_INVALID()
    {
        var act = () => CreateSut().HandleAsync(Req(group: 99), _caller);
        await act.Should().ThrowAsync<DomainException>()
            .Where(e => e.ErrorCode == "VALIDATION_INVALID");
    }

    [Fact]
    public async Task CategoryNotFound_throws()
    {
        _repo.Setup(r => r.GetCeremonyCategoryAsync(TargetCat, default)).ReturnsAsync(((string, int)?)null);

        var act = () => CreateSut().HandleAsync(Req(), _caller);
        await act.Should().ThrowAsync<DomainException>()
            .Where(e => e.ErrorCode == "CATEGORY_NOT_FOUND");
    }

    [Fact]
    public async Task Passes_response_from_repo_through()
    {
        _repo.Setup(r => r.GetCeremonyCategoryAsync(TargetCat, default)).ReturnsAsync(("春季", 1));
        _repo.Setup(r => r.GetPrepaySourcesAsync(114, SourceCat, 1, 1, 115, 1, default)).ReturnsAsync([]);
        CaptureBatch(new PrepayLoadResponse(7, 2, new PrepayLoadDetails(3, 4, 1, [10, 12])));

        var result = await CreateSut().HandleAsync(Req(), _caller);

        result.Loaded.Should().Be(7);
        result.Skipped.Should().Be(2);
        result.Details.FilledGaps.Should().Equal(10, 12);
    }

    [Fact]
    public async Task Splits_fixed_and_nonFixed_and_copies_source_season_fields()
    {
        _repo.Setup(r => r.GetCeremonyCategoryAsync(TargetCat, default)).ReturnsAsync(("春季", 1));
        var f = Src(num: 5, fixedNum: true, prepayYear: 115);
        var nf = Src(num: 9, fixedNum: false, prepayYear: 115);
        _repo.Setup(r => r.GetPrepaySourcesAsync(114, SourceCat, 1, 1, 115, 1, default)).ReturnsAsync([f, nf]);
        var (fixedC, nonFixedC) = CaptureBatch(Canned());

        await CreateSut().HandleAsync(Req(), _caller);

        fixedC.Should().HaveCount(1);
        nonFixedC.Should().HaveCount(1);

        fixedC[0].IsFixedNumber.Should().BeTrue();
        fixedC[0].PreservedNumber.Should().Be(5, because: "固定候選帶原號");
        nonFixedC[0].PreservedNumber.Should().BeNull(because: "非固定候選不保留來源號");

        // 2026-09-04：載入來源那一季報名列上的值，不再一律留 null 讓 view 回退（可能過期的）信眾主檔。
        fixedC[0].Signup.Name.Should().Be("來源姓名");
        fixedC[0].Signup.Phone.Should().Be("0912");
        fixedC[0].Signup.HallName.Should().Be("來源堂號");
        fixedC[0].Signup.EmployeeType.Should().Be(1);
        fixedC[0].Signup.IsFixedNumber.Should().BeTrue();
        nonFixedC[0].Signup.Name.Should().Be("來源姓名");
        nonFixedC[0].Signup.Phone.Should().Be("0912");

        // Log 是純快照（無 view 回退）→ 寫那一季的有效值。
        fixedC[0].Log.Name.Should().Be("來源姓名");
        fixedC[0].Log.Phone.Should().Be("0912");
        fixedC[0].Log.HallName.Should().Be("來源堂號");
        fixedC[0].Log.MailCity.Should().Be("台北市");
        fixedC[0].Log.MailZone.Should().Be("中正區");
    }

    [Fact]
    public async Task SourceWithoutOverrides_keeps_nulls_so_view_falls_back_to_believer()
    {
        _repo.Setup(r => r.GetCeremonyCategoryAsync(TargetCat, default)).ReturnsAsync(("春季", 1));
        // 那一季本來就沒有自有值（舊系統寫入的列）→ 新報名同樣留 null，顯示仍回退信眾主檔。
        var src = Src(num: 3, prepayYear: 115, name: null, phone: null, hallName: null,
            signupEmployeeType: null, fixedNum: false) with { SignupIsFixedNumber = null };
        _repo.Setup(r => r.GetPrepaySourcesAsync(114, SourceCat, 1, 1, 115, 1, default)).ReturnsAsync([src]);
        var (_, nonFixedC) = CaptureBatch(Canned());

        await CreateSut().HandleAsync(Req(), _caller);

        nonFixedC[0].Signup.Name.Should().BeNull();
        nonFixedC[0].Signup.Phone.Should().BeNull();
        nonFixedC[0].Signup.HallName.Should().BeNull();
        nonFixedC[0].Signup.EmployeeType.Should().BeNull();
        nonFixedC[0].Signup.IsFixedNumber.Should().BeNull();

        // 但 log 沒有回退機制 → 寫信眾主檔快照（Name 欄且為 NOT NULL）。
        nonFixedC[0].Log.Name.Should().Be("信眾姓名");
        nonFixedC[0].Log.Phone.Should().Be("0900");
        nonFixedC[0].Log.HallName.Should().Be("信眾堂號");
    }

    [Fact]
    public async Task ClearedHallName_stays_empty_string_not_believer_fallback()
    {
        _repo.Setup(r => r.GetCeremonyCategoryAsync(TargetCat, default)).ReturnsAsync(("春季", 1));
        // 空字串＝那一季明確清空堂號（哨兵值，見 signup-hallname-isolation.md）→ 載入後仍是空白。
        var src = Src(num: 3, prepayYear: 115, hallName: "");
        _repo.Setup(r => r.GetPrepaySourcesAsync(114, SourceCat, 1, 1, 115, 1, default)).ReturnsAsync([src]);
        var (_, nonFixedC) = CaptureBatch(Canned());

        await CreateSut().HandleAsync(Req(), _caller);

        nonFixedC[0].Signup.HallName.Should().BeEmpty();
        nonFixedC[0].Log.HallName.Should().BeEmpty();
    }

    [Fact]
    public async Task FuturePrepayYear_marks_candidate_carriedForward()
    {
        _repo.Setup(r => r.GetCeremonyCategoryAsync(TargetCat, default)).ReturnsAsync(("春季", 1));
        var futureCat = Guid.NewGuid();
        var src = Src(fixedNum: false, prepayYear: 117, prepayCat: futureCat);  // > targetYear 115
        _repo.Setup(r => r.GetPrepaySourcesAsync(114, SourceCat, 1, 1, 115, 1, default)).ReturnsAsync([src]);
        var (_, nonFixedC) = CaptureBatch(Canned());

        await CreateSut().HandleAsync(Req(), _caller);

        nonFixedC[0].CarriedForward.Should().BeTrue();
        nonFixedC[0].Signup.PrepayYear.Should().Be(117);
        nonFixedC[0].Signup.PrepayCeremonyCategoryId.Should().Be(futureCat);
    }

    [Fact]
    public async Task SamePrepayYear_atOrBeforeTargetSort_doesNotCarryForward()
    {
        _repo.Setup(r => r.GetCeremonyCategoryAsync(TargetCat, default)).ReturnsAsync(("春季", 5));
        // PrepayYear == targetYear 115，prepaySort(5) == targetSort(5) → 已結算，不結轉
        var src = Src(fixedNum: false, prepayYear: 115, prepayCat: Guid.NewGuid(), prepaySort: 5);
        _repo.Setup(r => r.GetPrepaySourcesAsync(114, SourceCat, 1, 1, 115, 5, default)).ReturnsAsync([src]);
        var (_, nonFixedC) = CaptureBatch(Canned());

        await CreateSut().HandleAsync(Req(), _caller);

        nonFixedC[0].CarriedForward.Should().BeFalse();
        nonFixedC[0].Signup.PrepayYear.Should().BeNull();
        nonFixedC[0].Signup.PrepayCeremonyCategoryId.Should().BeNull();
    }
}
