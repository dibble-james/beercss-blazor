namespace BeerCss.Blazor.Tests;

using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Xunit;

/// <summary>
/// The root <see cref="Beer"/> component and the theme CSS it writes: the explicit light and dark
/// modes keep their class and palette, and <see cref="BeerMode.System"/> follows
/// <c>prefers-color-scheme</c> with both palettes in the page head.
/// </summary>
public sealed class BeerTests : BunitContext
{
    public BeerTests()
    {
        // HeadOutlet asks the browser for an existing page title after its first render.
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    private sealed class BeerPage : ComponentBase
    {
        [Parameter]
        public BeerMode Mode { get; set; } = BeerMode.Light;

        [Parameter]
        public BeerTheme Theme { get; set; } = BeerTheme.Light;

        [Parameter]
        public BeerTheme? DarkTheme { get; set; }

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent<HeadOutlet>(0);
            builder.CloseComponent();

            builder.OpenComponent<Beer>(1);
            builder.AddAttribute(2, nameof(Beer.AutoLoad), false);
            builder.AddAttribute(3, nameof(Beer.Mode), Mode);
            builder.AddAttribute(4, nameof(Beer.Theme), Theme);
            builder.AddAttribute(5, nameof(Beer.DarkTheme), DarkTheme);
            builder.AddAttribute(6, nameof(Beer.ChildContent), (RenderFragment)(child => child.AddMarkupContent(0, "<p>content</p>")));
            builder.CloseComponent();
        }
    }

    private static string HeadCss(IRenderedComponent<BeerPage> page) =>
        string.Join("\n", page.FindAll("style").Select(style => style.TextContent));

    [Fact]
    public void LightModeKeepsTheLightClassAndPalette()
    {
        var page = Render<BeerPage>();
        var root = page.Find("div.beer");
        var css = HeadCss(page);

        Assert.Equal(["beer", "light"], root.ClassList);
        Assert.Contains(".beer.light {", css);
        Assert.Contains("--primary: #6750a4;", css);
        Assert.Contains("color-scheme: light;", css);
        Assert.DoesNotContain("prefers-color-scheme", css);
    }

    [Fact]
    public void DarkModeKeepsTheDarkClassAndSuppliedPalette()
    {
        var page = Render<BeerPage>(parameters => parameters
            .Add(page => page.Mode, BeerMode.Dark)
            .Add(page => page.Theme, BeerTheme.Light)
            .Add(page => page.DarkTheme, BeerTheme.Dark));
        var root = page.Find("div.beer");
        var css = HeadCss(page);

        Assert.Equal(["beer", "dark"], root.ClassList);
        Assert.Contains(".beer.dark {", css);
        Assert.Contains("--primary: #cfbcff;", css);
        Assert.Contains("color-scheme: dark;", css);
        Assert.DoesNotContain("prefers-color-scheme", css);
    }

    [Fact]
    public void SystemModeRendersTheSystemClassAndBothPalettes()
    {
        var page = Render<BeerPage>(parameters => parameters
            .Add(page => page.Mode, BeerMode.System)
            .Add(page => page.Theme, BeerTheme.Dark)
            .Add(page => page.DarkTheme, BeerTheme.Light));
        var root = page.Find("div.beer");
        var css = HeadCss(page);
        var media = css.IndexOf("@media (prefers-color-scheme: dark)", StringComparison.Ordinal);
        var beforeMedia = css[..media];
        var inMedia = css[media..];

        Assert.Equal(["beer", "system"], root.ClassList);
        Assert.True(media >= 0);

        Assert.Contains(":root {", beforeMedia);
        Assert.Contains(".beer.system {", beforeMedia);
        Assert.Contains("color-scheme: light dark;", beforeMedia);
        Assert.Contains("background-color: var(--surface);", beforeMedia);
        Assert.Contains("--primary: #cfbcff;", beforeMedia);
        Assert.DoesNotContain("--primary: #6750a4;", beforeMedia);

        Assert.Contains(":root {", inMedia);
        Assert.Contains(".beer.system {", inMedia);
        Assert.Contains("color-scheme: dark;", inMedia);
        Assert.Contains("background-color: var(--surface);", inMedia);
        Assert.Contains("--image: url(data:image/png;base64,", inMedia);
        Assert.Contains("--primary: #6750a4;", inMedia);
        Assert.DoesNotContain("--primary: #cfbcff;", inMedia);

        Assert.Contains(".beer.system [class*=blur]", css);
        Assert.Contains("prefers-color-scheme: light", css);
    }

    [Fact]
    public void SystemModeFallsBackToTheBuiltInDarkPalette()
    {
        var page = Render<BeerPage>(parameters => parameters
            .Add(page => page.Mode, BeerMode.System)
            .Add(page => page.Theme, BeerTheme.Light));
        var css = HeadCss(page);
        var media = css.IndexOf("@media (prefers-color-scheme: dark)", StringComparison.Ordinal);

        Assert.True(media >= 0);
        Assert.DoesNotContain("--primary: #cfbcff;", css[..media]);
        Assert.Contains("--primary: #cfbcff;", css[media..]);
    }

    [Fact]
    public void GetSystemThemeWritesTheReceiversLightPaletteAndTheSuppliedDarkOne()
    {
        var css = BeerTheme.Dark.GetTheme(BeerMode.System, BeerTheme.Light);
        var media = css.IndexOf("@media (prefers-color-scheme: dark)", StringComparison.Ordinal);

        Assert.True(media >= 0);
        Assert.Contains("--primary: #cfbcff;", css[..media]);
        Assert.DoesNotContain("--primary: #6750a4;", css[..media]);
        Assert.Contains("--primary: #6750a4;", css[media..]);
        Assert.DoesNotContain("--primary: #cfbcff;", css[media..]);
    }

    [Fact]
    public void GetSystemThemeFallsBackToTheBuiltInDarkPalette()
    {
        var css = BeerTheme.Light.GetTheme(BeerMode.System);
        var media = css.IndexOf("@media (prefers-color-scheme: dark)", StringComparison.Ordinal);

        Assert.True(media >= 0);
        Assert.Contains("--primary: #6750a4;", css[..media]);
        Assert.Contains("--primary: #cfbcff;", css[media..]);
    }

    [Fact]
    public void GetThemeWithoutASystemModeWritesNoMediaQuery()
    {
        var light = BeerTheme.Light.GetTheme();
        var dark = BeerTheme.Dark.GetTheme(BeerMode.Dark);

        Assert.Contains(".beer.light {", light);
        Assert.Contains("color-scheme: light;", light);
        Assert.DoesNotContain("prefers-color-scheme", light);

        Assert.Contains(".beer.dark {", dark);
        Assert.Contains("color-scheme: dark;", dark);
        Assert.DoesNotContain("prefers-color-scheme", dark);
    }
}
