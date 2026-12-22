namespace BeerCss.Blazor.Tests;

using System.Linq.Expressions;
using Bunit;
using BeerCss.Blazor.Components.Inputs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Xunit;

/// <summary>
/// The select field: BeerCSS's <c>field</c> wrapper around Blazor's <c>InputSelect</c>. The tests
/// cover the options, the dropdown arrow and its two replacements, the flag classes, the progress
/// state, the validation message and the value change.
/// </summary>
public sealed class SelectFieldTests : BunitContext
{
    private static readonly RenderFragment Prefix = Fragment("prefix");
    private static readonly RenderFragment Suffix = Fragment("suffix");
    private static readonly string[] FieldClasses = ["field", "fill", "border", "prefix", "suffix"];
    private static readonly string[] FieldChildren = ["select", "label", "span", "output"];

    private readonly string _value = "a";

    private sealed class Model
    {
        public string Choice { get; set; } = "a";
    }

    private static RenderFragment Fragment(string text) => builder =>
    {
        builder.OpenElement(0, "span");
        builder.AddContent(1, text);
        builder.CloseElement();
    };

    private static RenderFragment Options() => builder =>
    {
        builder.OpenElement(0, "option");
        builder.AddAttribute(1, "value", "a");
        builder.AddContent(2, "Alpha");
        builder.CloseElement();
        builder.OpenElement(3, "option");
        builder.AddAttribute(4, "value", "b");
        builder.AddContent(5, "Beta");
        builder.CloseElement();
    };

    private void AddValue(ComponentParameterCollectionBuilder<SelectField<string>> field)
    {
        field.Add(x => x.Value, _value);
        field.Add(x => x.ValueExpression, (Expression<Func<string>>)(() => _value));
        field.Add(x => x.ChildContent, Options());
    }

    private IRenderedComponent<SelectField<string>> RenderField(
        Action<ComponentParameterCollectionBuilder<SelectField<string>>>? extra = null) =>
        Render<SelectField<string>>(field =>
        {
            AddValue(field);
            extra?.Invoke(field);
        });

    [Fact]
    public void APlainSelectRendersTheOptionsAndTheArrow()
    {
        var cut = RenderField();
        var root = cut.Find("div");

        Assert.Equal(["field"], root.ClassList);
        Assert.Equal(2, cut.FindAll("option").Count);
        Assert.Equal("arrow_drop_down", cut.Find("i").TextContent.Trim());
        Assert.Empty(cut.FindAll("label"));
        Assert.Empty(cut.FindAll("output"));
    }

    [Fact]
    public void FlagsAddTheirClasses()
    {
        var cut = RenderField(field => field
            .Add(x => x.Fill, true)
            .Add(x => x.Border, true)
            .Add(x => x.Prefix, Prefix)
            .Add(x => x.Suffix, Suffix));

        var root = cut.Find("div");

        foreach (var className in FieldClasses)
        {
            Assert.Contains(className, root.ClassList);
        }
    }

    [Fact]
    public void TheSuffixReplacesTheArrowAndLabelAndHelpFollowTheSelect()
    {
        var cut = RenderField(field => field
            .Add(x => x.Label, "Choice")
            .Add(x => x.HelpText, "Pick one")
            .Add(x => x.Suffix, Suffix));

        var root = cut.Find("div");

        Assert.Contains("label", root.ClassList);
        Assert.Empty(cut.FindAll("i"));
        Assert.Equal(
            FieldChildren,
            root.Children.Select(child => child.TagName.ToLowerInvariant()));
        Assert.Equal("Choice", root.Children[1].TextContent.Trim());
        Assert.Equal("suffix", root.Children[2].TextContent.Trim());
        Assert.Equal("Pick one", root.Children[3].TextContent.Trim());
    }

    [Fact]
    public void NoArrowLeavesOffTheDropdownIcon()
    {
        var cut = RenderField(field => field.Add(x => x.NoArrow, true));

        Assert.Empty(cut.FindAll("i"));
    }

    [Fact]
    public void InProgressShowsAProgressCircleInPlaceOfTheSuffixAndArrow()
    {
        var cut = RenderField(field => field
            .Add(x => x.Suffix, Suffix)
            .Add(x => x.InProgress, true));

        var root = cut.Find("div");

        Assert.Equal("progress", root.Children[1].TagName.ToLowerInvariant());
        Assert.Contains("circle", root.Children[1].ClassList);
        Assert.Empty(cut.FindAll("i"));
        Assert.DoesNotContain("suffix", root.TextContent);
    }

    [Fact]
    public async Task AnInvalidFieldShowsTheValidationMessageInsteadOfTheHelpText()
    {
        var model = new Model();
        var editContext = new EditContext(model);
        var messages = new ValidationMessageStore(editContext);
        var cut = Render<SelectField<string>>(field =>
        {
            field.AddCascadingValue(editContext);
            field.Add(x => x.Value, model.Choice);
            field.Add(x => x.ValueExpression, (Expression<Func<string>>)(() => model.Choice));
            field.Add(x => x.ChildContent, Options());
            field.Add(x => x.HelpText, "Pick one");
        });

        Assert.Equal("Pick one", cut.Find("output").TextContent.Trim());

        await cut.InvokeAsync(() =>
        {
            messages.Add(new FieldIdentifier(model, nameof(Model.Choice)), "Choice is required.");
            editContext.NotifyValidationStateChanged();
        });
        cut.Render();

        var output = cut.Find("output");
        Assert.Contains("invalid", output.ClassList);
        Assert.Equal("Choice is required.", output.TextContent.Trim());
    }

    [Fact]
    public void ChangingTheSelectRaisesValueChanged()
    {
        string? changed = null;
        var cut = RenderField(field => field
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string>(this, value => changed = value)));

        cut.Find("select").Change("b");

        Assert.Equal("b", changed);
    }
}
