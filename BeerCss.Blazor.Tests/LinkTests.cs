namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The anchor <c>Link</c> renders: BeerCSS's <c>link</c> class on an <c>a</c>, so inline links in
/// body copy are styled by the stylesheet without a hand-written class.
/// </summary>
public sealed class LinkTests : BunitContext
{
    private static RenderFragment Text(string value) => builder => builder.AddContent(0, value);

    private IRenderedComponent<Link> RenderLink(
        Action<ComponentParameterCollectionBuilder<Link>>? extra = null) =>
        Render<Link>(link =>
        {
            link.Add(x => x.ChildContent, Text("Don't forget to star us on Github"));
            link.Add(x => x.Href, "https://github.com/beercss/beercss");
            extra?.Invoke(link);
        });

    [Fact]
    public void RendersAnAnchorCarryingTheLinkClass()
    {
        var anchor = RenderLink().Find("a");

        Assert.Contains("link", anchor.ClassList);
        Assert.Equal("https://github.com/beercss/beercss", anchor.GetAttribute("href"));
        Assert.Equal("Don't forget to star us on Github", anchor.TextContent.Trim());
    }

    [Fact]
    public void AnchorAttributesArePassedThrough()
    {
        var anchor = RenderLink(link => link
                .AddUnmatched("target", "_blank")
                .AddUnmatched("rel", "noopener")
                .AddUnmatched("aria-label", "BeerCSS on Github"))
            .Find("a");

        Assert.Equal("_blank", anchor.GetAttribute("target"));
        Assert.Equal("noopener", anchor.GetAttribute("rel"));
        Assert.Equal("BeerCSS on Github", anchor.GetAttribute("aria-label"));
    }

    [Fact]
    public void TheCallersClassSitsBesideLink()
    {
        var anchor = RenderLink(link => link.AddUnmatched("class", "small-text")).Find("a");

        // The caller's class is merged into the rendered one rather than replacing it.
        Assert.Contains("link", anchor.ClassList);
        Assert.Contains("small-text", anchor.ClassList);
    }

    [Fact]
    public void WithoutHrefTheAnchorCarriesNoDestination()
    {
        var anchor = Render<Link>(link => link.Add(x => x.ChildContent, Text("Nowhere"))).Find("a");

        Assert.False(anchor.HasAttribute("href"));
        Assert.Contains("link", anchor.ClassList);
    }
}
