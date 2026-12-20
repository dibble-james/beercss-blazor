namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Xunit;

/// <summary>
/// The classes a toolbar takes for its fill, its colour and its elevation, and the bare markup it
/// keeps when it takes none of them.
/// </summary>
public sealed class ToolbarTests : BunitContext
{
    private IRenderedComponent<Toolbar> RenderToolbar(
        bool fill = false,
        Color color = Color.Default,
        Elevation elevation = Elevation.NoElevate,
        Orientation direction = Orientation.Horizontal,
        bool min = false,
        bool wrap = false) =>
        Render<Toolbar>(toolbar => toolbar
            .Add(p => p.Fill, fill)
            .Add(p => p.Color, color)
            .Add(p => p.Elevation, elevation)
            .Add(p => p.Direction, direction)
            .Add(p => p.Min, min)
            .Add(p => p.Wrap, wrap)
            .AddChildContent("Toolbar"));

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
    public void AToolbarMinShrinksToItsContent()
    {
        var bar = RenderToolbar(min: true).Find("nav.toolbar");

        Assert.Contains("min", bar.ClassList);
    }

    [Fact]
    public void AVerticalToolbarStacksItsControls()
    {
        var bar = RenderToolbar(direction: Orientation.Vertical).Find("nav.toolbar");

        Assert.Contains("vertical", bar.ClassList);
    }

    [Fact]
    public void AHorizontalToolbarAddsNothing()
    {
        var bar = RenderToolbar(direction: Orientation.Horizontal).Find("nav.toolbar");

        Assert.DoesNotContain("vertical", bar.ClassList);
    }

    [Fact]
    public void AWrappedToolbarLetsItsControlsFlow()
    {
        var bar = RenderToolbar(wrap: true).Find("nav.toolbar");

        Assert.Contains("wrap", bar.ClassList);
    }

    [Fact]
    public void ADefaultToolbarKeepsItsMarkup()
    {
        var bar = RenderToolbar().Find("nav.toolbar");

        Assert.Equal("toolbar", bar.GetAttribute("class"));
    }
}
