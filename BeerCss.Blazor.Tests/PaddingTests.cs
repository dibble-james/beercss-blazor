namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// <c>Padding</c> has no helper family: BeerCSS's <c>.padding</c> is one class with a fixed 1rem, and
/// the stylesheet's size classes belong to the margin family. It now captures a caller's attributes,
/// so a <c>class</c> renders beside <c>padding</c> instead of being rejected.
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
}
