namespace BeerCss.Blazor.Tests;

using System.Linq.Expressions;
using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components.Inputs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Xunit;

/// <summary>
/// The checkbox: BeerCSS's <c>checkbox</c> label around Blazor's <c>InputCheckbox</c>. The tests
/// cover the label and size classes, the icon flag, the label span, the help text field, the
/// disabled attribute, the validation message and the value change.
/// </summary>
public sealed class CheckboxTests : BunitContext
{
    private static readonly RenderFragment Label = Fragment("Accept");
    private readonly bool _checked = true;

    private sealed class Model
    {
        public bool Accept { get; set; }
    }

    private static RenderFragment Fragment(string text) => builder =>
    {
        builder.OpenElement(0, "span");
        builder.AddContent(1, text);
        builder.CloseElement();
    };

    private void AddValue(ComponentParameterCollectionBuilder<Checkbox> checkbox)
    {
        checkbox.Add(x => x.Value, _checked);
        checkbox.Add(x => x.ValueExpression, (Expression<Func<bool>>)(() => _checked));
    }

    private IRenderedComponent<Checkbox> RenderCheckbox(
        Action<ComponentParameterCollectionBuilder<Checkbox>>? extra = null) =>
        Render<Checkbox>(checkbox =>
        {
            AddValue(checkbox);
            extra?.Invoke(checkbox);
        });

    [Fact]
    public void APlainCheckboxRendersTheBoxAndAnEmptySpan()
    {
        var cut = RenderCheckbox();
        var label = cut.Find("label");

        Assert.Equal(["checkbox"], label.ClassList);
        Assert.Equal(
            ["input", "span"],
            label.Children.Select(child => child.TagName.ToLowerInvariant()));

        var input = cut.Find("input");
        Assert.Equal("checkbox", input.GetAttribute("type"));
        Assert.True(input.HasAttribute("checked"));

        Assert.Empty(cut.FindAll("div"));
        Assert.Empty(cut.FindAll("output"));
        Assert.Equal(string.Empty, label.Children[1].TextContent.Trim());
    }

    [Fact]
    public void LabelSizeAndIconAddTheirClassesAndText()
    {
        var cut = RenderCheckbox(checkbox => checkbox
            .Add(x => x.Label, Label)
            .Add(x => x.Icon, true)
            .Add(x => x.Size, Size.Small));

        var label = cut.Find("label");

        foreach (var className in new[] { "checkbox", "icon", "small" })
        {
            Assert.Contains(className, label.ClassList);
        }

        Assert.Equal("Accept", label.Children[1].TextContent.Trim());
    }

    [Fact]
    public void MediumSizeAddsNoSizeClass()
    {
        var medium = RenderCheckbox().Find("label");
        Assert.DoesNotContain("large", medium.ClassList);

        var large = RenderCheckbox(checkbox => checkbox.Add(x => x.Size, Size.Large))
            .Find("label");
        Assert.Contains("large", large.ClassList);
    }

    [Fact]
    public void HelpTextWrapsTheCheckboxInAFieldWithAnOutput()
    {
        var cut = RenderCheckbox(checkbox => checkbox
            .Add(x => x.Label, Label)
            .Add(x => x.HelpText, "You must accept"));

        var field = cut.Find("div.field");
        Assert.Equal(
            ["label", "output"],
            field.Children.Select(child => child.TagName.ToLowerInvariant()));
        Assert.Equal("You must accept", field.Children[1].TextContent.Trim());
        Assert.Contains("checkbox", field.Children[0].ClassList);
    }

    [Fact]
    public void DisabledSetsAndClearsTheAttributeOnTheInput()
    {
        var cut = RenderCheckbox(checkbox => checkbox.Add(x => x.Disabled, true));
        Assert.True(cut.Find("input").HasAttribute("disabled"));

        cut.Render(checkbox =>
        {
            AddValue(checkbox);
            checkbox.Add(x => x.Disabled, false);
        });

        Assert.False(cut.Find("input").HasAttribute("disabled"));
    }

    [Fact]
    public async Task AnInvalidCheckboxShowsTheValidationMessageInsteadOfTheHelpText()
    {
        var model = new Model();
        var editContext = new EditContext(model);
        var messages = new ValidationMessageStore(editContext);
        var cut = Render<Checkbox>(checkbox =>
        {
            checkbox.AddCascadingValue(editContext);
            checkbox.Add(x => x.Value, model.Accept);
            checkbox.Add(x => x.ValueExpression, (Expression<Func<bool>>)(() => model.Accept));
            checkbox.Add(x => x.HelpText, "You must accept");
        });

        Assert.Equal("You must accept", cut.Find("output").TextContent.Trim());

        await cut.InvokeAsync(() =>
        {
            messages.Add(new FieldIdentifier(model, nameof(Model.Accept)), "Accept is required.");
            editContext.NotifyValidationStateChanged();
        });
        cut.Render();

        var output = cut.Find("output");
        Assert.Contains("invalid", output.ClassList);
        Assert.Equal("Accept is required.", output.TextContent.Trim());
    }

    [Fact]
    public void ChangingTheInputRaisesValueChanged()
    {
        bool? changed = null;
        var cut = RenderCheckbox(checkbox => checkbox
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, value => changed = value)));

        cut.Find("input").Change(false);

        Assert.False(changed);
    }
}
