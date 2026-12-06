namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The two utility classes <c>Align</c> can add on top of its alignment: BeerCSS's text-colour helpers
/// and its three height helpers. Both are off by default, so an <c>Align</c> that asks for neither
/// renders the markup it always has.
/// </summary>
public sealed class AlignTests : BunitContext
{
    private static readonly RenderFragment Text = builder => builder.AddContent(0, "Aligned");

    private IRenderedComponent<Align> RenderAlign(Action<ComponentParameterCollectionBuilder<Align>>? extra = null) =>
        Render<Align>(align =>
        {
            align.Add(x => x.ChildContent, Text);
            extra?.Invoke(align);
        });

    [Theory]
    [InlineData(TextColor.Black, "black-text")]
    [InlineData(TextColor.White, "white-text")]
    [InlineData(TextColor.Primary, "primary-text")]
    [InlineData(TextColor.Secondary, "secondary-text")]
    [InlineData(TextColor.Tertiary, "tertiary-text")]
    [InlineData(TextColor.Error, "error-text")]
    public void TextColorAddsItsClass(TextColor textColor, string expected)
    {
        var align = RenderAlign(a => a.Add(x => x.TextColor, textColor)).Find("div");

        Assert.Contains(expected, align.ClassList);
    }

    [Theory]
    [InlineData(HeightSize.Small, "small-height")]
    [InlineData(HeightSize.Medium, "medium-height")]
    [InlineData(HeightSize.Large, "large-height")]
    public void HeightAddsItsClass(HeightSize height, string expected)
    {
        var align = RenderAlign(a => a.Add(x => x.Height, height)).Find("div");

        Assert.Contains(expected, align.ClassList);
    }

    [Fact]
    public void DefaultsAddNeitherClass()
    {
        var align = RenderAlign().Find("div");

        Assert.DoesNotContain("black-text", align.ClassList);
        Assert.DoesNotContain("white-text", align.ClassList);
        Assert.DoesNotContain("small-height", align.ClassList);
        Assert.DoesNotContain("medium-height", align.ClassList);
        Assert.DoesNotContain("large-height", align.ClassList);
    }

    [Fact]
    public void TheCallersClassStaysBesideEverythingTheComponentAdds()
    {
        var align = RenderAlign(a => a
                .Add(x => x.Vertical, VerticalPosition.Middle)
                .Add(x => x.Horizontal, HorizontalPosition.Center)
                .Add(x => x.TextColor, TextColor.Black)
                .Add(x => x.Height, HeightSize.Medium)
                .AddUnmatched("class", "border"))
            .Find("div");

        Assert.Contains("middle-align", align.ClassList);
        Assert.Contains("center-align", align.ClassList);
        Assert.Contains("black-text", align.ClassList);
        Assert.Contains("medium-height", align.ClassList);
        Assert.Contains("border", align.ClassList);
    }
}
