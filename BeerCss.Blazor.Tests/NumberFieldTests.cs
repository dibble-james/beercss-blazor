namespace BeerCss.Blazor.Tests;

using System.Linq.Expressions;
using Bunit;
using BeerCss.Blazor.Components.Inputs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Xunit;

/// <summary>
/// The number field: BeerCSS's <c>field</c> wrapper around Blazor's <c>InputNumber</c>. The tests
/// cover the flag classes, the markup order, the progress state, the validation message and the
/// value change.
/// </summary>
public sealed class NumberFieldTests : BunitContext
{
    private static readonly RenderFragment Prefix = Fragment("prefix");
    private static readonly RenderFragment Suffix = Fragment("suffix");
    private static readonly string[] FieldClasses = ["field", "fill", "border", "prefix", "suffix", "label"];
    private static readonly string[] FieldChildren = ["span", "input", "label", "output", "span"];

    private readonly int _number = 7;

    private sealed class Model
    {
        public int Quantity { get; set; } = 7;
    }

    private static RenderFragment Fragment(string text) => builder =>
    {
        builder.OpenElement(0, "span");
        builder.AddContent(1, text);
        builder.CloseElement();
    };

    private void AddValue(ComponentParameterCollectionBuilder<NumberField<int>> field)
    {
        field.Add(x => x.Value, _number);
        field.Add(x => x.ValueExpression, (Expression<Func<int>>)(() => _number));
    }

    private IRenderedComponent<NumberField<int>> RenderField(
        Action<ComponentParameterCollectionBuilder<NumberField<int>>>? extra = null) =>
        Render<NumberField<int>>(field =>
        {
            AddValue(field);
            extra?.Invoke(field);
        });

    [Fact]
    public void APlainFieldRendersOnlyTheNumberInput()
    {
        var cut = RenderField();
        var root = cut.Find("div");

        Assert.Equal(["field"], root.ClassList);

        var input = cut.Find("input");
        Assert.Equal("number", input.GetAttribute("type"));
        Assert.Equal("7", input.GetAttribute("value"));
        Assert.Equal(" ", input.GetAttribute("placeholder"));
        Assert.Single(root.Children);
        Assert.Empty(cut.FindAll("label"));
        Assert.Empty(cut.FindAll("output"));
    }

    [Fact]
    public void FlagsAddTheirClassesAndMarkupInOrder()
    {
        var cut = RenderField(field => field
            .Add(x => x.Fill, true)
            .Add(x => x.Border, true)
            .Add(x => x.Label, "Quantity")
            .Add(x => x.HelpText, "How many")
            .Add(x => x.Prefix, Prefix)
            .Add(x => x.Suffix, Suffix));

        var root = cut.Find("div");

        foreach (var className in FieldClasses)
        {
            Assert.Contains(className, root.ClassList);
        }

        Assert.Equal(
            FieldChildren,
            root.Children.Select(child => child.TagName.ToLowerInvariant()));
        Assert.Equal("Quantity", root.Children[2].TextContent.Trim());
        Assert.Equal("How many", root.Children[3].TextContent.Trim());
    }

    [Fact]
    public void InProgressShowsAProgressCircleInPlaceOfThePrefix()
    {
        var cut = RenderField(field => field
            .Add(x => x.Prefix, Prefix)
            .Add(x => x.InProgress, true));

        var root = cut.Find("div");

        Assert.Contains("prefix", root.ClassList);
        Assert.Equal("progress", root.Children[0].TagName.ToLowerInvariant());
        Assert.Contains("circle", root.Children[0].ClassList);
        Assert.DoesNotContain("prefix", root.TextContent);
    }

    [Fact]
    public async Task AnInvalidFieldShowsTheValidationMessageInsteadOfTheHelpText()
    {
        var model = new Model();
        var editContext = new EditContext(model);
        var messages = new ValidationMessageStore(editContext);
        var cut = Render<NumberField<int>>(field =>
        {
            field.AddCascadingValue(editContext);
            field.Add(x => x.Value, model.Quantity);
            field.Add(x => x.ValueExpression, (Expression<Func<int>>)(() => model.Quantity));
            field.Add(x => x.HelpText, "How many");
        });

        Assert.Equal("How many", cut.Find("output").TextContent.Trim());

        await cut.InvokeAsync(() =>
        {
            messages.Add(new FieldIdentifier(model, nameof(Model.Quantity)), "Quantity is required.");
            editContext.NotifyValidationStateChanged();
        });
        cut.Render();

        var output = cut.Find("output");
        Assert.Contains("invalid", output.ClassList);
        Assert.Equal("Quantity is required.", output.TextContent.Trim());
    }

    [Fact]
    public void TheCallerPlaceholderIsKept()
    {
        var cut = RenderField(field => field.AddUnmatched("placeholder", "Quantity"));

        Assert.Equal("Quantity", cut.Find("input").GetAttribute("placeholder"));
    }

    [Fact]
    public void ChangingTheInputRaisesValueChanged()
    {
        int changed = 0;
        var cut = RenderField(field => field
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<int>(this, value => changed = value)));

        cut.Find("input").Change("42");

        Assert.Equal(42, changed);
    }
}
