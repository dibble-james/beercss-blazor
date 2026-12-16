namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The expansion markup, which the visual suite only ever shows closed: <c>Expansion</c> holds no
/// toggle state of its own. It renders native <c>&lt;details&gt;/&lt;summary&gt;</c> and lets the
/// browser open and close it, so what a test can pin is the shape the browser toggles and the
/// <c>open</c> attribute it arrives with.
/// </summary>
public sealed class ExpansionTests : BunitContext
{
    private static RenderFragment Text(string value) => builder => builder.AddContent(0, value);

    /// <summary>The story's title and content, with anything extra splatted onto the element.</summary>
    private IRenderedComponent<Expansion> RenderExpansion(
        Action<ComponentParameterCollectionBuilder<Expansion>>? extra = null) =>
        Render<Expansion>(expansion =>
        {
            expansion.Add(x => x.Title, Text("Click me"));
            expansion.Add(x => x.Content, Text("I was hidden, now you see me"));
            extra?.Invoke(expansion);
        });

    [Fact]
    public void RendersTheTitleAsSummaryAndTheContentBesideIt()
    {
        var cut = RenderExpansion();
        var details = cut.Find("details");

        // The summary is the handle the browser toggles; everything else is the region it hides.
        Assert.Equal("Click me", details.QuerySelector("summary")!.TextContent.Trim());
        Assert.Contains("I was hidden, now you see me", details.TextContent);
        Assert.DoesNotContain("I was hidden", details.QuerySelector("summary")!.TextContent);
    }

    [Fact]
    public void AddsNoWrapperAroundTheContent()
    {
        var details = RenderExpansion().Find("details");

        // BeerCSS styles the content by its place next to the summary, so the component must not
        // introduce an element of its own: one element child, the summary, and the rest is content.
        Assert.Single(details.Children);
        Assert.Equal("summary", details.Children[0].TagName.ToLowerInvariant());
    }

    [Fact]
    public void RenderIsClosedUntilOpenIsPassed()
    {
        Assert.False(RenderExpansion().Find("details").HasAttribute("open"));

        // With no parameter of its own to open it, `open` travels through the unmatched attributes,
        // which is also how a caller re-opens an expansion after a round trip.
        var open = RenderExpansion(expansion => expansion.AddUnmatched("open", true)).Find("details");

        Assert.True(open.HasAttribute("open"));
    }

    [Fact]
    public void BorderAddsItsClassToTheDetails()
    {
        var details = RenderExpansion(expansion => expansion.Add(x => x.Border, true)).Find("details");

        Assert.Contains("border", details.ClassList);
    }

    [Fact]
    public void ADefaultExpansionHasNoBorderClass()
    {
        var details = RenderExpansion().Find("details");

        Assert.DoesNotContain("border", details.ClassList);
    }

    [Fact]
    public void AdditionalAttributesLandOnTheDetails()
    {
        var details = RenderExpansion(expansion => expansion
            .AddUnmatched("class", "elevate")
            .AddUnmatched("data-test", "expansion"))
            .Find("details");

        // The caller's class is merged into the rendered one rather than replacing it.
        Assert.Contains("elevate", details.ClassList);
        Assert.Equal("expansion", details.GetAttribute("data-test"));
    }
}
