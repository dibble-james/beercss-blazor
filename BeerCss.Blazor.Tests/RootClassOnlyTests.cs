namespace BeerCss.Blazor.Tests;

using System.Linq.Expressions;
using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components.Inputs;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The nine fields that take a helper family put their merged class on the element that carries
/// their own class, and keep it off the inner <c>input</c>: the caller's <c>class</c> and the
/// variant still reach the field, the input keeps every other attribute, and a second render does
/// not stack the classes.
/// </summary>
/// <remarks>
/// <c>Slider</c> puts its class on the <c>label</c>, where BeerCSS expects the slider's own class,
/// so its root selector is the label rather than the outer <c>div</c>. <c>SearchField</c> renders
/// plain inputs that receive no attributes at all, so its other attributes are not checked at the
/// input.
/// </remarks>
public sealed class RootClassOnlyTests : BunitContext
{
    private readonly string _text = "text";
    private readonly DateTime _date = DateTime.Today;
    private readonly int _number = 7;

    [Fact]
    public void ColorFieldKeepsItsMergedClassOffTheColourInput() =>
        AssertRootOnly<ColorField>(
            "div",
            builder => builder
                .Add(x => x.Value, _text)
                .Add(x => x.ValueExpression, (Expression<Func<string>>)(() => _text))
                .Add(x => x.Size, Size.Large)
                .AddUnmatched("class", "border")
                .AddUnmatched("title", "field"));

    [Fact]
    public void DateFieldKeepsItsMergedClassOffTheDateInput() =>
        AssertRootOnly<DateField<DateTime>>(
            "div",
            builder => builder
                .Add(x => x.Value, _date)
                .Add(x => x.ValueExpression, (Expression<Func<DateTime>>)(() => _date))
                .Add(x => x.Size, Size.Large)
                .AddUnmatched("class", "border")
                .AddUnmatched("title", "field"));

    [Fact]
    public void FileFieldKeepsItsMergedClassOffTheFileInput() =>
        AssertRootOnly<FileField>(
            "div",
            builder => builder
                .Add(x => x.Size, Size.Large)
                .AddUnmatched("class", "border")
                .AddUnmatched("title", "field"));

    [Fact]
    public void NumberFieldKeepsItsMergedClassOffTheNumberInput() =>
        AssertRootOnly<NumberField<int>>(
            "div",
            builder => builder
                .Add(x => x.Value, _number)
                .Add(x => x.ValueExpression, (Expression<Func<int>>)(() => _number))
                .Add(x => x.Size, Size.Large)
                .AddUnmatched("class", "border")
                .AddUnmatched("title", "field"));

    [Fact]
    public void SearchFieldKeepsItsMergedClassOffTheSearchInput() =>
        AssertRootOnly<SearchField<string>>(
            "div",
            builder => builder
                .Add(x => x.ItemTemplate, item => fragment => fragment.AddContent(0, item))
                .Add(x => x.SearchItems, (_, _) => Task.FromResult<IReadOnlyCollection<string>>([]))
                .Add(x => x.Size, Size.Large)
                .AddUnmatched("class", "border"),
            attributesReachInput: false);

    [Fact]
    public void SelectFieldKeepsItsMergedClassOffTheSelect() =>
        AssertRootOnly<SelectField<string>>(
            "div",
            builder => builder
                .Add(x => x.Value, _text)
                .Add(x => x.ValueExpression, (Expression<Func<string>>)(() => _text))
                .Add(x => x.Size, Size.Large)
                .AddUnmatched("class", "border")
                .AddUnmatched("title", "field"));

    [Fact]
    public void SliderKeepsItsMergedClassOffTheRangeInput() =>
        AssertRootOnly<Slider<int>>(
            "label",
            builder => builder
                .Add(x => x.Value, _number)
                .Add(x => x.ValueExpression, (Expression<Func<int>>)(() => _number))
                .Add(x => x.Step, 1)
                .Add(x => x.Min, 0)
                .Add(x => x.Max, 10)
                .Add(x => x.Size, Size.Large)
                .AddUnmatched("class", "border")
                .AddUnmatched("title", "field"));

    [Fact]
    public void TextAreaKeepsItsMergedClassOffTheTextArea() =>
        AssertRootOnly<TextArea>(
            "div",
            builder => builder
                .Add(x => x.Value, _text)
                .Add(x => x.ValueExpression, (Expression<Func<string>>)(() => _text))
                .Add(x => x.Size, Size.Large)
                .AddUnmatched("class", "border")
                .AddUnmatched("title", "field"));

    [Fact]
    public void TextFieldKeepsItsMergedClassOffTheTextInput() =>
        AssertRootOnly<TextField>(
            "div",
            builder => builder
                .Add(x => x.Value, _text)
                .Add(x => x.ValueExpression, (Expression<Func<string>>)(() => _text))
                .Add(x => x.Size, Size.Large)
                .AddUnmatched("class", "border")
                .AddUnmatched("title", "field"));

    private void AssertRootOnly<TComponent>(
        string rootSelector,
        Action<ComponentParameterCollectionBuilder<TComponent>> parameters,
        bool attributesReachInput = true)
        where TComponent : IComponent
    {
        var cut = Render<TComponent>(parameters);

        var root = cut.Find(rootSelector);

        Assert.Contains("border", root.ClassList);
        Assert.Contains("large", root.ClassList);

        var inner = cut.FindAll("input, textarea, select");

        Assert.NotEmpty(inner);

        foreach (var element in inner)
        {
            Assert.DoesNotContain("border", element.ClassList);
            Assert.DoesNotContain("large", element.ClassList);
        }

        // Class is the only attribute the field filters: the rest still reach the input.
        if (attributesReachInput)
        {
            Assert.Contains(inner, element => element.GetAttribute("title") == "field");
        }

        cut.Render(parameters);

        root = cut.Find(rootSelector);

        Assert.Single(root.ClassList, name => name == "border");
        Assert.Single(root.ClassList, name => name == "large");
    }
}
