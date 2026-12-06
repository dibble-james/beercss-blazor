namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Components;
using Xunit;

/// <summary>
/// The cell <see cref="Grid"/> was missing: each breakpoint's span becomes the class BeerCSS reads for
/// that breakpoint, and a breakpoint left unset renders no class at all.
/// </summary>
public sealed class ColumnTests : BunitContext
{
    [Fact]
    public void RendersTheSpanForEachBreakpoint()
    {
        var column = Render<Column>(parameters => parameters
            .Add(x => x.Small, 12)
            .Add(x => x.Medium, 6)
            .Add(x => x.Large, 3));

        var cell = column.Find("div");

        Assert.Equal(3, cell.ClassList.Count);
        Assert.Contains("s12", cell.ClassList);
        Assert.Contains("m6", cell.ClassList);
        Assert.Contains("l3", cell.ClassList);
    }

    [Fact]
    public void LeavesOutTheBreakpointsWithoutASpan()
    {
        var column = Render<Column>(parameters => parameters.Add(x => x.Small, 12));

        var cell = column.Find("div");

        Assert.Single(cell.ClassList);
        Assert.Contains("s12", cell.ClassList);
    }

    [Fact]
    public void KeepsTheCallersClass()
    {
        var column = Render<Column>(parameters => parameters
            .Add(x => x.Small, 4)
            .AddUnmatched("class", "fill"));

        var cell = column.Find("div");

        Assert.Equal(2, cell.ClassList.Count);
        Assert.Contains("s4", cell.ClassList);
        Assert.Contains("fill", cell.ClassList);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void RefusesASpanOutsideTheTwelveColumns(int span)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            Render<Column>(parameters => parameters.Add(x => x.Small, span)));

        Assert.Equal("Small", exception.ParamName);
    }
}
