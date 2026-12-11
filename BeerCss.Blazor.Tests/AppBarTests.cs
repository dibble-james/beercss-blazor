namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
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
    public void IconAndBackButtonShareTheBar()
    {
        var component = Render<AppBar>(appBar =>
        {
            appBar.Add(x => x.Headline, "MyApp");
            appBar.Add(x => x.BackUri, "/back");
            appBar.Add(x => x.IconUri, "/icon.png");
        });

        var bar = component.Find("header nav");
        var icon = bar.Children[0];
        var back = bar.Children[1];

        // The stylesheet draws the logo from the nav's midpoint rather than from its place in the flow,
        // and the button is drawn first by `order: -1` rather than by its place in the markup, so the
        // left slot is the button's whichever of the two comes first here.
        Assert.Equal("div", icon.TagName.ToLowerInvariant());
        Assert.NotNull(icon.QuerySelector("img"));
        Assert.Equal("button", back.TagName.ToLowerInvariant());
        Assert.Empty(back.QuerySelectorAll("img"));
        Assert.Equal("MyApp", bar.QuerySelector("h6")!.TextContent.Trim());

        back.Click();
        Assert.EndsWith("/back", component.Services.GetRequiredService<NavigationManager>().Uri);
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

    [Fact]
    public void TheCallersClassStaysBesideTheHeadersOwn()
    {
        var header = Render<AppBar>(appBar => appBar
                .Add(x => x.Headline, "MyApp")
                .AddUnmatched("class", "border"))
            .Find("header");

        Assert.Contains("primary-container", header.ClassList);
        Assert.Contains("border", header.ClassList);
    }

    [Fact]
    public void TheCallersClassStaysBesideTheFootersOwn()
    {
        var footer = Render<AppBar>(appBar => appBar
                .Add(x => x.Position, AppBarPosition.Bottom)
                .Add(x => x.Headline, "MyApp")
                .AddUnmatched("class", "border"))
            .Find("footer");

        Assert.Contains("primary-container", footer.ClassList);
        Assert.Contains("border", footer.ClassList);
    }
}
