namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Xunit;

/// <summary>
/// The colours a badge takes from the theme, and the markup a badge with none of them keeps.
/// </summary>
public sealed class BadgeTests : BunitContext
{
    [Fact]
    public void BadgeTakesTheThemeColours()
    {
        var badge = Render<Badge>(x => x.Add(p => p.Color, Color.Primary)).Find(".badge");

        Assert.Contains("primary", badge.ClassList);
    }

    [Fact]
    public void BadgeTakesATextColour()
    {
        var badge = Render<Badge>(x => x.Add(p => p.TextColor, TextColor.White)).Find(".badge");

        Assert.Contains("white-text", badge.ClassList);
    }

    [Fact]
    public void ADefaultBadgeKeepsItsMarkup()
    {
        var badge = Render<Badge>(x => x.AddChildContent("1")).Find(".badge");

        Assert.Equal("badge top", badge.GetAttribute("class"));
    }
}
