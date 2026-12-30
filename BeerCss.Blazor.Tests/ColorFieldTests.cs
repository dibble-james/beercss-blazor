namespace BeerCss.Blazor.Tests;

using System.Linq.Expressions;
using Bunit;
using BeerCss.Blazor.Components.Inputs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Xunit;

/// <summary>
/// The colour field: BeerCSS's <c>field</c> with its hidden <c>input type="color"</c> and the
/// read-only text input that mirrors the value. The tests cover both inputs, the flag classes, the
/// markup order, the progress state, the disabled attribute, the validation message and the value
/// change.
/// </summary>
public sealed class ColorFieldTests : BunitContext
{
    private static readonly RenderFragment Prefix = Fragment("prefix");
    private static readonly RenderFragment Suffix = Fragment("suffix");
    private static readonly string[] FieldClasses = ["field", "fill", "border", "prefix", "suffix", "label"];
    private static readonly string[] FieldChildren = ["span", "input", "input", "label", "output", "span"];

    private readonly string _colour = "#336699";

    private sealed class Model
    {
        public string Colour { get; set; } = "#336699";
    }

    private static RenderFragment Fragment(string text) => builder =>
    {
        builder.OpenElement(0, "span");
        builder.AddContent(1, text);
        builder.CloseElement();
    };

    private void AddValue(ComponentParameterCollectionBuilder<ColorField> field)
    {
        field.Add(x => x.Value, _colour);
        field.Add(x => x.ValueExpression, (Expression<Func<string?>>)(() => _colour));
    }

    private IRenderedComponent<ColorField> RenderField(
        Action<ComponentParameterCollectionBuilder<ColorField>>? extra = null) =>
        Render<ColorField>(field =>
        {
            AddValue(field);
            extra?.Invoke(field);
        });

    [Fact]
    public void RendersAColourInputAndAReadOnlyMirror()
    {
        var cut = RenderField();
        var root = cut.Find("div");

        Assert.Equal(["field"], root.ClassList);

        var inputs = cut.FindAll("input");
        Assert.Equal(2, inputs.Count);
        Assert.Equal("color", inputs[0].GetAttribute("type"));
        Assert.Equal("#336699", inputs[0].GetAttribute("value"));
        Assert.Equal("text", inputs[1].GetAttribute("type"));
        Assert.True(inputs[1].HasAttribute("readonly"));
        Assert.Equal(" ", inputs[1].GetAttribute("placeholder"));
        Assert.False(inputs[1].HasAttribute("value"));
        Assert.Empty(cut.FindAll("label"));
        Assert.Empty(cut.FindAll("output"));
    }

    [Fact]
    public void FlagsAddTheirClassesAndMarkupInOrder()
    {
        var cut = RenderField(field => field
            .Add(x => x.Fill, true)
            .Add(x => x.Border, true)
            .Add(x => x.Label, "Brand colour")
            .Add(x => x.HelpText, "Any hex value")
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
        Assert.Equal("Brand colour", root.Children[3].TextContent.Trim());
        Assert.Equal("Any hex value", root.Children[4].TextContent.Trim());
    }

    [Fact]
    public void InProgressShowsAProgressCircleInPlaceOfThePrefix()
    {
        var cut = RenderField(field => field
            .Add(x => x.Prefix, Prefix)
            .Add(x => x.Suffix, Suffix)
            .Add(x => x.InProgress, true));

        var root = cut.Find("div");

        Assert.Contains("prefix", root.ClassList);
        Assert.Equal("progress", root.Children[0].TagName.ToLowerInvariant());
        Assert.Contains("circle", root.Children[0].ClassList);
        Assert.DoesNotContain("prefix", root.TextContent);
        Assert.Contains("suffix", root.TextContent);
    }

    [Fact]
    public void DisabledSetsAndClearsTheAttributeOnTheColourInputOnly()
    {
        var cut = RenderField(field => field.Add(x => x.Disabled, true));

        Assert.True(cut.FindAll("input")[0].HasAttribute("disabled"));
        Assert.False(cut.FindAll("input")[1].HasAttribute("disabled"));

        cut.Render(field =>
        {
            AddValue(field);
            field.Add(x => x.Disabled, false);
        });

        Assert.False(cut.FindAll("input")[0].HasAttribute("disabled"));
    }

    [Fact]
    public async Task AnInvalidFieldShowsTheValidationMessageInsteadOfTheHelpText()
    {
        var model = new Model();
        var editContext = new EditContext(model);
        var messages = new ValidationMessageStore(editContext);
        var cut = Render<ColorField>(field =>
        {
            field.AddCascadingValue(editContext);
            field.Add(x => x.Value, model.Colour);
            field.Add(x => x.ValueExpression, (Expression<Func<string?>>)(() => model.Colour));
            field.Add(x => x.HelpText, "Any hex value");
        });

        Assert.Equal("Any hex value", cut.Find("output").TextContent.Trim());

        await cut.InvokeAsync(() =>
        {
            messages.Add(new FieldIdentifier(model, nameof(Model.Colour)), "Colour is required.");
            editContext.NotifyValidationStateChanged();
        });
        cut.Render();

        var output = cut.Find("output");
        Assert.Contains("invalid", output.ClassList);
        Assert.Equal("Colour is required.", output.TextContent.Trim());
    }

    [Fact]
    public void ChangingTheColourInputRaisesValueChanged()
    {
        string? changed = null;
        var cut = RenderField(field => field
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, value => changed = value)));

        cut.FindAll("input")[0].Change("#ffffff");

        Assert.Equal("#ffffff", changed);
    }
}
