namespace BeerCss.Blazor.Tests;

using System.Linq.Expressions;
using Bunit;
using BeerCss.Blazor.Components.Inputs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Xunit;

/// <summary>
/// The switch: BeerCSS's <c>switch</c> label around Blazor's <c>InputCheckbox</c>. The tests cover
/// the track, the toggle icon, the label and help text field, the disabled attribute, the
/// validation message and the value change.
/// </summary>
public sealed class SwitchTests : BunitContext
{
    private static readonly RenderFragment Label = Fragment("Notifications");
    private static readonly RenderFragment ToggleIcon = Fragment("notifications");
    private readonly bool _on = true;

    private sealed class Model
    {
        public bool Notify { get; set; }
    }

    private static RenderFragment Fragment(string text) => builder =>
    {
        builder.OpenElement(0, "span");
        builder.AddContent(1, text);
        builder.CloseElement();
    };

    private void AddValue(ComponentParameterCollectionBuilder<Switch> toggle)
    {
        toggle.Add(x => x.Value, _on);
        toggle.Add(x => x.ValueExpression, (Expression<Func<bool>>)(() => _on));
    }

    private IRenderedComponent<Switch> RenderSwitch(
        Action<ComponentParameterCollectionBuilder<Switch>>? extra = null) =>
        Render<Switch>(toggle =>
        {
            AddValue(toggle);
            extra?.Invoke(toggle);
        });

    [Fact]
    public void APlainSwitchRendersTheTrackAndAnEmptySpan()
    {
        var cut = RenderSwitch();
        var label = cut.Find("label");

        Assert.Equal(["switch"], label.ClassList);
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
    public void ToggleIconAddsTheIconClassAndShowsInTheSpan()
    {
        var cut = RenderSwitch(toggle => toggle
            .Add(x => x.ToggleIcon, ToggleIcon));

        var label = cut.Find("label");

        Assert.Contains("switch", label.ClassList);
        Assert.Contains("icon", label.ClassList);
        Assert.Equal("notifications", label.Children[1].TextContent.Trim());
    }

    [Fact]
    public void LabelAndHelpTextWrapTheSwitchInAFieldInOrder()
    {
        var cut = RenderSwitch(toggle => toggle
            .Add(x => x.Label, Label)
            .Add(x => x.ToggleIcon, ToggleIcon)
            .Add(x => x.HelpText, "Send a notification"));

        var field = cut.Find("div.field");
        Assert.Contains("middle-align", field.ClassList);
        Assert.Equal(["nav", "output"], field.Children.Select(c => c.TagName.ToLowerInvariant()));

        var navigation = field.Children[0];
        Assert.Equal(["div", "label"], navigation.Children.Select(c => c.TagName.ToLowerInvariant()));
        Assert.Contains("max", navigation.Children[0].ClassList);
        Assert.Equal("Notifications", navigation.Children[0].TextContent.Trim());
        Assert.Equal("Send a notification", field.Children[1].TextContent.Trim());
    }

    [Fact]
    public void LabelAloneWrapsTheSwitchInAFieldWithoutAnOutput()
    {
        var cut = RenderSwitch(toggle => toggle.Add(x => x.Label, Label));

        var field = cut.Find("div.field");
        Assert.Single(field.Children);
        Assert.Equal("nav", field.Children[0].TagName.ToLowerInvariant());
        Assert.Empty(cut.FindAll("output"));
    }

    [Fact]
    public void DisabledSetsAndClearsTheAttributeOnTheInput()
    {
        var cut = RenderSwitch(toggle => toggle.Add(x => x.Disabled, true));
        Assert.True(cut.Find("input").HasAttribute("disabled"));

        cut.Render(toggle =>
        {
            AddValue(toggle);
            toggle.Add(x => x.Disabled, false);
        });

        Assert.False(cut.Find("input").HasAttribute("disabled"));
    }

    [Fact]
    public async Task AnInvalidSwitchShowsTheValidationMessageInsteadOfTheHelpText()
    {
        var model = new Model();
        var editContext = new EditContext(model);
        var messages = new ValidationMessageStore(editContext);
        var cut = Render<Switch>(toggle =>
        {
            toggle.AddCascadingValue(editContext);
            toggle.Add(x => x.Value, model.Notify);
            toggle.Add(x => x.ValueExpression, (Expression<Func<bool>>)(() => model.Notify));
            toggle.Add(x => x.Label, Label);
            toggle.Add(x => x.HelpText, "Send a notification");
        });

        Assert.Equal("Send a notification", cut.Find("output").TextContent.Trim());
        Assert.DoesNotContain("invalid", cut.Find("div.field").ClassList);

        await cut.InvokeAsync(() =>
        {
            messages.Add(new FieldIdentifier(model, nameof(Model.Notify)), "Notify is required.");
            editContext.NotifyValidationStateChanged();
        });
        cut.Render();

        Assert.Contains("invalid", cut.Find("div.field").ClassList);
        var output = cut.Find("output");
        Assert.Contains("invalid", output.ClassList);
        Assert.Equal("Notify is required.", output.TextContent.Trim());
    }

    [Fact]
    public void ChangingTheInputRaisesValueChanged()
    {
        bool? changed = null;
        var cut = RenderSwitch(toggle => toggle
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, value => changed = value)));

        cut.Find("input").Change(false);

        Assert.False(changed);
    }
}
