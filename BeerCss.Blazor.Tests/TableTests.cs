namespace BeerCss.Blazor.Tests;

using System.Linq.Expressions;
using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// A caller's <c>class</c> merges with the classes <see cref="Table{TRow}"/> adds itself. The merge
/// happens in <c>CssClass</c>, so these tests fail only when the markup lets the caller's raw
/// <c>class</c> replace the whole attribute. <c>Scroll</c> renders a second table inside a
/// <c>div.scroll</c>, so both are covered.
/// </summary>
public sealed class TableTests : BunitContext
{
    private sealed record Row(int Index, string Col1);

    private static readonly RenderFragment<Row> Template =
        row => builder => builder.AddContent(0, row.Col1);

    public TableTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void ACallersClassStaysBesideTheTablesOwn()
    {
        var table = RenderTable(scroll: false).Find("table");

        Assert.Contains("stripes", table.ClassList);
        Assert.Contains("card", table.ClassList);
    }

    [Fact]
    public void ACallersClassStaysBesideTheScrollingTablesOwn()
    {
        var table = RenderTable(scroll: true).Find("div.scroll table");

        Assert.Contains("stripes", table.ClassList);
        Assert.Contains("card", table.ClassList);
    }

    [Fact]
    public void MinMarksTheTable()
    {
        // The cells belong to the caller's fragments, so the class stays on the table and the
        // component's stylesheet gives the first column the rule BeerCSS puts on the cells.
        var table = RenderTable(scroll: false, min: true).Find("table");

        Assert.Contains("min", table.ClassList);
    }

    [Theory]
    [InlineData(HorizontalPosition.Left, null)]
    [InlineData(HorizontalPosition.Center, "center-align")]
    [InlineData(HorizontalPosition.Right, "right-align")]
    public void AlignAddsTheTextsPosition(HorizontalPosition align, string? expected)
    {
        var table = RenderTable(scroll: false, align: align).Find("table");

        if (expected is null)
        {
            Assert.DoesNotContain("center-align", table.ClassList);
            Assert.DoesNotContain("right-align", table.ClassList);
        }
        else
        {
            Assert.Contains(expected, table.ClassList);
        }
    }

    [Fact]
    public void FixedHoldsTheColumns()
    {
        var table = RenderTable(scroll: false, fixedColumns: true).Find("table");

        Assert.Contains("fixed", table.ClassList);
    }

    private IRenderedComponent<Table<Row>> RenderTable(
        bool scroll,
        bool min = false,
        bool fixedColumns = false,
        HorizontalPosition align = HorizontalPosition.Left)
    {
        return Render<Table<Row>>(table => table
            .Add(x => x.Rows, new List<Row> { new(1, "Cell") })
            .Add(x => x.ItemTemplate, Template)
            .Add(x => x.KeyExpression, (Expression<Func<Row, object>>)(row => row.Index))
            .Add(x => x.Stripes, true)
            .Add(x => x.Min, min)
            .Add(x => x.Fixed, fixedColumns)
            .Add(x => x.Align, align)
            .Add(x => x.Scroll, scroll)
            .Add(x => x.VisibleItems, 10)
            .AddUnmatched("class", "card"));
    }
}
