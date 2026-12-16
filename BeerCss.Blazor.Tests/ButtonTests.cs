namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components.Buttons;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The <c>button</c> element <see cref="Button"/> renders: the <c>button</c> class it adds on its own,
/// and the two flags a rail's header chip needs to drop it and keep the shape helpers.
/// </summary>
public sealed class ButtonTests : BunitContext
{
    private static readonly RenderFragment Label = builder => builder.AddContent(0, "Get started");

    [Fact]
    public void AButtonCarriesTheButtonClassAndTheButtonType()
    {
        var button = Render<Button>(b => b.Add(x => x.ChildContent, Label)).Find("button");

        Assert.Equal("button", button.GetAttribute("class"));
        Assert.Equal("button", button.GetAttribute("type"));
    }

    [Theory]
    [InlineData(TextColor.Black, "black-text")]
    [InlineData(TextColor.White, "white-text")]
    [InlineData(TextColor.Primary, "primary-text")]
    [InlineData(TextColor.Secondary, "secondary-text")]
    [InlineData(TextColor.Tertiary, "tertiary-text")]
    [InlineData(TextColor.Error, "error-text")]
    [InlineData(TextColor.InversePrimary, "inverse-primary-text")]
    public void TextColorAddsItsClass(TextColor textColor, string expected)
    {
        var button = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.TextColor, textColor))
            .Find("button");

        Assert.Contains("button", button.ClassList);
        Assert.Contains(expected, button.ClassList);
    }

    [Fact]
    public void TextColorKeepsTheCallersClass()
    {
        var button = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.TextColor, TextColor.White)
                .AddUnmatched("class", "border"))
            .Find("button");

        Assert.Contains("button", button.ClassList);
        Assert.Contains("border", button.ClassList);
        Assert.Contains("white-text", button.ClassList);
    }

    [Fact]
    public void ASecondRenderLeavesOneCopyOfTheClass()
    {
        var cut = Render<Button>(b => b
            .Add(x => x.ChildContent, Label)
            .Add(x => x.TextColor, TextColor.White));

        cut.Render();

        Assert.Single(cut.Find("button").ClassList, className => className == "white-text");
    }

    [Fact]
    public void GoingBackToDefaultDropsTheTextColourClass()
    {
        var cut = Render<Button>(b => b
            .Add(x => x.ChildContent, Label)
            .Add(x => x.TextColor, TextColor.White));

        cut.Render(b => b
            .Add(x => x.ChildContent, Label)
            .Add(x => x.TextColor, TextColor.Default));

        Assert.DoesNotContain("white-text", cut.Find("button").ClassList);
    }

    [Theory]
    [InlineData(Color.Primary, "primary")]
    [InlineData(Color.Secondary, "secondary")]
    [InlineData(Color.Tertiary, "tertiary")]
    [InlineData(Color.Error, "error")]
    [InlineData(Color.InverseSurface, "inverse-surface")]
    public void ColorAddsItsClass(Color color, string expected)
    {
        var button = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.Color, color))
            .Find("button");

        Assert.Contains("button", button.ClassList);
        Assert.Contains(expected, button.ClassList);
    }

    [Fact]
    public void AnUnstyledCircleButtonWithSizeAndPaletteIsASwatch()
    {
        var button = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.Unstyled, true)
                .Add(x => x.Circle, true)
                .Add(x => x.Size, Size.Small)
                .Add(x => x.Palette, PaletteColor.Red)
                .AddUnmatched("aria-hidden", "true"))
            .Find("button");

        Assert.Equal("circle small red", button.GetAttribute("class"));
        Assert.Equal("true", button.GetAttribute("aria-hidden"));
    }

    [Fact]
    public void ColorKeepsTheCallersClass()
    {
        var button = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.Color, Color.Primary)
                .AddUnmatched("class", "border"))
            .Find("button");

        Assert.Contains("button", button.ClassList);
        Assert.Contains("primary", button.ClassList);
        Assert.Contains("border", button.ClassList);
    }

    [Fact]
    public void BothFamiliesJoinInOneClassList()
    {
        var button = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.Color, Color.Primary)
                .Add(x => x.TextColor, TextColor.White))
            .Find("button");

        Assert.Contains("primary", button.ClassList);
        Assert.Contains("white-text", button.ClassList);
    }

    [Fact]
    public void ASecondRenderLeavesOneCopyOfTheColourClass()
    {
        var cut = Render<Button>(b => b
            .Add(x => x.ChildContent, Label)
            .Add(x => x.Color, Color.Primary));

        cut.Render();

        Assert.Single(cut.Find("button").ClassList, className => className == "primary");
    }

    [Fact]
    public void LinkAddsItsClass()
    {
        var button = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.Link, true))
            .Find("button");

        Assert.Contains("link", button.ClassList);
        Assert.Contains("button", button.ClassList);
    }

    [Fact]
    public void AnUnstyledTransparentLinkKeepsTheSiteClasses()
    {
        var button = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.Unstyled, true)
                .Add(x => x.Transparent, true)
                .Add(x => x.Link, true))
            .Find("button");

        Assert.Equal("transparent link", button.GetAttribute("class"));
    }

    [Fact]
    public void UnstyledDropsTheButtonClassAndKeepsTheShapeHelpers()
    {
        var button = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.Unstyled, true)
                .Add(x => x.Square, true)
                .Add(x => x.Rounding, Rounding.Round)
                .Add(x => x.Extend, "Get started"))
            .Find("button");

        Assert.Equal(["square", "extend", "round"], button.ClassList);
        Assert.Equal("button", button.GetAttribute("type"));
        Assert.Contains("Get started", button.TextContent);
    }

    [Fact]
    public void HrefRendersAnAnchorWithTheButtonClasses()
    {
        var link = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.Href, "https://github.com/beercss/beercss")
                .Add(x => x.Transparent, true)
                .Add(x => x.Circle, true)
                .AddUnmatched("aria-label", "GitHub")
                .AddUnmatched("target", "_self"))
            .Find("a");

        Assert.Equal("button transparent circle", link.GetAttribute("class"));
        Assert.Equal("https://github.com/beercss/beercss", link.GetAttribute("href"));
        Assert.Equal("GitHub", link.GetAttribute("aria-label"));
        Assert.Equal("_self", link.GetAttribute("target"));
        Assert.Null(link.GetAttribute("type"));
    }

    [Fact]
    public void VerticalAddsTheVerticalClass()
    {
        var button = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.Direction, Orientation.Vertical))
            .Find("button");

        Assert.Contains("button", button.ClassList);
        Assert.Contains("vertical", button.ClassList);
    }

    [Fact]
    public void HorizontalAddsNothing()
    {
        var button = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.Direction, Orientation.Horizontal))
            .Find("button");

        Assert.Equal("button", button.GetAttribute("class"));
    }

    [Fact]
    public void TheDirectionIsOffUnlessAskedFor()
    {
        var button = Render<Button>(b => b.Add(x => x.ChildContent, Label)).Find("button");

        Assert.Equal("button", button.GetAttribute("class"));
    }

    [Fact]
    public void VerticalKeepsTheCallersClass()
    {
        var button = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.Direction, Orientation.Vertical)
                .AddUnmatched("class", "border"))
            .Find("button");

        Assert.Contains("vertical", button.ClassList);
        Assert.Contains("border", button.ClassList);
    }

    [Fact]
    public void VerticalReachesTheAnchorToo()
    {
        var link = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.Direction, Orientation.Vertical)
                .Add(x => x.Href, "https://github.com/beercss/beercss"))
            .Find("a");

        Assert.Equal("button vertical", link.GetAttribute("class"));
    }

    [Fact]
    public void SquareIsOffUnlessAskedFor()
    {
        var button = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.Unstyled, true))
            .Find("button");

        Assert.Equal(string.Empty, button.GetAttribute("class"));
    }

    [Fact]
    public void ActiveAddsTheStateClass()
    {
        var button = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.Unstyled, true)
                .Add(x => x.Active, true))
            .Find("button");

        Assert.Equal("active", button.GetAttribute("class"));
    }

    [Fact]
    public void ActiveReachesTheAnchorToo()
    {
        var link = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.Unstyled, true)
                .Add(x => x.Active, true)
                .Add(x => x.Href, "https://github.com/beercss/beercss"))
            .Find("a");

        Assert.Equal("active", link.GetAttribute("class"));
    }
}
