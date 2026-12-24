namespace BeerCss.Blazor.Tests;

using System.Linq.Expressions;
using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components.Inputs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Xunit;

/// <summary>
/// The slider: BeerCSS's <c>slider</c> label around Blazor's <c>InputNumber</c> made into a range.
/// The tests cover the range attributes, the field wrapper and its removal, the orientation, the
/// value indicator, the inset, the disabled attribute, the validation message and the value change.
/// </summary>
public sealed class SliderTests : BunitContext
{
    private static readonly RenderFragment Inset = Fragment("inset");

    private readonly int _number = 5;

    private sealed class Model
    {
        public int Volume { get; set; } = 5;
    }

    private static RenderFragment Fragment(string text) => builder =>
    {
        builder.OpenElement(0, "span");
        builder.AddContent(1, text);
        builder.CloseElement();
    };

    private void AddValue(ComponentParameterCollectionBuilder<Slider<int>> slider)
    {
        slider.Add(x => x.Value, _number);
        slider.Add(x => x.ValueExpression, (Expression<Func<int>>)(() => _number));
        slider.Add(x => x.Step, 1);
        slider.Add(x => x.Min, 0);
        slider.Add(x => x.Max, 10);
    }

    private IRenderedComponent<Slider<int>> RenderSlider(
        Action<ComponentParameterCollectionBuilder<Slider<int>>>? extra = null) =>
        Render<Slider<int>>(slider =>
        {
            AddValue(slider);
            extra?.Invoke(slider);
        });

    [Fact]
    public void APlainSliderRendersARangeInputInsideAField()
    {
        var cut = RenderSlider();
        var field = cut.Find("div");

        Assert.Contains("field", field.ClassList);
        Assert.Contains("middle-align", field.ClassList);

        var label = cut.Find("label");
        Assert.Contains("slider", label.ClassList);
        Assert.Contains("tiny", label.ClassList);

        var input = cut.Find("input");
        Assert.Equal("range", input.GetAttribute("type"));
        Assert.Equal("0", input.GetAttribute("min"));
        Assert.Equal("10", input.GetAttribute("max"));
        Assert.Equal("1", input.GetAttribute("step"));
        Assert.Equal("5", input.GetAttribute("value"));

        Assert.Equal("label", field.Children[0].TagName.ToLowerInvariant());
        Assert.Empty(cut.FindAll("output"));
    }

    [Fact]
    public void VerticalAddsTheVerticalClass()
    {
        var vertical = RenderSlider(slider => slider.Add(x => x.Orientation, Orientation.Vertical))
            .Find("label");

        Assert.Contains("vertical", vertical.ClassList);

        var horizontal = RenderSlider(slider => slider.Add(x => x.Orientation, Orientation.Horizontal))
            .Find("label");

        Assert.DoesNotContain("vertical", horizontal.ClassList);
    }

    [Fact]
    public void ShowIndicatorAddsATooltipAndIndicatorBottomMovesIt()
    {
        var cut = RenderSlider();
        Assert.Empty(cut.FindAll("label span.tooltip"));

        cut.Render(slider =>
        {
            AddValue(slider);
            slider.Add(x => x.ShowIndicator, true);
        });

        var tooltip = cut.Find("label span.tooltip");
        Assert.DoesNotContain("bottom", tooltip.ClassList);

        cut.Render(slider =>
        {
            AddValue(slider);
            slider.Add(x => x.ShowIndicator, true);
            slider.Add(x => x.IndicatorBottom, true);
        });

        tooltip = cut.Find("label span.tooltip");
        Assert.Contains("bottom", tooltip.ClassList);
    }

    [Fact]
    public void InsetShowsInsideTheSpan()
    {
        var cut = RenderSlider(slider => slider.Add(x => x.Inset, Inset));

        Assert.Equal("inset", cut.Find("label span").TextContent.Trim());
    }

    [Fact]
    public void NoFieldLeavesOffTheFieldAndItsOutput()
    {
        var cut = RenderSlider(slider => slider
            .Add(x => x.NoField, true)
            .Add(x => x.HelpText, "Volume"));

        Assert.Empty(cut.FindAll("div.field"));
        Assert.Empty(cut.FindAll("output"));
        Assert.DoesNotContain("Volume", cut.Markup);
        Assert.Contains("slider", cut.Find("label").ClassList);
    }

    [Fact]
    public void HelpTextShowsAsOutputInAField()
    {
        var cut = RenderSlider(slider => slider.Add(x => x.HelpText, "Volume"));

        var field = cut.Find("div.field");
        Assert.Equal("output", field.Children[1].TagName.ToLowerInvariant());
        Assert.Equal("Volume", field.Children[1].TextContent.Trim());
    }

    [Fact]
    public void DisabledSetsAndClearsTheAttributeOnTheRangeInput()
    {
        var cut = RenderSlider(slider => slider.Add(x => x.Disabled, true));
        Assert.True(cut.Find("input").HasAttribute("disabled"));

        cut.Render(slider =>
        {
            AddValue(slider);
            slider.Add(x => x.Disabled, false);
        });

        Assert.False(cut.Find("input").HasAttribute("disabled"));
    }

    [Fact]
    public async Task AnInvalidFieldShowsTheValidationMessageInsteadOfTheHelpText()
    {
        var model = new Model();
        var editContext = new EditContext(model);
        var messages = new ValidationMessageStore(editContext);
        var cut = Render<Slider<int>>(slider =>
        {
            slider.AddCascadingValue(editContext);
            slider.Add(x => x.Value, model.Volume);
            slider.Add(x => x.ValueExpression, (Expression<Func<int>>)(() => model.Volume));
            slider.Add(x => x.Step, 1);
            slider.Add(x => x.Min, 0);
            slider.Add(x => x.Max, 10);
            slider.Add(x => x.HelpText, "Volume");
        });

        Assert.Equal("Volume", cut.Find("output").TextContent.Trim());

        await cut.InvokeAsync(() =>
        {
            messages.Add(new FieldIdentifier(model, nameof(Model.Volume)), "Volume is required.");
            editContext.NotifyValidationStateChanged();
        });
        cut.Render();

        var output = cut.Find("output");
        Assert.Contains("invalid", output.ClassList);
        Assert.Equal("Volume is required.", output.TextContent.Trim());
    }

    [Fact]
    public void ChangingTheRangeRaisesValueChanged()
    {
        int changed = 0;
        var cut = RenderSlider(slider => slider
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<int>(this, value => changed = value)));

        cut.Find("input").Change("8");

        Assert.Equal(8, changed);
    }
}
