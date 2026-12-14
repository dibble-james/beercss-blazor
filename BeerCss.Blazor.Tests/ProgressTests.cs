namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Xunit;

/// <summary>
/// The colour and the width helpers a progress bar takes: a palette hue painted as text, and
/// <c>Max</c> to stretch the bar across its container.
/// </summary>
public sealed class ProgressTests : BunitContext
{
    [Fact]
    public void ProgressTakesAPaletteHueAsATextColour()
    {
        var progress = Render<Progress>(x => x.Add(p => p.TextColor, TextColor.Orange)).Find("progress");

        Assert.Contains("orange-text", progress.ClassList);
    }

    [Fact]
    public void ProgressMaxStretchesTheBar()
    {
        var progress = Render<Progress>(x => x.Add(p => p.Max, true)).Find("progress");

        Assert.Contains("max", progress.ClassList);
    }
}
