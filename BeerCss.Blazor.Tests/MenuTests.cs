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
    public void UnstyledDropsTheButtonClass()
    {
        var button = RenderMenu(menu => menu.Add(x => x.Unstyled, true)).Find("button");

        Assert.DoesNotContain("button", button.ClassList);
    }

    [Fact]
    public void MinAddsItsClassToThePopup()
    {
        var menu = RenderMenu(menu => menu.Add(x => x.Min, true)).Find("menu");

        Assert.Contains("min", menu.ClassList);
    }

    [Fact]
    public void NoWrapCanBeTurnedOff()
    {
        var menu = RenderMenu(menu => menu.Add(x => x.NoWrap, false)).Find("menu");

        Assert.DoesNotContain("no-wrap", menu.ClassList);
    }

    [Fact]
    public void PopupColorAddsItsClassToThePopupOnly()
    {
        var cut = RenderMenu(menu => menu.Add(x => x.PopupColor, Color.PrimaryContainer));

        Assert.Contains("primary-container", cut.Find("menu").ClassList);
        Assert.DoesNotContain("primary-container", cut.Find("button").ClassList);
    }

    [Fact]
    public void MenuContentReplacesTheItems()
    {
        var cut = Render<Menu>(menu =>
        {
            menu.Add(x => x.ChildContent, "<span>Menu</span>");
            menu.Add(x => x.MenuContent, "<li>Custom item</li>");
        });

        Assert.Equal("Custom item", cut.Find("menu li").TextContent);
    }

    [Fact]
    public void NestedRendersOnlyThePopup()
    {
        var cut = Render<Menu>(menu =>
        {
            menu.Add(x => x.Nested, true);
            menu.Add(x => x.MenuContent, "<li>Nested item</li>");
        });

        Assert.Empty(cut.FindAll("button"));
        Assert.Equal("no-wrap bottom", cut.Find("menu").GetAttribute("class"));
        Assert.Equal("Nested item", cut.Find("menu li").TextContent);
    }

    [Fact]
    public void NestedPopupColorAddsItsClassToTheMenu()
    {
        var cut = Render<Menu>(menu =>
        {
            menu.Add(x => x.Nested, true);
            menu.Add(x => x.PopupColor, Color.PrimaryContainer);
            menu.Add(x => x.MenuContent, "<li>Nested item</li>");
        });

        Assert.Contains("primary-container", cut.Find("menu").ClassList);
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
    public void RoundingAddsItsClassToTheTrigger()
    {
        var cut = RenderMenu(menu => menu.Add(x => x.Rounding, Rounding.RightRound));

        Assert.Contains("right-round", cut.Find("button").ClassList);
        Assert.DoesNotContain("right-round", cut.Find("menu").ClassList);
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
