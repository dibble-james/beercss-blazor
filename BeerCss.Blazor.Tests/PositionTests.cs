namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The classes on <see cref="Position"/>'s div: its own <c>Row</c>, <c>Right</c> and <c>Shadow</c>
/// parameters, the text colour and rounding helpers it takes from their interfaces, and the classes
/// it already wrote. Every default adds nothing, so a position that asks for none renders what it
/// did.
/// </summary>
public sealed class PositionTests : BunitContext
{
    private static readonly RenderFragment Content = builder => builder.AddContent(0, "Overlay");

    private IRenderedComponent<Position> RenderPosition(
        Action<ComponentParameterCollectionBuilder<Position>>? extra = null) =>
        Render<Position>(position =>
        {
            position.Add(x => x.ChildContent, Content);
            extra?.Invoke(position);
        });

    [Fact]
    public void RowAddsItsClass()
    {
        var div = RenderPosition(position => position.Add(x => x.Row, true)).Find("div");

        Assert.Contains("row", div.ClassList);
    }

    [Fact]
    public void RightPinsTheBoxToTheInlineEnd()
    {
        var div = RenderPosition(position => position.Add(x => x.Right, true)).Find("div");

        Assert.Contains("right", div.ClassList);
    }

    [Theory]
    [InlineData(ShadowSide.Top, "top-shadow")]
    [InlineData(ShadowSide.Bottom, "bottom-shadow")]
    [InlineData(ShadowSide.Left, "left-shadow")]
    [InlineData(ShadowSide.Right, "right-shadow")]
    public void ShadowAddsItsClass(ShadowSide shadow, string expected)
    {
        var div = RenderPosition(position => position.Add(x => x.Shadow, shadow)).Find("div");

        Assert.Contains(expected, div.ClassList);
    }

    [Fact]
    public void TextColorAddsItsClass()
    {
        var div = RenderPosition(position => position.Add(x => x.TextColor, TextColor.White)).Find("div");

        Assert.Contains("white-text", div.ClassList);
    }

    [Fact]
    public void DefaultsLeaveTheNewClassesOff()
    {
        var div = RenderPosition().Find("div");

        foreach (var cssClass in new[] { "row", "right", "top-shadow", "bottom-shadow", "left-shadow", "right-shadow", "white-text", "round", "top-round", "bottom-round" })
        {
            Assert.DoesNotContain(cssClass, div.ClassList);
        }
    }

    [Fact]
    public void TheNewClassesSitBesideThePositioningAndTheCallersClass()
    {
        var div = RenderPosition(position => position
                .Add(x => x.Row, true)
                .Add(x => x.Vertical, VerticalPosition.Bottom)
                .Add(x => x.Horizontal, HorizontalPosition.Left)
                .Add(x => x.Right, true)
                .Add(x => x.Padding, true)
                .Add(x => x.Shadow, ShadowSide.Bottom)
                .Add(x => x.TextColor, TextColor.White)
                .Add(x => x.Rounding, Rounding.BottomRound)
                .AddUnmatched("class", "overlay"))
            .Find("div");

        foreach (var cssClass in new[] { "absolute", "row", "padding", "bottom", "left", "right", "bottom-shadow", "white-text", "bottom-round", "overlay" })
        {
            Assert.Contains(cssClass, div.ClassList);
        }
    }
}
