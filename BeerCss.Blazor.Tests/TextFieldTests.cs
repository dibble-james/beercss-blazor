namespace BeerCss.Blazor.Tests;

using System.Linq.Expressions;
using Bunit;
using BeerCss.Blazor.Components.Inputs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Xunit;

/// <summary>
/// The text field: BeerCSS's <c>field</c> wrapper around Blazor's <c>InputText</c>. The tests cover
/// the flag classes, the order of prefix, input, label, output and suffix, the progress state, the
/// disabled attribute, the validation message and the value change.
/// </summary>
public sealed class TextFieldTests : BunitContext
{
    private static readonly RenderFragment Prefix = Fragment("prefix");
    private static readonly RenderFragment Suffix = Fragment("suffix");
    private static readonly string[] FieldClasses = ["field", "fill", "border", "prefix", "suffix", "label"];
    private static readonly string[] FieldChildren = ["span", "input", "label", "output", "span"];

    private readonly string _text = "Ada";

    private sealed class Model
    {
        public string Name { get; set; } = "Ada";
    }

    private static RenderFragment Fragment(string text) => builder =>
    {
        builder.OpenElement(0, "span");
        builder.AddContent(1, text);
        builder.CloseElement();
    };

    private void AddValue(ComponentParameterCollectionBuilder<TextField> field)
    {
        field.Add(x => x.Value, _text);
        field.Add(x => x.ValueExpression, (Expression<Func<string?>>)(() => _text));
    }

    private IRenderedComponent<TextField> RenderField(
        Action<ComponentParameterCollectionBuilder<TextField>>? extra = null) =>
        Render<TextField>(field =>
        {
            AddValue(field);
            extra?.Invoke(field);
        });

    [Fact]
    public void APlainFieldRendersOnlyTheInput()
    {
        var cut = RenderField();
        var root = cut.Find("div");

        Assert.Equal(["field"], root.ClassList);

        var input = cut.Find("input");
        Assert.Equal("Ada", input.GetAttribute("value"));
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
            .Add(x => x.Label, "Name")
            .Add(x => x.HelpText, "Your name")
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
        Assert.Equal("Name", root.Children[2].TextContent.Trim());
        Assert.Equal("Your name", root.Children[3].TextContent.Trim());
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
    public void DisabledSetsAndClearsTheAttributeOnTheInput()
    {
        var cut = RenderField(field => field.Add(x => x.Disabled, true));
        Assert.True(cut.Find("input").HasAttribute("disabled"));

        cut.Render(field =>
        {
            AddValue(field);
            field.Add(x => x.Disabled, false);
        });

        Assert.False(cut.Find("input").HasAttribute("disabled"));
    }

    [Fact]
    public async Task AnInvalidFieldShowsTheValidationMessageInsteadOfTheHelpText()
    {
        var model = new Model();
        var editContext = new EditContext(model);
        var messages = new ValidationMessageStore(editContext);
        var cut = Render<TextField>(field =>
        {
            field.AddCascadingValue(editContext);
            field.Add(x => x.Value, model.Name);
            field.Add(x => x.ValueExpression, (Expression<Func<string?>>)(() => model.Name));
            field.Add(x => x.HelpText, "Your name");
        });

        Assert.Equal("Your name", cut.Find("output").TextContent.Trim());

        await cut.InvokeAsync(() =>
        {
            messages.Add(new FieldIdentifier(model, nameof(Model.Name)), "Name is required.");
            editContext.NotifyValidationStateChanged();
        });
        cut.Render();

        var output = cut.Find("output");
        Assert.Contains("invalid", output.ClassList);
        Assert.Equal("Name is required.", output.TextContent.Trim());
    }

    [Fact]
    public void TheCallerPlaceholderIsKept()
    {
        var cut = RenderField(field => field.AddUnmatched("placeholder", "Type here"));

        Assert.Equal("Type here", cut.Find("input").GetAttribute("placeholder"));
    }

    [Fact]
    public void ChangingTheInputRaisesValueChanged()
    {
        string? changed = null;
        var cut = RenderField(field => field
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, value => changed = value)));

        cut.Find("input").Change("Grace");

        Assert.Equal("Grace", changed);
    }
}
