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
/// The size helper the thirteen components take from <c>IHaveSize</c>: the parameter the generator
/// writes, every class it adds, the caller's <c>class</c> beside it, and one copy after a second
/// render. <c>Size.Medium</c> adds nothing, so a component that asks for no size renders the markup it
/// always has, and <c>Slider</c> keeps its <c>Tiny</c> default.
/// </summary>
public sealed class SizeTests : BunitContext
{
    private static readonly RenderFragment Text = builder => builder.AddContent(0, "Text");

    // `FieldIdentifier` reads the expression's member, so the value has to be a member, not a literal.
    private readonly string _text = "text";
    private readonly DateTime _date = DateTime.Today;
    private readonly int _number = 7;

    private static readonly (Size Value, string Class)[] Values =
    [
        (Size.Tiny, "tiny"),
        (Size.Small, "small"),
        (Size.Large, "large"),
        (Size.Extra, "extra"),
    ];

    [Fact]
    public void ButtonTakesTheSizeHelper() =>
        AssertSize<Button>(
            "button",
            builder => builder.Add(x => x.ChildContent, Text),
            (builder, size) => builder.Add(x => x.Size, size));

    [Fact]
    public void ChipTakesTheSizeHelper() =>
        AssertSize<Chip>(
            "button",
            builder => builder.Add(x => x.ChildContent, Text),
            (builder, size) => builder.Add(x => x.Size, size));

    [Fact]
    public void IconTakesTheSizeHelper() =>
        AssertSize<Icon>(
            "i",
            builder => { },
            (builder, size) => builder.Add(x => x.Size, size));

    [Fact]
    public void MenuTakesTheSizeHelper() =>
        AssertSize<Menu>(
            "button",
            builder => builder
                .Add(x => x.ChildContent, Text)
                .Add(x => x.MenuItems, new List<MenuItem>()),
            (builder, size) => builder.Add(x => x.Size, size));

    [Fact]
    public void ColorFieldTakesTheSizeHelper() =>
        AssertSize<ColorField>(
            "div",
            builder => builder
                .Add(x => x.Value, _text)
                .Add(x => x.ValueExpression, (Expression<Func<string>>)(() => _text)),
            (builder, size) => builder.Add(x => x.Size, size));

    [Fact]
    public void DateFieldTakesTheSizeHelper() =>
        AssertSize<DateField<DateTime>>(
            "div",
            builder => builder
                .Add(x => x.Value, _date)
                .Add(x => x.ValueExpression, (Expression<Func<DateTime>>)(() => _date)),
            (builder, size) => builder.Add(x => x.Size, size));

    [Fact]
    public void FileFieldTakesTheSizeHelper() =>
        AssertSize<FileField>(
            "div",
            builder => { },
            (builder, size) => builder.Add(x => x.Size, size));

    [Fact]
    public void NumberFieldTakesTheSizeHelper() =>
        AssertSize<NumberField<int>>(
            "div",
            builder => builder
                .Add(x => x.Value, _number)
                .Add(x => x.ValueExpression, (Expression<Func<int>>)(() => _number)),
            (builder, size) => builder.Add(x => x.Size, size));

    [Fact]
    public void SearchFieldTakesTheSizeHelper() =>
        AssertSize<SearchField<string>>(
            "div",
            builder => builder
                .Add(x => x.ItemTemplate, item => fragment => fragment.AddContent(0, item))
                .Add(x => x.SearchItems, (_, _) => Task.FromResult<IReadOnlyCollection<string>>([])),
            (builder, size) => builder.Add(x => x.Size, size));

    [Fact]
    public void SelectFieldTakesTheSizeHelper() =>
        AssertSize<SelectField<string>>(
            "div",
            builder => builder
                .Add(x => x.Value, _text)
                .Add(x => x.ValueExpression, (Expression<Func<string>>)(() => _text)),
            (builder, size) => builder.Add(x => x.Size, size));

    [Fact]
    public void SliderTakesTheSizeHelper() =>
        AssertSize<Slider<int>>(
            "label",
            builder => builder
                .Add(x => x.Value, _number)
                .Add(x => x.ValueExpression, (Expression<Func<int>>)(() => _number))
                .Add(x => x.Step, 1)
                .Add(x => x.Min, 0)
                .Add(x => x.Max, 10),
            (builder, size) => builder.Add(x => x.Size, size),
            defaultClass: "tiny");

    [Fact]
    public void SliderMediumAddsTheMediumClass()
    {
        var slider = Render<Slider<int>>(builder => builder
            .Add(x => x.Value, _number)
            .Add(x => x.ValueExpression, (Expression<Func<int>>)(() => _number))
            .Add(x => x.Step, 1)
            .Add(x => x.Min, 0)
            .Add(x => x.Max, 10)
            .Add(x => x.Size, Size.Medium))
            .Find("label");

        Assert.Contains("medium", slider.ClassList);
    }

    [Fact]
    public void TextAreaTakesTheSizeHelper() =>
        AssertSize<TextArea>(
            "div",
            builder => builder
                .Add(x => x.Value, _text)
                .Add(x => x.ValueExpression, (Expression<Func<string>>)(() => _text)),
            (builder, size) => builder.Add(x => x.Size, size));

    [Fact]
    public void TextFieldTakesTheSizeHelper() =>
        AssertSize<TextField>(
            "div",
            builder => builder
                .Add(x => x.Value, _text)
                .Add(x => x.ValueExpression, (Expression<Func<string>>)(() => _text)),
            (builder, size) => builder.Add(x => x.Size, size));

    private void AssertSize<TComponent>(
        string selector,
        Action<ComponentParameterCollectionBuilder<TComponent>> seed,
        Action<ComponentParameterCollectionBuilder<TComponent>, Size> setSize,
        string? defaultClass = null)
        where TComponent : IComponent
    {
        foreach (var (value, className) in Values)
        {
            var element = Render<TComponent>(builder =>
                {
                    seed(builder);
                    setSize(builder, value);
                })
                .Find(selector);

            Assert.Contains(className, element.ClassList);
        }

        var medium = Render<TComponent>(builder =>
            {
                seed(builder);
                setSize(builder, Size.Medium);
            })
            .Find(selector);

        Assert.All(Values, entry => Assert.DoesNotContain(entry.Class, medium.ClassList));

        var plain = Render<TComponent>(seed).Find(selector);

        Assert.All(
            Values.Where(entry => entry.Class != defaultClass),
            entry => Assert.DoesNotContain(entry.Class, plain.ClassList));

        if (defaultClass is not null)
        {
            Assert.Contains(defaultClass, plain.ClassList);
        }

        var withCallerClass = Render<TComponent>(builder =>
            {
                seed(builder);
                setSize(builder, Size.Large);
                builder.AddUnmatched("class", "border");
            })
            .Find(selector);

        Assert.Contains("border", withCallerClass.ClassList);
        Assert.Contains("large", withCallerClass.ClassList);

        var cut = Render<TComponent>(builder =>
        {
            seed(builder);
            setSize(builder, Size.Large);
        });

        cut.Render();

        Assert.Single(cut.Find(selector).ClassList, className => className == "large");
    }
}
