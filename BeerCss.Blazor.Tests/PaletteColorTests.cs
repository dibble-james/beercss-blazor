namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The palette family: one value for each of the 190 classes BeerCSS's stylesheet paints, the
/// <c>Palette</c> parameter the generator writes from <c>IHavePaletteColor</c>, and the class it
/// renders on the wrappers that take the fill helper. <c>PaletteColor.Default</c> adds no class.
/// </summary>
public sealed class PaletteColorTests : BunitContext
{
    private static readonly RenderFragment Text = builder => builder.AddContent(0, "Text");

    [Theory]
    [InlineData(PaletteColor.Yellow4, "yellow4")]
    [InlineData(PaletteColor.Amber1, "amber1")]
    [InlineData(PaletteColor.Red10, "red10")]
    [InlineData(PaletteColor.BlueGrey10, "blue-grey10")]
    [InlineData(PaletteColor.DeepOrange7, "deep-orange7")]
    [InlineData(PaletteColor.DeepPurple2, "deep-purple2")]
    [InlineData(PaletteColor.LightBlue5, "light-blue5")]
    [InlineData(PaletteColor.LightGreen9, "light-green9")]
    public void TheValueIsTheStylesheetsClass(PaletteColor palette, string expected)
    {
        Assert.Equal(expected, palette.ToCssClass());
    }

    [Fact]
    public void EveryValueIsALowercaseClassWithAShade()
    {
        var shades = Enum.GetValues<PaletteColor>().Where(value => value != PaletteColor.Default).ToArray();

        Assert.Equal(190, shades.Length);
        Assert.All(shades, value => Assert.Matches("^[a-z]+(-[a-z]+)*[0-9]{1,2}$", value.ToCssClass()));
        Assert.Equal(shades.Length, shades.Select(value => value.ToCssClass()).Distinct().Count());
    }

    [Fact]
    public void TheDefaultAndANumberOutsideTheEnumAddNoClass()
    {
        Assert.Equal(string.Empty, PaletteColor.Default.ToCssClass());
        Assert.Equal(string.Empty, ((PaletteColor)999).ToCssClass());
    }

    [Fact]
    public void TheParameterRendersOnTheWrappersThatTakeIt()
    {
        var align = Render<Align>(builder => builder
                .Add(x => x.ChildContent, Text)
                .Add(x => x.Palette, PaletteColor.Yellow4))
            .Find("div");

        Assert.Contains("yellow4", align.ClassList);

        var padding = Render<Padding>(builder => builder
                .Add(x => x.ChildContent, Text)
                .Add(x => x.Palette, PaletteColor.BlueGrey10)
                .AddUnmatched("class", "border"))
            .Find("div");

        Assert.Contains("blue-grey10", padding.ClassList);
        Assert.Contains("border", padding.ClassList);
    }

    [Fact]
    public void TheDefaultRendersNoPaletteClass()
    {
        var padding = Render<Padding>(builder => builder.Add(x => x.ChildContent, Text)).Find("div");

        Assert.All(
            Enum.GetValues<PaletteColor>().Select(value => value.ToCssClass()),
            palette => Assert.DoesNotContain(palette, padding.ClassList));
    }

    [Fact]
    public void ASecondRenderLeavesOneCopyOfThePalette()
    {
        var cut = Render<Padding>(builder => builder
            .Add(x => x.ChildContent, Text)
            .Add(x => x.Palette, PaletteColor.Green6));

        cut.Render();

        Assert.Single(cut.Find("div").ClassList, className => className == "green6");
    }
}
