namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The two navigations BeerCSS builds from one component: the rail the page grid puts beside
/// <c>main</c>, and the bar below it. The page can give them different items, and the rail carries the
/// classes a long index needs.
/// </summary>
public sealed class NavBarTests : BunitContext
{
    private static readonly RenderFragment RailItem = builder => builder.AddContent(0, "Rail item");
    private static readonly RenderFragment BarItem = builder => builder.AddContent(0, "Bar item");
    private static readonly RenderFragment Header = builder => builder.AddContent(0, "Header item");

    private IRenderedComponent<NavBar> RenderNavBar(Action<ComponentParameterCollectionBuilder<NavBar>>? extra = null) =>
        Render<NavBar>(navBar =>
        {
            navBar.Add(x => x.ChildContent, RailItem);
            extra?.Invoke(navBar);
        });

    [Fact]
    public void BothNavigationsRenderTheRailItemsByDefault()
    {
        var component = RenderNavBar();

        var rail = component.FindAll("nav")[0];
        var bar = component.FindAll("nav")[1];

        Assert.Equal(3, rail.ClassList.Count);
        Assert.Contains("m", rail.ClassList);
        Assert.Contains("l", rail.ClassList);
        Assert.Contains("left", rail.ClassList);
        Assert.Equal("s bottom", bar.ClassName);
        Assert.Contains("Rail item", rail.TextContent);
        Assert.Equal("Rail item", bar.TextContent.Trim());
    }

    [Fact]
    public void BottomContentGivesTheBarItsOwnItems()
    {
        var component = RenderNavBar(navBar => navBar.Add(x => x.BottomContent, BarItem));

        Assert.Contains("Rail item", component.FindAll("nav")[0].TextContent);
        Assert.DoesNotContain("Bar item", component.FindAll("nav")[0].TextContent);
        Assert.Equal("Bar item", component.FindAll("nav")[1].TextContent.Trim());
    }

    [Fact]
    public void TheHeaderRendersInTheRailsHeaderAfterTheToggle()
    {
        var component = RenderNavBar(navBar => navBar.Add(x => x.Header, Header));

        var header = component.Find("nav header");

        Assert.Equal("button", header.Children[0].TagName.ToLowerInvariant());
        Assert.Contains("Header item", header.TextContent);
        Assert.True(
            header.TextContent.IndexOf("Header item", StringComparison.Ordinal)
                > header.TextContent.IndexOf("menu", StringComparison.Ordinal));
    }

    [Fact]
    public void ExpandedStartsTheRailAtMaxAndTheToggleCollapsesIt()
    {
        var component = RenderNavBar(navBar => navBar.Add(x => x.Expanded, true));

        var rail = component.FindAll("nav")[0];

        Assert.Contains("max", rail.ClassList);

        component.Find("nav header button").Click();

        Assert.DoesNotContain("max", component.FindAll("nav")[0].ClassList);
    }

    [Fact]
    public void CollapsedByDefault()
    {
        var rail = RenderNavBar().FindAll("nav")[0];

        Assert.DoesNotContain("max", rail.ClassList);
        Assert.DoesNotContain("scroll", rail.ClassList);
    }

    [Fact]
    public void ScrollLetsTheRailScrollAndLeavesTheBarAlone()
    {
        var component = RenderNavBar(navBar => navBar.Add(x => x.Scroll, true));

        Assert.Contains("scroll", component.FindAll("nav")[0].ClassList);
        Assert.DoesNotContain("scroll", component.FindAll("nav")[1].ClassList);
    }

    [Fact]
    public void UnmatchedAttributesLandOnTheRail()
    {
        var component = RenderNavBar(navBar => navBar
            .AddUnmatched("id", "navigation-rail1")
            .AddUnmatched("class", "no-margin"));

        var rail = component.FindAll("nav")[0];

        Assert.Equal("navigation-rail1", rail.Id);
        Assert.Contains("no-margin", rail.ClassList);
        Assert.Contains("m", rail.ClassList);

        var bar = component.FindAll("nav")[1];

        Assert.True(string.IsNullOrEmpty(bar.Id));
        Assert.DoesNotContain("no-margin", bar.ClassList);
    }
}
