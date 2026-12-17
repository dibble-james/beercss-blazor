namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// <c>Padding</c> is the plain <c>padding</c> div, and it takes the colour, text-colour and rounding
/// helpers from their families. A caller's attributes still merge beside all of it, and the fill
/// values keep the class they always had.
/// </summary>
public sealed class PaddingTests : BunitContext
{
    private static readonly RenderFragment Text = builder => builder.AddContent(0, "Text");

    [Fact]
    public void ACallersClassStaysBesideThePadding()
    {
        var padding = Render<Padding>(builder => builder
                .Add(x => x.ChildContent, Text)
                .AddUnmatched("class", "border"))
            .Find("div");

        Assert.Contains("padding", padding.ClassList);
        Assert.Contains("border", padding.ClassList);
    }

    [Fact]
    public void TheComponentRendersOnlyItsOwnClassByDefault()
    {
        var padding = Render<Padding>(builder => builder.Add(x => x.ChildContent, Text)).Find("div");

        Assert.Contains("padding", padding.ClassList);
        Assert.Single(padding.ClassList);
    }

    [Theory]
    [InlineData(Color.Primary, "primary")]
    [InlineData(Color.Secondary, "secondary")]
    [InlineData(Color.Tertiary, "tertiary")]
    [InlineData(Color.Error, "error")]
    [InlineData(Color.PrimaryContainer, "primary-container")]
    [InlineData(Color.SecondaryContainer, "secondary-container")]
    [InlineData(Color.TertiaryContainer, "tertiary-container")]
    [InlineData(Color.ErrorContainer, "error-container")]
    [InlineData(Color.InverseSurface, "inverse-surface")]
    [InlineData(Color.InversePrimary, "inverse-primary")]
    [InlineData(Color.SurfaceDim, "surface-dim")]
    [InlineData(Color.SurfaceBright, "surface-bright")]
    [InlineData(Color.SurfaceVariant, "surface-variant")]
    [InlineData(Color.Surface, "surface")]
    [InlineData(Color.Background, "background")]
    [InlineData(Color.SurfaceContainerLowest, "surface-container-lowest")]
    [InlineData(Color.SurfaceContainerLow, "surface-container-low")]
    [InlineData(Color.SurfaceContainer, "surface-container")]
    [InlineData(Color.SurfaceContainerHigh, "surface-container-high")]
    [InlineData(Color.SurfaceContainerHighest, "surface-container-highest")]
    public void ColorAddsItsClass(Color color, string expected)
    {
        var padding = Render<Padding>(builder => builder
                .Add(x => x.ChildContent, Text)
                .Add(x => x.Color, color))
            .Find("div");

        Assert.Contains("padding", padding.ClassList);
        Assert.Contains(expected, padding.ClassList);
    }

    [Fact]
    public void TextColorAndRoundingJoinTheColour()
    {
        var padding = Render<Padding>(builder => builder
                .Add(x => x.ChildContent, Text)
                .Add(x => x.TextColor, TextColor.Primary)
                .Add(x => x.Color, Color.PrimaryContainer)
                .Add(x => x.Rounding, Rounding.Round))
            .Find("div");

        Assert.Contains("padding", padding.ClassList);
        Assert.Contains("primary-text", padding.ClassList);
        Assert.Contains("primary-container", padding.ClassList);
        Assert.Contains("round", padding.ClassList);
    }

    [Fact]
    public void ADefaultAddsNoHelperClass()
    {
        var padding = Render<Padding>(builder => builder.Add(x => x.ChildContent, Text)).Find("div");

        Assert.DoesNotContain("round", padding.ClassList);
        Assert.DoesNotContain("primary-container", padding.ClassList);
        Assert.DoesNotContain("primary-text", padding.ClassList);
    }

    [Fact]
    public void ASecondRenderLeavesOneCopyOfTheColour()
    {
        var cut = Render<Padding>(builder => builder
            .Add(x => x.ChildContent, Text)
            .Add(x => x.Color, Color.PrimaryContainer));

        cut.Render();

        Assert.Single(cut.Find("div").ClassList, className => className == "primary-container");
    }

    [Fact]
    public void SmallReplacesTheDefaultPadding()
    {
        var padding = Render<Padding>(builder => builder
                .Add(x => x.ChildContent, Text)
                .Add(x => x.Small, true))
            .Find("div");

        Assert.Contains("small-padding", padding.ClassList);
        Assert.DoesNotContain("padding", padding.ClassList);
    }
}
