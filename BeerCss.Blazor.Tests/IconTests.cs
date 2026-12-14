namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The two things an <see cref="Icon"/> draws: the Material Symbols ligature it holds as content, and
/// the SVG outline <c>Path</c> adds for a mark no ligature has. The outline is written twice — as the
/// path's <c>d</c> attribute and as the CSS <c>d</c> property — because the scoped BeerCSS build's
/// opening <c>all: revert</c> resets the property the attribute maps to.
/// </summary>
public sealed class IconTests : BunitContext
{
    private const string Mark = "M12,2A10,10 0 0,0 2,12Z";

    private static readonly RenderFragment Ligature = builder => builder.AddContent(0, "home");

    [Fact]
    public void ALigatureIsTextAndNoShape()
    {
        var icon = Render<Icon>(b => b.Add(x => x.ChildContent, Ligature)).Find("i");

        Assert.Equal("home", icon.TextContent.Trim());
        Assert.Empty(icon.QuerySelectorAll("svg"));
    }

    [Fact]
    public void PathRendersTheOutlineTwice()
    {
        var path = Render<Icon>(b => b.Add(x => x.Path, Mark)).Find("i svg path");

        Assert.Equal(Mark, path.GetAttribute("d"));
        Assert.Equal($"d: path('{Mark}')", path.GetAttribute("style"));
    }

    [Fact]
    public void TheOutlineIsDrawnInTheDefaultViewBox()
    {
        var svg = Render<Icon>(b => b.Add(x => x.Path, Mark)).Find("svg");

        Assert.Equal("0 0 24 24", svg.GetAttribute("viewBox"));
        Assert.Equal("true", svg.GetAttribute("aria-hidden"));
    }

    [Fact]
    public void ViewBoxIsTheCallers()
    {
        var svg = Render<Icon>(b => b
                .Add(x => x.Path, Mark)
                .Add(x => x.ViewBox, "0 0 16 16"))
            .Find("svg");

        Assert.Equal("0 0 16 16", svg.GetAttribute("viewBox"));
    }

    [Fact]
    public void NoPathLeavesNoViewBoxInTheMarkup()
    {
        var icon = Render<Icon>(b => b.Add(x => x.ChildContent, Ligature)).Find("i");

        Assert.DoesNotContain("viewBox", icon.OuterHtml);
    }

    [Fact]
    public void TheCallersStyleStaysOnTheIconBesideTheOutlinesOwn()
    {
        var icon = Render<Icon>(b => b
                .Add(x => x.Path, Mark)
                .AddUnmatched("style", "position: relative"))
            .Find("i");

        Assert.Equal("position: relative", icon.GetAttribute("style"));
        Assert.Equal($"d: path('{Mark}')", icon.QuerySelector("svg path")!.GetAttribute("style"));
    }

    [Fact]
    public void IconPaintsItsGlyphWithATextColour()
    {
        var icon = Render<Icon>(x => x.Add(p => p.TextColor, TextColor.Primary)).Find("i");

        Assert.Contains("primary-text", icon.ClassList);
    }

    [Fact]
    public void IconTakesAPaletteHueAsATextColour()
    {
        // The progress gallery's light-green, painted as text the way BeerCSS's own galleries do.
        var icon = Render<Icon>(x => x.Add(p => p.TextColor, TextColor.LightGreen)).Find("i");

        Assert.Contains("light-green-text", icon.ClassList);
    }

    [Fact]
    public void AnIconWithoutAColourHasNoClass()
    {
        var icon = Render<Icon>(x => x.AddChildContent("home")).Find("i");

        Assert.Equal(string.Empty, icon.GetAttribute("class"));
    }

    [Fact]
    public void TheFillHelperJoinsTheMark()
    {
        var icon = Render<Icon>(b => b
                .Add(x => x.Path, Mark)
                .Add(x => x.Fill, true))
            .Find("i");

        Assert.Equal("fill", icon.GetAttribute("class"));
        Assert.NotNull(icon.QuerySelector("svg path"));
    }
}
