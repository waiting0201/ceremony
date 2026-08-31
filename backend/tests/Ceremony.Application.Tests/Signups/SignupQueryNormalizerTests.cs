using Ceremony.Application.Signups;
using FluentAssertions;

namespace Ceremony.Application.Tests.Signups;

/// <summary>
/// 正規化規則的靜態層測試。
/// </summary>
/// <remarks>
/// 這些規則原本只透過 <c>SearchSignupsHandler</c> 被測到。2026-08-31 匯出與「依搜尋條件批次列印」
/// 改成直接打 repository（不能被分頁截斷），三條路徑改為共用這一份正規化 ⇒ 在靜態層再鎖一次，
/// 確保「搜尋看到的」與「匯出/列印出來的」是同一組 WHERE。
/// </remarks>
public sealed class SignupQueryNormalizerTests
{
    [Fact]
    public void GuidEmpty_normalized_to_null()
        => SignupQueryNormalizer.Normalize(new SignupSearchQuery(CeremonyCategoryId: Guid.Empty))
            .CeremonyCategoryId.Should().BeNull();

    [Fact]
    public void SignupTypeMinusOne_normalized_to_null()
        => SignupQueryNormalizer.Normalize(new SignupSearchQuery(SignupType: -1))
            .SignupType.Should().BeNull();

    [Fact]
    public void NumberZero_normalized_to_null()
    {
        var q = SignupQueryNormalizer.Normalize(new SignupSearchQuery(NumberStart: 0, NumberEnd: 0));

        q.NumberStart.Should().BeNull();
        q.NumberEnd.Should().BeNull();
    }

    [Fact]
    public void NumberStartOnly_mirrors_to_end()
    {
        var q = SignupQueryNormalizer.Normalize(new SignupSearchQuery(NumberStart: 42));

        q.NumberStart.Should().Be(42);
        q.NumberEnd.Should().Be(42);
    }

    [Fact]
    public void NumberEndOnly_mirrors_to_start()
    {
        var q = SignupQueryNormalizer.Normalize(new SignupSearchQuery(NumberEnd: 42));

        q.NumberStart.Should().Be(42);
        q.NumberEnd.Should().Be(42);
    }

    [Fact]
    public void NumberRange_preserved()
    {
        var q = SignupQueryNormalizer.Normalize(new SignupSearchQuery(NumberStart: 10, NumberEnd: 20));

        q.NumberStart.Should().Be(10);
        q.NumberEnd.Should().Be(20);
    }

    [Fact]
    public void SearchKey_trimmed_or_nulled()
    {
        SignupQueryNormalizer.Normalize(new SignupSearchQuery(SearchKey: "  王  ")).SearchKey.Should().Be("王");
        SignupQueryNormalizer.Normalize(new SignupSearchQuery(SearchKey: "   ")).SearchKey.Should().BeNull();
    }

    [Fact]
    public void OtherConditions_preserved()
    {
        var q = SignupQueryNormalizer.Normalize(
            new SignupSearchQuery(Year: 115, IsScope: true, SignupType: 1, ScopeName: true, IsFixedNumber: true));

        q.Year.Should().Be(115);
        q.IsScope.Should().BeTrue();
        q.SignupType.Should().Be(1);
        q.ScopeName.Should().BeTrue();
        q.IsFixedNumber.Should().BeTrue();
    }

    [Fact]
    public void Paging_clamped()
    {
        SignupQueryNormalizer.Normalize(new SignupSearchQuery(Page: 0)).Page.Should().Be(1);
        SignupQueryNormalizer.Normalize(new SignupSearchQuery(Page: -3)).Page.Should().Be(1);
        SignupQueryNormalizer.Normalize(new SignupSearchQuery(Page: 5)).Page.Should().Be(5);

        SignupQueryNormalizer.Normalize(new SignupSearchQuery(PageSize: 0)).PageSize
            .Should().Be(SignupQueryNormalizer.DefaultPageSize);
        SignupQueryNormalizer.Normalize(new SignupSearchQuery(PageSize: 99999)).PageSize
            .Should().Be(SignupQueryNormalizer.MaxPageSize);
        SignupQueryNormalizer.Normalize(new SignupSearchQuery(PageSize: 50)).PageSize.Should().Be(50);
    }
}
