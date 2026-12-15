namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Xunit;

/// <summary>
/// The <c>img</c> element <see cref="Image"/> renders: BeerCSS's media classes, plus the width cap
/// the home page's logo needs and the module has no class for.
/// </summary>
public sealed class ImageTests : BunitContext
{
    private IRenderedComponent<Image> RenderImage(
        Action<ComponentParameterCollectionBuilder<Image>>? extra = null,
        string src = "favicon.png",
        string alt = "BeerCSS") =>
        Render<Image>(image =>
        {
            image.Add(x => x.Src, src);
            image.Add(x => x.Alt, alt);
            extra?.Invoke(image);
        });

    [Fact]
    public void RendersAnImageWithItsSourceAndAltText()
    {
        var img = RenderImage().Find("img");

        Assert.Equal("favicon.png", img.GetAttribute("src"));
        Assert.Equal("BeerCSS", img.GetAttribute("alt"));
    }

    [Fact]
    public void WithoutASourceOrAltTextNeitherAttributeIsWritten()
    {
        var img = Render<Image>().Find("img");

        Assert.False(img.HasAttribute("src"));
        Assert.False(img.HasAttribute("alt"));
        Assert.Empty(img.ClassList);
    }

    [Theory]
    [InlineData(Size.Tiny, "tiny")]
    [InlineData(Size.Small, "small")]
    [InlineData(Size.Medium, "medium")]
    [InlineData(Size.Large, "large")]
    [InlineData(Size.Extra, "extra")]
    public void EachSizeAddsItsOwnClass(Size size, string expected)
    {
        var img = RenderImage(image => image.Add(x => x.Size, size)).Find("img");

        Assert.Contains(expected, img.ClassList);
    }

    [Fact]
    public void AnUnsetSizeAddsNoSizeClass()
    {
        var img = RenderImage().Find("img");

        foreach (var sizeClass in new[] { "tiny", "small", "medium", "large", "extra" })
        {
            Assert.DoesNotContain(sizeClass, img.ClassList);
        }
    }

    [Fact]
    public void EachModifierAddsItsClass()
    {
        (string CssClass, Action<ComponentParameterCollectionBuilder<Image>> Set)[] modifiers =
        [
            ("responsive", image => image.Add(x => x.Responsive, true)),
            ("empty-state", image => image.Add(x => x.EmptyState, true)),
            ("round", image => image.Add(x => x.Round, true)),
            ("circle", image => image.Add(x => x.Circle, true)),
            ("square", image => image.Add(x => x.Square, true)),
            ("top-round", image => image.Add(x => x.TopRound, true)),
        ];

        foreach (var (cssClass, set) in modifiers)
        {
            var img = RenderImage(set).Find("img");

            Assert.Contains(cssClass, img.ClassList);
        }
    }

    [Fact]
    public void WithoutAModifierNoModifierClassIsWritten()
    {
        var img = RenderImage().Find("img");

        foreach (var cssClass in new[] { "responsive", "empty-state", "round", "circle", "square", "top-round" })
        {
            Assert.DoesNotContain(cssClass, img.ClassList);
        }
    }

    [Fact]
    public void MaxInlineSizeFitsTheImageToItsContainerWithoutChangingItsAspectRatio()
    {
        var img = RenderImage(image => image.Add(x => x.MaxInlineSize, "32rem")).Find("img");

        Assert.Equal("inline-size: 100%; max-inline-size: 32rem; block-size: auto", img.GetAttribute("style"));
    }

    [Fact]
    public void WithoutTheCapThereIsNoStyleAttribute()
    {
        var img = RenderImage().Find("img");

        Assert.False(img.HasAttribute("style"));
    }

    [Fact]
    public void TheCallersStyleSurvivesTheCap()
    {
        var img = RenderImage(image => image
                .Add(x => x.MaxInlineSize, "32rem")
                .AddUnmatched("style", "border-radius: 1rem;"))
            .Find("img");

        Assert.Equal("border-radius: 1rem; inline-size: 100%; max-inline-size: 32rem; block-size: auto",
            img.GetAttribute("style"));
    }

    [Fact]
    public void AttributesPassThrough()
    {
        var img = RenderImage(image => image
                .AddUnmatched("id", "logo")
                .AddUnmatched("loading", "lazy"))
            .Find("img");

        Assert.Equal("logo", img.GetAttribute("id"));
        Assert.Equal("lazy", img.GetAttribute("loading"));
    }

    [Fact]
    public void TheCallersClassSitsBesideTheSizeClass()
    {
        var img = RenderImage(image => image
                .Add(x => x.Size, Size.Large)
                .AddUnmatched("class", "active"))
            .Find("img");

        Assert.Contains("large", img.ClassList);
        Assert.Contains("active", img.ClassList);
    }
}
