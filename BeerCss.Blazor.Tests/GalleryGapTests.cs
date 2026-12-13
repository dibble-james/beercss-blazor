namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The colour, size and elevation parameters the home galleries needed, one test per class they
/// write, and the defaults that must keep every component's markup as it was.
/// </summary>
public sealed class GalleryGapTests : BunitContext
{
    /// <summary>One row is enough: the class lists do not depend on the content.</summary>
    private static readonly string[] Rows = ["a"];

    private IRenderedComponent<Toolbar> RenderToolbar(
        bool fill = false,
        Color color = Color.Default,
        Elevation elevation = Elevation.NoElevate) =>
        Render<Toolbar>(toolbar => toolbar
            .Add(p => p.Fill, fill)
            .Add(p => p.Color, color)
            .Add(p => p.Elevation, elevation)
            .AddChildContent("Toolbar"));

    [Fact]
    public void BadgeTakesTheThemeColours()
    {
        var badge = Render<Badge>(x => x.Add(p => p.Color, Color.Primary)).Find(".badge");

        Assert.Contains("primary", badge.ClassList);
    }

    [Fact]
    public void BadgeTakesATextColour()
    {
        var badge = Render<Badge>(x => x.Add(p => p.TextColor, TextColor.White)).Find(".badge");

        Assert.Contains("white-text", badge.ClassList);
    }

    [Fact]
    public void ADefaultBadgeKeepsItsMarkup()
    {
        var badge = Render<Badge>(x => x.AddChildContent("1")).Find(".badge");

        Assert.Equal("badge top", badge.GetAttribute("class"));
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
    public void ProgressTakesAPaletteHueAsATextColour()
    {
        var progress = Render<Progress>(x => x.Add(p => p.TextColor, TextColor.Orange)).Find("progress");

        Assert.Contains("orange-text", progress.ClassList);
    }

    [Fact]
    public void ProgressMaxStretchesTheBar()
    {
        var progress = Render<Progress>(x => x.Add(p => p.Max, true)).Find("progress");

        Assert.Contains("max", progress.ClassList);
    }

    [Fact]
    public void ANavigationTakesAContainerColour()
    {
        var nav = Render<Navigation>(x => x
                .Add(p => p.Color, Color.PrimaryContainer)
                .AddChildContent("nav"))
            .Find("nav");

        Assert.Contains("primary-container", nav.ClassList);
    }

    [Fact]
    public void ANavigationTakesASize()
    {
        var nav = Render<Navigation>(x => x
                .Add(p => p.Size, Size.Small)
                .AddChildContent("nav"))
            .Find("nav");

        Assert.Contains("small", nav.ClassList);
    }

    [Fact]
    public void TableMinShrinksTheTable()
    {
        var table = RenderTable(min: true).Find("table");

        Assert.Contains("min", table.ClassList);
    }

    [Fact]
    public void TableFixedHoldsItsColumns()
    {
        var table = RenderTable(fixedColumns: true).Find("table");

        Assert.Contains("fixed", table.ClassList);
    }

    [Fact]
    public void ATabsStripTakesMinAndMax()
    {
        var strip = Render<Tabs>(tabs => tabs
                .Add(p => p.Min, true)
                .Add(p => p.Max, true))
            .Find(".tabs");

        Assert.Contains("min", strip.ClassList);
        Assert.Contains("max", strip.ClassList);
        Assert.Equal(3, strip.ClassList.Count);
    }

    [Fact]
    public void AToolbarFillPaintsTheBar()
    {
        var bar = RenderToolbar(fill: true).Find("nav.toolbar");

        Assert.Contains("fill", bar.ClassList);
    }

    [Fact]
    public void AToolbarTakesAContainerColour()
    {
        var bar = RenderToolbar(color: Color.SecondaryContainer).Find("nav.toolbar");

        Assert.Contains("secondary-container", bar.ClassList);
    }

    [Fact]
    public void AToolbarTakesAnElevation()
    {
        var bar = RenderToolbar(elevation: Elevation.LargeElevate).Find("nav.toolbar");

        Assert.Contains("large-elevate", bar.ClassList);
    }

    [Fact]
    public void ADefaultToolbarKeepsItsMarkup()
    {
        var bar = RenderToolbar().Find("nav.toolbar");

        Assert.Equal("toolbar", bar.GetAttribute("class"));
    }

    private IRenderedComponent<Table<string>> RenderTable(bool min = false, bool fixedColumns = false) =>
        Render<Table<string>>(table => table
            .Add(p => p.Rows, Rows)
            .Add(p => p.ItemTemplate, (RenderFragment<string>)(row => builder => builder.AddContent(0, row)))
            .Add(p => p.KeyExpression, row => row)
            .Add(p => p.Min, min)
            .Add(p => p.Fixed, fixedColumns));
}
