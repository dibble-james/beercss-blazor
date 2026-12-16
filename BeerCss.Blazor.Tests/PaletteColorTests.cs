namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The palette family: one value for each of the 211 classes BeerCSS's stylesheet paints, the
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
    [InlineData(PaletteColor.Red, "red")]
    [InlineData(PaletteColor.BlueGrey, "blue-grey")]
    [InlineData(PaletteColor.DeepOrange, "deep-orange")]
    [InlineData(PaletteColor.Black, "black")]
    [InlineData(PaletteColor.White, "white")]
    public void TheValueIsTheStylesheetsClass(PaletteColor palette, string expected)
    {
        Assert.Equal(expected, palette.ToCssClass());
    }

    [Fact]
    public void EveryValueIsALowercaseClass()
    {
        var classes = Enum.GetValues<PaletteColor>()
            .Where(value => value != PaletteColor.Default)
            .Select(value => value.ToCssClass())
            .ToArray();

        Assert.Equal(211, classes.Length);
        Assert.Equal(190, classes.Count(css => char.IsDigit(css[^1])));
        Assert.Equal(21, classes.Count(css => !char.IsDigit(css[^1])));
        Assert.All(classes, css => Assert.Matches("^[a-z]+(-[a-z]+)*[0-9]{0,2}$", css));
        Assert.Equal(classes.Length, classes.Distinct().Count());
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
