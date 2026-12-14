namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Xunit;

/// <summary>
/// The room <see cref="Menu"/> leaves for a popup that is open when it renders: BeerCSS draws the
/// <c>menu</c> outside the button's box, so the button has to carry the space in the flow.
/// </summary>
public sealed class MenuTests : BunitContext
{
    private IRenderedComponent<Menu> RenderMenu(
        Action<ComponentParameterCollectionBuilder<Menu>>? extra = null) =>
        Render<Menu>(menu =>
        {
            menu.Add(x => x.ChildContent, "<span>Menu</span>");
            menu.Add(x => x.MenuItems, new List<MenuItem>());
            extra?.Invoke(menu);
        });

    [Theory]
    [InlineData(Color.Primary, "primary")]
    [InlineData(Color.Secondary, "secondary")]
    [InlineData(Color.Tertiary, "tertiary")]
    [InlineData(Color.Error, "error")]
    public void ColorAddsItsClass(Color color, string expected)
    {
        var button = RenderMenu(menu => menu.Add(x => x.Color, color)).Find("button");

        Assert.Contains(expected, button.ClassList);
    }

    [Fact]
    public void ADefaultColorAddsNoClass()
    {
        var button = RenderMenu().Find("button");

        Assert.Equal("button", button.GetAttribute("class"));
    }

    [Fact]
    public void ColourKeepsTheCallersClass()
    {
        var button = RenderMenu(menu => menu
                .Add(x => x.Color, Color.Primary)
                .AddUnmatched("class", "border"))
            .Find("button");

        Assert.Contains("primary", button.ClassList);
        Assert.Contains("border", button.ClassList);
    }

    [Fact]
    public void ASecondRenderLeavesOneCopyOfTheColourClass()
    {
        var cut = RenderMenu(menu => menu.Add(x => x.Color, Color.Primary));

        cut.Render();

        Assert.Single(cut.Find("button").ClassList, className => className == "primary");
    }

    [Fact]
    public void GroupAddsTheGroupClassToThePopup()
    {
        var menu = RenderMenu(menu => menu.Add(x => x.Group, true)).Find("menu");

        Assert.Contains("group", menu.ClassList);
        Assert.Contains("no-wrap", menu.ClassList);
    }

    [Fact]
    public void SmallSpaceAddsItsClassToThePopup()
    {
        var menu = RenderMenu(menu => menu.Add(x => x.SmallSpace, true)).Find("menu");

        Assert.Contains("small-space", menu.ClassList);
    }

    [Fact]
    public void APopupThatAsksForNeitherKeepsItsOwnClasses()
    {
        var menu = RenderMenu().Find("menu");

        Assert.Equal("no-wrap bottom", menu.GetAttribute("class"));
    }

    [Fact]
    public void ACircleButtonCarriesTheCircleAndExtraClasses()
    {
        var button = RenderMenu(menu => menu
                .Add(x => x.Circle, true)
                .Add(x => x.Size, Size.Extra))
            .Find("button");

        Assert.Contains("circle", button.ClassList);
        Assert.Contains("extra", button.ClassList);
    }

    [Fact]
    public void AnOpenMenuLeavesTheRoomBelowItsButton()
    {
        var button = RenderMenu(menu => menu
                .Add(x => x.Active, true)
                .Add(x => x.PopupRoom, "12rem"))
            .Find("button");

        Assert.Equal("margin-block-end: 12rem", button.GetAttribute("style"));
    }

    [Fact]
    public void AMenuThatOpensUpwardsLeavesTheRoomAboveItsButton()
    {
        var button = RenderMenu(menu => menu
                .Add(x => x.Active, true)
                .Add(x => x.Vertical, VerticalPosition.Top)
                .Add(x => x.PopupRoom, "12rem"))
            .Find("button");

        Assert.Equal("margin-block-start: 12rem", button.GetAttribute("style"));
    }

    [Fact]
    public void AClosedMenuLeavesNoRoom()
    {
        var button = RenderMenu(menu => menu.Add(x => x.PopupRoom, "12rem")).Find("button");

        Assert.False(button.HasAttribute("style"));
    }

    [Fact]
    public void WithoutRoomThereIsNoStyleAttribute()
    {
        var button = RenderMenu(menu => menu.Add(x => x.Active, true)).Find("button");

        Assert.False(button.HasAttribute("style"));
    }

    [Fact]
    public void TheCallersStyleSurvivesTheRoom()
    {
        var button = RenderMenu(menu => menu
                .Add(x => x.Active, true)
                .Add(x => x.PopupRoom, "12rem")
                .AddUnmatched("style", "margin-inline: 1rem;"))
            .Find("button");

        Assert.Equal("margin-inline: 1rem; margin-block-end: 12rem", button.GetAttribute("style"));
    }

    [Fact]
    public void TheRoomLeavesTheRestOfTheMarkupAlone()
    {
        var menu = RenderMenu(m => m
            .Add(x => x.Active, true)
            .Add(x => x.PopupRoom, "12rem"));

        Assert.Contains("active", menu.Find("menu").ClassList);
        Assert.Equal("Menu", menu.Find("button span").TextContent);
    }
}
