namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Xunit;

/// <summary>
/// The classes on <see cref="Badge"/>: the theme and border colours, the text colour, the
/// positions, the corner rounding and the default markup a badge with none of them keeps.
/// </summary>
public sealed class BadgeTests : BunitContext
{
    [Theory]
    [InlineData(Color.Primary, "primary")]
    [InlineData(Color.Secondary, "secondary")]
    [InlineData(Color.Tertiary, "tertiary")]
    [InlineData(Color.Error, "error")]
    public void BadgeTakesTheThemeColours(Color color, string expected)
    {
        var badge = Render<Badge>(x => x.Add(p => p.Color, color)).Find(".badge");

        Assert.Contains(expected, badge.ClassList);
    }

    [Theory]
    [InlineData(Color.PrimaryBorder, "primary-border")]
    [InlineData(Color.SecondaryBorder, "secondary-border")]
    [InlineData(Color.TertiaryBorder, "tertiary-border")]
    [InlineData(Color.ErrorBorder, "error-border")]
    public void BadgeTakesABorderColour(Color color, string expected)
    {
        var badge = Render<Badge>(x => x.Add(p => p.Color, color)).Find(".badge");

        Assert.Contains(expected, badge.ClassList);
    }

    [Fact]
    public void BadgeTakesATextColour()
    {
        var badge = Render<Badge>(x => x.Add(p => p.TextColor, TextColor.White)).Find(".badge");

        Assert.Contains("white-text", badge.ClassList);
    }

    [Theory]
    [InlineData(BadgePosition.Default, "")]
    [InlineData(BadgePosition.Top, "top")]
    [InlineData(BadgePosition.Bottom, "bottom")]
    [InlineData(BadgePosition.Left, "left")]
    [InlineData(BadgePosition.Right, "right")]
    [InlineData(BadgePosition.TopLeft, "top left")]
    [InlineData(BadgePosition.TopRight, "top right")]
    [InlineData(BadgePosition.BottomLeft, "bottom left")]
    [InlineData(BadgePosition.BottomRight, "bottom right")]
    public void PositionAddsItsClasses(BadgePosition position, string expected)
    {
        var badge = Render<Badge>(x => x.Add(p => p.Position, position)).Find(".badge");

        Assert.Equal(string.IsNullOrEmpty(expected) ? "badge" : $"badge {expected}", badge.GetAttribute("class"));
    }

    [Fact]
    public void ADefaultBadgeKeepsItsMarkup()
    {
        var badge = Render<Badge>(x => x.AddChildContent("1")).Find(".badge");

        Assert.Equal("badge top", badge.GetAttribute("class"));
    }

    [Fact]
    public void ABorderBadgeTakesItsBorderAndTextColoursAndRounding()
    {
        var badge = Render<Badge>(x => x
                .Add(p => p.Border, true)
                .Add(p => p.Rounding, Rounding.NoRound)
                .Add(p => p.Color, Color.PrimaryBorder)
                .Add(p => p.TextColor, TextColor.Primary))
            .Find(".badge");

        Assert.Contains("border", badge.ClassList);
        Assert.Contains("no-round", badge.ClassList);
        Assert.Contains("primary-border", badge.ClassList);
        Assert.Contains("primary-text", badge.ClassList);
    }
}
