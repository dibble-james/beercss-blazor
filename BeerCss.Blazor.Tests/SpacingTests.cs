namespace BeerCss.Blazor.Tests;

using System.Linq.Expressions;
using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The spacing helper the five components take from <c>IHaveSpacing</c>: the parameter on each
/// component, every class it adds, the caller's <c>class</c> beside it, and one copy after a second
/// render. Each keeps the default it already had, so a component that asks for no spacing renders
/// the classes it always has: <c>List</c> and <c>Spacer</c> keep <c>Space.None</c>, <c>Grid</c> and
/// <c>Table</c> keep <c>Space.Small</c>, and <c>Navigation</c> keeps <c>Space.Default</c>, which adds
/// no class.
/// </summary>
public sealed class SpacingTests : BunitContext
{
    private sealed record Row(int Index, string Col1);

    private static readonly RenderFragment Text = builder => builder.AddContent(0, "Text");

    private static readonly RenderFragment<Row> Template =
        row => builder => builder.AddContent(0, row.Col1);

    private static readonly (Space Value, string Class)[] Values =
    [
        (Space.Small, "space"),
        (Space.None, "no-space"),
        (Space.Medium, "medium-space"),
        (Space.Large, "large-space"),
    ];

    public SpacingTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    /// <summary>
    /// The whole enum, once each: the five components take every spacing value except
    /// <see cref="Space.Default"/>, which adds no class and is checked on each component. A new
    /// value fails here until it is in <see cref="Values"/>.
    /// </summary>
    [Fact]
    public void EverySpaceValueIsCovered() =>
        Assert.Equal(
            Enum.GetValues<Space>().Where(value => value != Space.Default),
            Values.Select(entry => entry.Value));

    [Fact]
    public void SpacerTakesTheSpacingHelper() =>
        AssertSpacing<Spacer>(
            "div",
            builder => { },
            (builder, space) => builder.Add(x => x.Spacing, space),
            defaultClass: "no-space");

    [Fact]
    public void ListTakesTheSpacingHelper() =>
        AssertSpacing<List>(
            "ul",
            builder => builder.Add(x => x.ChildContent, Text),
            (builder, space) => builder.Add(x => x.Spacing, space),
            defaultClass: "no-space");

    [Fact]
    public void TableTakesTheSpacingHelper() =>
        AssertSpacing<Table<Row>>(
            "table",
            builder => builder
                .Add(x => x.Rows, new List<Row> { new(1, "Cell") })
                .Add(x => x.ItemTemplate, Template)
                .Add(x => x.KeyExpression, (Expression<Func<Row, object>>)(row => row.Index))
                .Add(x => x.VisibleItems, 10),
            (builder, space) => builder.Add(x => x.Spacing, space),
            defaultClass: "space");

    [Fact]
    public void GridTakesTheSpacingHelper() =>
        AssertSpacing<Grid>(
            "div",
            builder => builder.Add(x => x.ChildContent, Text),
            (builder, space) => builder.Add(x => x.Spacing, space),
            defaultClass: "space");

    [Fact]
    public void NavigationTakesTheSpacingHelper() =>
        AssertSpacing<Navigation>(
            "nav",
            builder => builder.Add(x => x.ChildContent, Text),
            (builder, space) => builder.Add(x => x.Spacing, space),
            defaultClass: null);

    private void AssertSpacing<TComponent>(
        string selector,
        Action<ComponentParameterCollectionBuilder<TComponent>> seed,
        Action<ComponentParameterCollectionBuilder<TComponent>, Space> setSpacing,
        string? defaultClass)
        where TComponent : IComponent
    {
        foreach (var (value, className) in Values)
        {
            var element = Render<TComponent>(builder =>
                {
                    seed(builder);
                    setSpacing(builder, value);
                })
                .Find(selector);

            Assert.Contains(className, element.ClassList);
        }

        var plain = Render<TComponent>(seed).Find(selector);

        if (defaultClass is null)
        {
            Assert.All(Values, entry => Assert.DoesNotContain(entry.Class, plain.ClassList));
        }
        else
        {
            Assert.All(
                Values.Where(entry => entry.Class != defaultClass),
                entry => Assert.DoesNotContain(entry.Class, plain.ClassList));
            Assert.Contains(defaultClass, plain.ClassList);
        }

        var withDefault = Render<TComponent>(builder =>
        {
            seed(builder);
            setSpacing(builder, Space.Default);
        }).Find(selector);

        Assert.All(Values, entry => Assert.DoesNotContain(entry.Class, withDefault.ClassList));

        var withCallerClass = Render<TComponent>(builder =>
            {
                seed(builder);
                setSpacing(builder, Space.Large);
                builder.AddUnmatched("class", "border");
            })
            .Find(selector);

        Assert.Contains("border", withCallerClass.ClassList);
        Assert.Contains("large-space", withCallerClass.ClassList);

        var cut = Render<TComponent>(builder =>
        {
            seed(builder);
            setSpacing(builder, Space.Large);
        });

        cut.Render();

        Assert.Single(cut.Find(selector).ClassList, className => className == "large-space");
    }
}
