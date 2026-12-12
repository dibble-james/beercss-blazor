namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Xunit;

/// <summary>
/// <c>Divider</c> keeps its own mapping from <see cref="Space"/> to the <c>hr</c> size classes, because
/// BeerCSS's divider rule is <c>hr.small</c> and not <c>.space</c>. These tests fix that mapping and
/// the caller's <c>class</c>, which reaches the <c>hr</c> only after the capture property and the
/// merge were added.
/// </summary>
public sealed class DividerTests : BunitContext
{
    [Theory]
    [InlineData(Space.Small, "small")]
    [InlineData(Space.Medium, "medium")]
    [InlineData(Space.Large, "large")]
    public void SpacingAddsTheDividersOwnClass(Space spacing, string expected)
    {
        var divider = Render<Divider>(builder => builder.Add(x => x.Spacing, spacing)).Find("hr");

        Assert.Contains(expected, divider.ClassList);
    }

    [Fact]
    public void TheDefaultIsTheSmallMarginAndNoneAddsNoClass()
    {
        var plain = Render<Divider>().Find("hr");
        var none = Render<Divider>(builder => builder.Add(x => x.Spacing, Space.None)).Find("hr");

        Assert.Contains("small", plain.ClassList);
        Assert.DoesNotContain("medium", plain.ClassList);
        Assert.DoesNotContain("space", plain.ClassList);
        Assert.DoesNotContain("no-space", none.ClassList);
        Assert.Empty(none.ClassList);
    }

    [Fact]
    public void ACallersClassStaysBesideTheDivider()
    {
        var divider = Render<Divider>(builder => builder
                .Add(x => x.Spacing, Space.Medium)
                .AddUnmatched("class", "border"))
            .Find("hr");

        Assert.Contains("medium", divider.ClassList);
        Assert.Contains("border", divider.ClassList);
    }
}
