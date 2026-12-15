namespace BeerCss.Blazor.Tests;

using System.Linq.Expressions;
using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using BeerCss.Blazor.Components.Buttons;
using BeerCss.Blazor.Components.Inputs;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The corner-rounding helper the thirteen components take from <c>IHaveRounding</c>: the parameter
/// the generator writes, every class it adds, the caller's <c>class</c> beside it, and one copy after
/// a second render. <c>Rounding.Default</c> adds nothing, so a component that asks for no rounding
/// renders the markup it always has.
/// </summary>
public sealed class RoundingTests : BunitContext
{
    private static readonly RenderFragment Text = builder => builder.AddContent(0, "Text");

    // `FieldIdentifier` reads the expression's member, so the value has to be a member, not a literal.
    private readonly string _text = "text";
    private readonly DateTime _date = DateTime.Today;
    private readonly int _number = 7;

    private static readonly (Rounding Value, string[] Classes)[] Values =
    [
        (Rounding.Round, ["round"]),
        (Rounding.NoRound, ["no-round"]),
        (Rounding.LeftRound, ["left-round"]),
        (Rounding.RightRound, ["right-round"]),
        (Rounding.NoRoundLeft, ["no-round", "right-round"]),
        (Rounding.NoRoundRight, ["no-round", "left-round"]),
        (Rounding.SmallRound, ["small-round"]),
        (Rounding.LeftTopRound, ["left-round", "top-round"]),
        (Rounding.LeftBottomRound, ["left-round", "bottom-round"]),
        (Rounding.RightTopRound, ["right-round", "top-round"]),
        (Rounding.RightBottomRound, ["right-round", "bottom-round"]),
        (Rounding.TopRound, ["top-round"]),
        (Rounding.BottomRound, ["bottom-round"]),
    ];

    /// <summary>
    /// The whole enum, once each: the thirteen components take every value through one loop, so a
    /// value missing from <see cref="Values"/> would go untested on all of them. A new value fails
    /// here until it is in both lists.
    /// </summary>
    [Fact]
    public void EveryRoundingValueIsCovered() =>
        Assert.Equal(
            Enum.GetValues<Rounding>().Where(value => value != Rounding.Default),
            Values.Select(entry => entry.Value));

    [Fact]
    public void BadgeTakesTheRoundingHelper() =>
        AssertRounding<Badge>(
            ".badge",
            builder => builder.Add(x => x.ChildContent, Text),
            (builder, rounding) => builder.Add(x => x.Rounding, rounding));

    [Fact]
    public void ButtonTakesTheRoundingHelper() =>
        AssertRounding<Button>(
            "button",
            builder => builder.Add(x => x.ChildContent, Text),
            (builder, rounding) => builder.Add(x => x.Rounding, rounding));

    [Fact]
    public void CardTakesTheRoundingHelper() =>
        AssertRounding<Card>(
            "article",
            builder => builder.Add(x => x.Content, Text),
            (builder, rounding) => builder.Add(x => x.Rounding, rounding));

    [Fact]
    public void ChipTakesTheRoundingHelper() =>
        AssertRounding<Chip>(
            "button",
            builder => builder.Add(x => x.ChildContent, Text),
            (builder, rounding) => builder.Add(x => x.Rounding, rounding));

    [Fact]
    public void PositionTakesTheRoundingHelper() =>
        AssertRounding<Position>(
            "div",
            builder => builder.Add(x => x.ChildContent, Text),
            (builder, rounding) => builder.Add(x => x.Rounding, rounding));

    [Fact]
    public void ColorFieldTakesTheRoundingHelper() =>
        AssertRounding<ColorField>(
            "div",
            builder => builder
                .Add(x => x.Value, _text)
                .Add(x => x.ValueExpression, (Expression<Func<string>>)(() => _text)),
            (builder, rounding) => builder.Add(x => x.Rounding, rounding));

    [Fact]
    public void DateFieldTakesTheRoundingHelper() =>
        AssertRounding<DateField<DateTime>>(
            "div",
            builder => builder
                .Add(x => x.Value, _date)
                .Add(x => x.ValueExpression, (Expression<Func<DateTime>>)(() => _date)),
            (builder, rounding) => builder.Add(x => x.Rounding, rounding));

    [Fact]
    public void FileFieldTakesTheRoundingHelper() =>
        AssertRounding<FileField>(
            "div",
            builder => { },
            (builder, rounding) => builder.Add(x => x.Rounding, rounding));

    [Fact]
    public void NumberFieldTakesTheRoundingHelper() =>
        AssertRounding<NumberField<int>>(
            "div",
            builder => builder
                .Add(x => x.Value, _number)
                .Add(x => x.ValueExpression, (Expression<Func<int>>)(() => _number)),
            (builder, rounding) => builder.Add(x => x.Rounding, rounding));

    [Fact]
    public void SearchFieldTakesTheRoundingHelper() =>
        AssertRounding<SearchField<string>>(
            "div",
            builder => builder
                .Add(x => x.ItemTemplate, item => fragment => fragment.AddContent(0, item))
                .Add(x => x.SearchItems, (_, _) => Task.FromResult<IReadOnlyCollection<string>>([])),
            (builder, rounding) => builder.Add(x => x.Rounding, rounding),
            defaultsToRound: true);

    [Fact]
    public void SelectFieldTakesTheRoundingHelper() =>
        AssertRounding<SelectField<string>>(
            "div",
            builder => builder
                .Add(x => x.Value, _text)
                .Add(x => x.ValueExpression, (Expression<Func<string>>)(() => _text)),
            (builder, rounding) => builder.Add(x => x.Rounding, rounding));

    [Fact]
    public void TextAreaTakesTheRoundingHelper() =>
        AssertRounding<TextArea>(
            "div",
            builder => builder
                .Add(x => x.Value, _text)
                .Add(x => x.ValueExpression, (Expression<Func<string>>)(() => _text)),
            (builder, rounding) => builder.Add(x => x.Rounding, rounding));

    [Fact]
    public void TextFieldTakesTheRoundingHelper() =>
        AssertRounding<TextField>(
            "div",
            builder => builder
                .Add(x => x.Value, _text)
                .Add(x => x.ValueExpression, (Expression<Func<string>>)(() => _text)),
            (builder, rounding) => builder.Add(x => x.Rounding, rounding));

    private void AssertRounding<TComponent>(
        string selector,
        Action<ComponentParameterCollectionBuilder<TComponent>> seed,
        Action<ComponentParameterCollectionBuilder<TComponent>, Rounding> setRounding,
        bool defaultsToRound = false)
        where TComponent : IComponent
    {
        foreach (var (value, classes) in Values)
        {
            var element = Render<TComponent>(builder =>
                {
                    seed(builder);
                    setRounding(builder, value);
                })
                .Find(selector);

            Assert.All(classes, className => Assert.Contains(className, element.ClassList));
        }

        var plain = Render<TComponent>(seed).Find(selector);

        Assert.All(
            Values.SelectMany(entry => entry.Classes)
                .Where(className => !defaultsToRound || className != "round"),
            className => Assert.DoesNotContain(className, plain.ClassList));

        Assert.Equal(defaultsToRound, plain.ClassList.Contains("round"));

        var withCallerClass = Render<TComponent>(builder =>
            {
                seed(builder);
                setRounding(builder, Rounding.Round);
                builder.AddUnmatched("class", "border");
            })
            .Find(selector);

        Assert.Contains("border", withCallerClass.ClassList);
        Assert.Contains("round", withCallerClass.ClassList);

        var cut = Render<TComponent>(builder =>
        {
            seed(builder);
            setRounding(builder, Rounding.Round);
        });

        cut.Render();

        Assert.Single(cut.Find(selector).ClassList, className => className == "round");
    }
}
