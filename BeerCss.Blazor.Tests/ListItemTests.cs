namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Xunit;

/// <summary>
/// The list item wrapper: the <c>li</c> the site gives <c>wave</c> and <c>round</c> in its
/// navigation drawer, without hand-written classes.
/// </summary>
public sealed class ListItemTests : BunitContext
{
    [Fact]
    public void ItRendersAListItemWithNoClassByDefault()
    {
        var item = Render<ListItem>(i => i.Add(x => x.ChildContent, "Item")).Find("li");

        Assert.Empty(item.ClassList);
        Assert.Equal("Item", item.TextContent);
    }

    [Fact]
    public void WaveAndRoundingAddTheirClasses()
    {
        var item = Render<ListItem>(i => i
                .Add(x => x.ChildContent, "Item")
                .Add(x => x.Wave, true)
                .Add(x => x.Rounding, Rounding.Round))
            .Find("li");

        Assert.Contains("wave", item.ClassList);
        Assert.Contains("round", item.ClassList);
    }

    [Fact]
    public void ActiveAddsTheStateClass()
    {
        var item = Render<ListItem>(i => i
                .Add(x => x.ChildContent, "Item")
                .Add(x => x.Active, true))
            .Find("li");

        Assert.Equal("active", item.GetAttribute("class"));
    }
}
