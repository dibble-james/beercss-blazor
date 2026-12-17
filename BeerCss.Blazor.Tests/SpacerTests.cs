namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Xunit;

/// <summary>
/// <c>Spacer.Max</c>: BeerCSS's <c>max</c> stretches a flex spacer, while the default adds no
/// <c>max</c> class and leaves the spacing helper alone.
/// </summary>
public sealed class SpacerTests : BunitContext
{
    [Fact]
    public void MaxAddsItsClass()
    {
        var spacer = Render<Spacer>(s => s
                .Add(x => x.Max, true)
                .Add(x => x.Spacing, Space.Default))
            .Find("div");

        Assert.Equal("max", spacer.GetAttribute("class"));
    }

    [Fact]
    public void MaxIsOffByDefault()
    {
        var spacer = Render<Spacer>(s => s.Add(x => x.Spacing, Space.Default)).Find("div");

        Assert.Empty(spacer.ClassList);
    }

    [Fact]
    public void MaxCanWrapContent()
    {
        var spacer = Render<Spacer>(s => s
                .Add(x => x.Max, true)
                .Add(x => x.Spacing, Space.Default)
                .Add(x => x.ChildContent, builder => builder.AddContent(0, "Item")))
            .Find("div");

        Assert.Equal("max", spacer.GetAttribute("class"));
        Assert.Equal("Item", spacer.TextContent);
    }
}
