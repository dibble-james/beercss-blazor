namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The classes on the <c>aside</c>: <c>Padding</c>, <c>Direction</c>, <c>SmallWidth</c> and the
/// height helper it takes from <c>IHaveHeightSize</c>. Every new parameter is off by default, so an
/// existing side panel renders what it did.
/// </summary>
public sealed class SideContentTests : BunitContext
{
    private static readonly RenderFragment Text = builder => builder.AddContent(0, "Text");

    private IRenderedComponent<SideContent> RenderSideContent(
        Action<ComponentParameterCollectionBuilder<SideContent>>? extra = null) =>
        Render<SideContent>(side =>
        {
            side.Add(x => x.ChildContent, Text);
            extra?.Invoke(side);
        });

    [Fact]
    public void TheAsideCarriesNoClassByDefault()
    {
        var aside = RenderSideContent().Find("aside");

        Assert.Empty(aside.ClassList);
    }

    [Fact]
    public void SmallWidthAddsTheClassToTheAside()
    {
        var aside = RenderSideContent(side => side.Add(x => x.SmallWidth, true)).Find("aside");

        Assert.Contains("small-width", aside.ClassList);
    }

    [Fact]
    public void TheHeightHelperAddsTheClassToTheAside()
    {
        var aside = RenderSideContent(side => side.Add(x => x.Height, HeightSize.Small)).Find("aside");

        Assert.Contains("small-height", aside.ClassList);
    }

    [Fact]
    public void PaddingDirectionSmallWidthAndHeightJoinTheCallersClass()
    {
        var aside = RenderSideContent(side => side
                .Add(x => x.Padding, true)
                .Add(x => x.Direction, Direction.Right)
                .Add(x => x.SmallWidth, true)
                .Add(x => x.Height, HeightSize.Small)
                .AddUnmatched("class", "border"))
            .Find("aside");

        Assert.Contains("padding", aside.ClassList);
        Assert.Contains("right", aside.ClassList);
        Assert.Contains("small-width", aside.ClassList);
        Assert.Contains("small-height", aside.ClassList);
        Assert.Contains("border", aside.ClassList);
    }
}
