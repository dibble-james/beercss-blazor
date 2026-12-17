namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components.Typography;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The heading classes, which the visual suite only shows in the combinations the stories use: a tag
/// keeps its own scale until <c>Scale</c> asks for another level's class, an element that is not the
/// native tag always carries the class, and <c>Alignment</c> adds BeerCSS's two heading alignments.
/// </summary>
public sealed class HeadingTests : BunitContext
{
    private static readonly RenderFragment Text = builder => builder.AddContent(0, "Heading");

    private IRenderedComponent<T> RenderHeading<T>(Action<ComponentParameterCollectionBuilder<T>>? extra = null)
        where T : HeadingBase =>
        Render<T>(heading =>
        {
            heading.Add(x => x.ChildContent, Text);
            extra?.Invoke(heading);
        });

    [Fact]
    public void TheTagsOwnScaleAddsNoClass()
    {
        // The native tag is already sized by the tag itself, so the default markup is unchanged.
        var heading = RenderHeading<H5>().Find("h5");

        Assert.Empty(heading.ClassList);
    }

    [Fact]
    public void ScaleRendersTheOtherLevelsClass()
    {
        var heading = RenderHeading<H2>(h => h.Add(x => x.Scale, 5)).Find("h2");

        Assert.Contains("h5", heading.ClassList);
        Assert.Single(heading.ClassList);
    }

    [Fact]
    public void ScaleMatchingTheTagAddsNoClass()
    {
        var heading = RenderHeading<H2>(h => h.Add(x => x.Scale, 2)).Find("h2");

        Assert.Empty(heading.ClassList);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public void ScaleOutsideOneToSixThrows(int scale)
    {
        // BeerCSS has no rule for a class outside the six levels, so the value is refused where it is set.
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => RenderHeading<H2>(h => h.Add(x => x.Scale, scale)));

        Assert.Equal("Scale", exception.ParamName);
    }

    [Theory]
    [InlineData(HeadingAlignment.Middle, "middle-align")]
    [InlineData(HeadingAlignment.Center, "center-align")]
    public void AlignmentAddsItsClass(HeadingAlignment alignment, string expected)
    {
        var heading = RenderHeading<H2>(h => h.Add(x => x.Alignment, alignment)).Find("h2");

        Assert.Contains(expected, heading.ClassList);
        Assert.Single(heading.ClassList);
    }

    [Fact]
    public void AlignmentDefaultsToNoClass()
    {
        var heading = RenderHeading<H2>().Find("h2");

        Assert.DoesNotContain("middle-align", heading.ClassList);
        Assert.DoesNotContain("center-align", heading.ClassList);
    }

    [Fact]
    public void MaxAddsItsClass()
    {
        var heading = RenderHeading<H6>(h => h
                .Add(x => x.Max, true)
                .Add(x => x.Alignment, HeadingAlignment.Center))
            .Find("h6");

        Assert.Contains("max", heading.ClassList);
        Assert.Contains("center-align", heading.ClassList);
    }

    [Fact]
    public void MaxDefaultsToNoClass()
    {
        var heading = RenderHeading<H6>().Find("h6");

        Assert.Empty(heading.ClassList);
    }

    [Fact]
    public void LargeAddsItsClass()
    {
        var heading = RenderHeading<H2>(h => h.Add(x => x.Large, true)).Find("h2");

        Assert.Contains("large", heading.ClassList);
        Assert.Single(heading.ClassList);
    }

    [Fact]
    public void LargeDefaultsToNoClass()
    {
        var heading = RenderHeading<H2>().Find("h2");

        Assert.DoesNotContain("large", heading.ClassList);
    }

    [Fact]
    public void HeadingUsesItsLevelForTheClassWhenScaleIsUnset()
    {
        var heading = Render<Heading>(h => h
                .Add(x => x.ChildContent, Text)
                .Add(x => x.Level, 2)
                .Add(x => x.As, "div"))
            .Find("div");

        Assert.Contains("h2", heading.ClassList);
    }

    [Fact]
    public void HeadingRendersTheScaleOverItsLevel()
    {
        var heading = Render<Heading>(h => h
                .Add(x => x.ChildContent, Text)
                .Add(x => x.Level, 2)
                .Add(x => x.As, "div")
                .Add(x => x.Scale, 5))
            .Find("div");

        Assert.Contains("h5", heading.ClassList);
        Assert.DoesNotContain("h2", heading.ClassList);
    }

    [Fact]
    public void SmallAndTheCallersClassStayBesideTheScale()
    {
        var heading = RenderHeading<H2>(h => h
                .Add(x => x.Scale, 5)
                .Add(x => x.Small, true)
                .AddUnmatched("class", "no-margin"))
            .Find("h2");

        Assert.Contains("h5", heading.ClassList);
        Assert.Contains("small", heading.ClassList);
        Assert.Contains("no-margin", heading.ClassList);
    }
}
