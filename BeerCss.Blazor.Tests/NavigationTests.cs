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
