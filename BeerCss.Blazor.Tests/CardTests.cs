namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The colour helper <see cref="Card"/> takes from <c>IHaveColor</c>: the parameter the generator
/// writes, the class it adds and the caller's <c>class</c> beside it. <c>Color.Default</c> adds
/// nothing, so a card that asks for no colour renders the markup it always has.
/// </summary>
public sealed class CardTests : BunitContext
{
    private static readonly RenderFragment Body = builder => builder.AddContent(0, "Card body");

    private IRenderedComponent<Card> RenderCard(Action<ComponentParameterCollectionBuilder<Card>>? extra = null) =>
        Render<Card>(card =>
        {
            card.Add(x => x.Content, Body);
            extra?.Invoke(card);
        });

    [Theory]
    [InlineData(Color.Primary, "primary")]
    [InlineData(Color.Secondary, "secondary")]
    [InlineData(Color.Tertiary, "tertiary")]
    [InlineData(Color.Error, "error")]
    public void ColorAddsItsClass(Color color, string expected)
    {
        var article = RenderCard(card => card.Add(x => x.Color, color)).Find("article");

        Assert.Contains(expected, article.ClassList);
    }

    [Fact]
    public void DefaultAddsNoColourClass()
    {
        var article = RenderCard().Find("article");

        Assert.Empty(article.ClassList);
    }

    [Fact]
    public void ColourKeepsTheCallersClass()
    {
        var article = RenderCard(card => card
                .Add(x => x.Color, Color.Tertiary)
                .AddUnmatched("class", "border"))
            .Find("article");

        Assert.Contains("tertiary", article.ClassList);
        Assert.Contains("border", article.ClassList);
    }

    [Fact]
    public void ASecondRenderLeavesOneCopyOfTheClass()
    {
        var cut = RenderCard(card => card.Add(x => x.Color, Color.Primary));

        cut.Render();

        Assert.Single(cut.Find("article").ClassList, className => className == "primary");
    }
}
