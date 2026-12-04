namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Xunit;

/// <summary>
/// Which element the app bar renders on. BeerCSS places the bottom app bar by putting the same bar in
/// the page's <c>footer</c> region, so <c>Position</c> decides the element and nothing else about the
/// bar changes with it.
/// </summary>
public sealed class AppBarTests : BunitContext
{
    [Fact]
    public void DefaultRendersTheHeaderAndNoFooter()
    {
        var component = Render<AppBar>(appBar => appBar.Add(x => x.Headline, "MyApp"));

        Assert.Single(component.FindAll("header"));
        Assert.Empty(component.FindAll("footer"));
        Assert.Equal("MyApp", component.Find("header h6").TextContent.Trim());
    }

    [Fact]
    public void BottomRendersTheFooterWithTheSameBar()
    {
        var component = Render<AppBar>(appBar =>
        {
            appBar.Add(x => x.Position, AppBarPosition.Bottom);
            appBar.Add(x => x.Headline, "MyApp");
            appBar.Add(x => x.BackUri, "/");
            appBar.Add(x => x.IconUri, "/icon.png");
        });

        var footer = component.Find("footer");

        Assert.Empty(component.FindAll("header"));
        Assert.NotNull(footer.QuerySelector("nav"));
        Assert.Contains("primary-container", footer.ClassList);
        Assert.Equal("/icon.png", footer.QuerySelector("nav img")!.GetAttribute("src"));
        Assert.Single(footer.QuerySelectorAll("nav button"));
        Assert.Equal("MyApp", footer.QuerySelector("nav h6")!.TextContent.Trim());
    }

    [Fact]
    public void UnmatchedAttributesLandOnTheRenderedElement()
    {
        var component = Render<AppBar>(appBar =>
        {
            appBar.Add(x => x.Position, AppBarPosition.Bottom);
            appBar.AddUnmatched("class", "no-margin");
            appBar.AddUnmatched("data-test", "bar");
        });

        var footer = component.Find("footer");

        Assert.Contains("no-margin", footer.ClassList);
        Assert.Equal("bar", footer.GetAttribute("data-test"));
    }
}
