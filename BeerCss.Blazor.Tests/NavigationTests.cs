namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The classes on the <c>nav</c>, which a screenshot only shows in the arrangements the stories use:
/// <c>Wrap</c> lets the items flow onto another line instead of overflowing, <c>Vertical</c> stacks
/// them in a column, and the default adds nothing beside the alignment.
/// </summary>
public sealed class NavigationTests : BunitContext
{
    private static readonly RenderFragment Item = builder => builder.AddContent(0, "Button");

    private IRenderedComponent<Navigation> RenderNavigation(
        Action<ComponentParameterCollectionBuilder<Navigation>>? extra = null) =>
        Render<Navigation>(nav =>
        {
            nav.Add(x => x.ChildContent, Item);
            extra?.Invoke(nav);
        });

    [Fact]
    public void WrapAddsTheClassToTheNav()
    {
        var nav = RenderNavigation(n => n.Add(x => x.Wrap, true)).Find("nav");

        Assert.Contains("wrap", nav.ClassList);
    }

    [Fact]
    public void VerticalAddsTheClassToTheNav()
    {
        var nav = RenderNavigation(n => n.Add(x => x.Vertical, true)).Find("nav");

        Assert.Contains("vertical", nav.ClassList);
    }

    [Fact]
    public void TheNavCarriesNoClassByDefault()
    {
        var nav = RenderNavigation().Find("nav");

        Assert.DoesNotContain("wrap", nav.ClassList);
        Assert.DoesNotContain("vertical", nav.ClassList);
        Assert.Empty(nav.ClassList);
    }

    [Fact]
    public void ANavigationTakesAContainerColour()
    {
        var nav = RenderNavigation(n => n.Add(x => x.Color, Color.PrimaryContainer)).Find("nav");

        Assert.Contains("primary-container", nav.ClassList);
    }

    [Fact]
    public void ANavigationTakesASize()
    {
        var nav = RenderNavigation(n => n.Add(x => x.Size, Size.Small)).Find("nav");

        Assert.Contains("small", nav.ClassList);
    }

    private void AssertAddsClass(string expected, Action<ComponentParameterCollectionBuilder<Navigation>> parameter)
    {
        var nav = RenderNavigation(parameter).Find("nav");

        Assert.Contains(expected, nav.ClassList);
    }

    [Fact]
    public void HorizontalAddsItsClass() => AssertAddsClass("horizontal", n => n.Add(x => x.Horizontal, true));

    [Fact]
    public void FillAddsItsClass() => AssertAddsClass("fill", n => n.Add(x => x.Fill, true));

    [Fact]
    public void BorderAddsItsClass() => AssertAddsClass("border", n => n.Add(x => x.Border, true));

    [Fact]
    public void TabbedAddsItsClass() => AssertAddsClass("tabbed", n => n.Add(x => x.Tabbed, true));

    [Fact]
    public void GroupAddsItsClass() => AssertAddsClass("group", n => n.Add(x => x.Group, true));

    [Fact]
    public void ToolbarAddsItsClass() => AssertAddsClass("toolbar", n => n.Add(x => x.Toolbar, true));

    [Fact]
    public void ConnectedAddsItsClass() => AssertAddsClass("connected", n => n.Add(x => x.Connected, true));

    [Fact]
    public void SplitAddsItsClass() => AssertAddsClass("split", n => n.Add(x => x.Split, true));

    [Fact]
    public void NoWrapAddsItsClass() => AssertAddsClass("no-wrap", n => n.Add(x => x.NoWrap, true));

    [Fact]
    public void MaxAddsItsClass() => AssertAddsClass("max", n => n.Add(x => x.Max, true));

    [Fact]
    public void LeftAddsItsClass() => AssertAddsClass("left", n => n.Add(x => x.Left, true));

    [Fact]
    public void RightAddsItsClass() => AssertAddsClass("right", n => n.Add(x => x.Right, true));

    [Fact]
    public void TopAddsItsClass() => AssertAddsClass("top", n => n.Add(x => x.Top, true));

    [Fact]
    public void BottomAddsItsClass() => AssertAddsClass("bottom", n => n.Add(x => x.Bottom, true));

    [Fact]
    public void RoundingAddsItsClass() => AssertAddsClass("right-round", n => n.Add(x => x.Rounding, Rounding.RightRound));

    [Fact]
    public void UnmatchedAttributesReachTheNav()
    {
        var nav = RenderNavigation(n => n.AddUnmatched("id", "default-badges")).Find("nav");

        Assert.Equal("default-badges", nav.GetAttribute("id"));
    }

    [Fact]
    public void WrapSitsBesideTheAlignmentAndTheCallersClass()
    {
        var nav = RenderNavigation(n => n
                .Add(x => x.Wrap, true)
                .Add(x => x.Align, HorizontalPosition.Center)
                .AddUnmatched("class", "no-margin"))
            .Find("nav");

        Assert.Contains("wrap", nav.ClassList);
        Assert.Contains("center-align", nav.ClassList);
        Assert.Contains("no-margin", nav.ClassList);
    }
}
