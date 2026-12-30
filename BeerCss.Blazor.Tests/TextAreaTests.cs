namespace BeerCss.Blazor.Tests;

using System.Linq.Expressions;
using Bunit;
using BeerCss.Blazor.Components.Inputs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Xunit;

/// <summary>
/// The text area: BeerCSS's <c>field</c> wrapper around Blazor's <c>InputTextArea</c>. The tests
/// cover the flag classes, the markup order, the progress state, the disabled attribute, the
/// validation message and the value change.
/// </summary>
public sealed class TextAreaTests : BunitContext
{
    private static readonly RenderFragment Prefix = Fragment("prefix");
    private static readonly RenderFragment Suffix = Fragment("suffix");
    private static readonly string[] FieldClasses = ["field", "fill", "border", "prefix", "suffix", "label"];
    private static readonly string[] FieldChildren = ["span", "textarea", "label", "output", "span"];

    private readonly string _text = "Hello";

    private sealed class Model
    {
        public string Notes { get; set; } = "Hello";
    }

    private static RenderFragment Fragment(string text) => builder =>
    {
        builder.OpenElement(0, "span");
        builder.AddContent(1, text);
        builder.CloseElement();
    };

    private void AddValue(ComponentParameterCollectionBuilder<TextArea> field)
    {
        field.Add(x => x.Value, _text);
        field.Add(x => x.ValueExpression, (Expression<Func<string?>>)(() => _text));
    }

    private IRenderedComponent<TextArea> RenderField(
        Action<ComponentParameterCollectionBuilder<TextArea>>? extra = null) =>
        Render<TextArea>(field =>
        {
            AddValue(field);
            extra?.Invoke(field);
        });

    [Fact]
    public void APlainFieldRendersOnlyTheTextArea()
    {
        var cut = RenderField();
        var root = cut.Find("div");

        Assert.Equal(["field"], root.ClassList);

        var textArea = cut.Find("textarea");
        Assert.Equal("Hello", textArea.GetAttribute("value"));
        Assert.Equal(" ", textArea.GetAttribute("placeholder"));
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
            .Add(x => x.Label, "Notes")
            .Add(x => x.HelpText, "Anything else")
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
        Assert.Equal("Notes", root.Children[2].TextContent.Trim());
        Assert.Equal("Anything else", root.Children[3].TextContent.Trim());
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
    public void DisabledSetsAndClearsTheAttributeOnTheTextArea()
    {
        var cut = RenderField(field => field.Add(x => x.Disabled, true));
        Assert.True(cut.Find("textarea").HasAttribute("disabled"));

        cut.Render(field =>
        {
            AddValue(field);
            field.Add(x => x.Disabled, false);
        });

        Assert.False(cut.Find("textarea").HasAttribute("disabled"));
    }

    [Fact]
    public async Task AnInvalidFieldShowsTheValidationMessageInsteadOfTheHelpText()
    {
        var model = new Model();
        var editContext = new EditContext(model);
        var messages = new ValidationMessageStore(editContext);
        var cut = Render<TextArea>(field =>
        {
            field.AddCascadingValue(editContext);
            field.Add(x => x.Value, model.Notes);
            field.Add(x => x.ValueExpression, (Expression<Func<string?>>)(() => model.Notes));
            field.Add(x => x.HelpText, "Anything else");
        });

        Assert.Equal("Anything else", cut.Find("output").TextContent.Trim());

        await cut.InvokeAsync(() =>
        {
            messages.Add(new FieldIdentifier(model, nameof(Model.Notes)), "Notes are required.");
            editContext.NotifyValidationStateChanged();
        });
        cut.Render();

        var output = cut.Find("output");
        Assert.Contains("invalid", output.ClassList);
        Assert.Equal("Notes are required.", output.TextContent.Trim());
    }

    [Fact]
    public void TheCallerPlaceholderIsKept()
    {
        var cut = RenderField(field => field.AddUnmatched("placeholder", "Anything else"));

        Assert.Equal("Anything else", cut.Find("textarea").GetAttribute("placeholder"));
    }

    [Fact]
    public void ChangingTheTextAreaRaisesValueChanged()
    {
        string? changed = null;
        var cut = RenderField(field => field
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, value => changed = value)));

        cut.Find("textarea").Change("World");

        Assert.Equal("World", changed);
    }
}
