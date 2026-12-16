namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

public sealed class TableCellTests : BunitContext
{
    private static readonly RenderFragment Content = builder => builder.AddContent(0, "Cell");

    [Fact]
    public void TableCellRendersTd()
    {
        var cell = Render<TableCell>(cell => cell.Add(x => x.ChildContent, Content)).Find("td");

        Assert.Equal("Cell", cell.TextContent);
    }

    [Fact]
    public void TableHeaderRendersTh()
    {
        var cell = Render<TableHeader>(cell => cell.Add(x => x.ChildContent, Content)).Find("th");

        Assert.Equal("Cell", cell.TextContent);
    }

    [Fact]
    public void MinAddsItsClassToTableCell()
    {
        var cell = Render<TableCell>(cell => cell
            .Add(x => x.ChildContent, Content)
            .Add(x => x.Min, true)).Find("td");

        Assert.Contains("min", cell.ClassList);
    }

    [Fact]
    public void MinAddsItsClassToTableHeader()
    {
        var cell = Render<TableHeader>(cell => cell
            .Add(x => x.ChildContent, Content)
            .Add(x => x.Min, true)).Find("th");

        Assert.Contains("min", cell.ClassList);
    }

    [Fact]
    public void DefaultAddsNoClassToTableCell()
    {
        var cell = Render<TableCell>(cell => cell.Add(x => x.ChildContent, Content)).Find("td");

        Assert.DoesNotContain("min", cell.ClassList);
    }

    [Fact]
    public void DefaultAddsNoClassToTableHeader()
    {
        var cell = Render<TableHeader>(cell => cell.Add(x => x.ChildContent, Content)).Find("th");

        Assert.DoesNotContain("min", cell.ClassList);
    }

    [Fact]
    public void TableCellMergesAdditionalAttributes()
    {
        var cell = Render<TableCell>(cell => cell
            .Add(x => x.ChildContent, Content)
            .Add(x => x.Min, true)
            .AddUnmatched("class", "card")
            .AddUnmatched("colspan", "2")).Find("td");

        Assert.Contains("min", cell.ClassList);
        Assert.Contains("card", cell.ClassList);
        Assert.Equal("2", cell.GetAttribute("colspan"));
    }

    [Fact]
    public void TableHeaderMergesAdditionalAttributes()
    {
        var cell = Render<TableHeader>(cell => cell
            .Add(x => x.ChildContent, Content)
            .Add(x => x.Min, true)
            .AddUnmatched("class", "card")
            .AddUnmatched("colspan", "3")).Find("th");

        Assert.Contains("min", cell.ClassList);
        Assert.Contains("card", cell.ClassList);
        Assert.Equal("3", cell.GetAttribute("colspan"));
    }
}
