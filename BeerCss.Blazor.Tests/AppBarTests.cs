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
/// bar changes with it. <c>Floating</c> is the other shell: a fixed header holding the caller's own
/// bar in a <c>margin</c> wrapper.
/// </summary>
public sealed class AppBarTests : BunitContext
{
    private static readonly RenderFragment Pill = builder => builder.AddMarkupContent(0, "<span>pill</span>");
    [Fact]
    public void DefaultRendersTheHeaderAndNoFooter()
    {
        var component = Render<AppBar>(appBar => appBar.Add(x => x.Headline, "MyApp"));

        Assert.Single(component.FindAll("header"));
        Assert.Empty(component.FindAll("footer"));
        Assert.Equal("primary-container", component.Find("header").GetAttribute("class"));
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
    public void CustomContentReplacesThePagesOwnNavOnTheHeader()
    {
        var header = Render<AppBar>(appBar => appBar.Add(x => x.ChildContent, Pill)).Find("header");

        Assert.Equal("pill", header.TextContent.Trim());
        Assert.Empty(header.QuerySelectorAll("nav"));
        Assert.Empty(header.ClassList);
    }

    [Fact]
    public void CustomContentReplacesThePagesOwnNavOnTheFooter()
    {
        var component = Render<AppBar>(appBar => appBar
            .Add(x => x.Position, AppBarPosition.Bottom)
            .Add(x => x.ChildContent, Pill));
        var footer = component.Find("footer");

        Assert.Empty(component.FindAll("header"));
        Assert.Equal("pill", footer.TextContent.Trim());
        Assert.Empty(footer.QuerySelectorAll("nav"));
        Assert.Empty(footer.ClassList);
    }

    [Fact]
    public void FillPaintsTheBarWithoutTheDefaultContainer()
    {
        var header = Render<AppBar>(appBar => appBar
                .Add(x => x.Fill, true)
                .Add(x => x.ChildContent, Pill))
            .Find("header");

        Assert.Contains("fill", header.ClassList);
        Assert.DoesNotContain("primary-container", header.ClassList);
    }

    [Theory]
    [InlineData(Color.Primary, "primary")]
    [InlineData(Color.PrimaryContainer, "primary-container")]
    [InlineData(Color.SecondaryContainer, "secondary-container")]
    [InlineData(Color.TertiaryContainer, "tertiary-container")]
    public void ColorPaintsTheBar(Color color, string expected)
    {
        var header = Render<AppBar>(appBar => appBar
                .Add(x => x.Color, color)
                .Add(x => x.ChildContent, Pill))
            .Find("header");

        Assert.Contains(expected, header.ClassList);
        Assert.Single(header.ClassList, className => className == expected);
    }

    [Fact]
    public void FloatingRendersTheFixedHeaderWithTheMarginWrapper()
    {
        var header = Render<AppBar>(appBar => appBar
                .Add(x => x.Floating, true)
                .Add(x => x.Transparent, true)
                .Add(x => x.CenterAlign, true)
                .Add(x => x.Min, true)
                .Add(x => x.ChildContent, Pill))
            .Find("header");

        Assert.Equal("fixed transparent center-align min", header.GetAttribute("class"));
        Assert.Equal("pill", header.QuerySelector("div.margin")!.TextContent.Trim());
        Assert.Empty(header.QuerySelectorAll("nav"));
    }

    [Fact]
    public void FloatingWithoutModifiersIsTheFixedHeaderAlone()
    {
        var header = Render<AppBar>(appBar => appBar
                .Add(x => x.Floating, true)
                .Add(x => x.ChildContent, Pill))
            .Find("header");

        Assert.Equal("fixed", header.GetAttribute("class"));
        Assert.NotNull(header.QuerySelector("div.margin"));
    }

    [Fact]
    public void FloatingLeavesOutThePagesOwnBarAndRegion()
    {
        var component = Render<AppBar>(appBar => appBar
            .Add(x => x.Floating, true)
            .Add(x => x.Position, AppBarPosition.Bottom)
            .Add(x => x.Headline, "MyApp")
            .Add(x => x.BackUri, "/")
            .Add(x => x.IconUri, "/icon.png")
            .Add(x => x.ChildContent, Pill));

        var header = component.Find("header");

        Assert.Empty(component.FindAll("footer"));
        Assert.Empty(header.QuerySelectorAll("nav"));
        Assert.Null(header.QuerySelector("h6"));
        Assert.DoesNotContain("primary-container", header.ClassList);
    }

    [Fact]
    public void TheCallersClassStaysBesideTheFloatingHeader()
    {
        var header = Render<AppBar>(appBar => appBar
                .Add(x => x.Floating, true)
                .AddUnmatched("class", "border"))
            .Find("header");

        Assert.Equal("fixed border", header.GetAttribute("class"));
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
