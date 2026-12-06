namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The classes on the <c>div.row</c>: <c>Wrap</c> behaves as it does on <see cref="Navigation"/>,
/// and <c>row</c> stays whichever way it is set.
/// </summary>
public sealed class RowTests : BunitContext
{
    private static readonly RenderFragment Item = builder => builder.AddContent(0, "min");

    private IRenderedComponent<Row> RenderRow(
        Action<ComponentParameterCollectionBuilder<Row>>? extra = null) =>
        Render<Row>(row =>
        {
            row.Add(x => x.ChildContent, Item);
            extra?.Invoke(row);
        });

    [Fact]
    public void WrapAddsTheClassToTheRow()
    {
        var row = RenderRow(r => r.Add(x => x.Wrap, true)).Find("div.row");

        Assert.Contains("wrap", row.ClassList);
    }

    [Fact]
    public void TheRowCarriesRowAndNoWrapByDefault()
    {
        var row = RenderRow().Find("div.row");

        Assert.Single(row.ClassList);
        Assert.DoesNotContain("wrap", row.ClassList);
    }

    [Fact]
    public void WrapSitsBesideTheAlignmentAndTheCallersClass()
    {
        var row = RenderRow(r => r
                .Add(x => x.Wrap, true)
                .Add(x => x.Align, HorizontalPosition.Right)
                .AddUnmatched("class", "no-margin"))
            .Find("div.row");

        Assert.Contains("wrap", row.ClassList);
        Assert.Contains("right-align", row.ClassList);
        Assert.Contains("no-margin", row.ClassList);
    }
}
