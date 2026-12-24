namespace BeerCss.Blazor.Tests;

using System.Linq.Expressions;
using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components.Inputs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Rendering;
using Xunit;

/// <summary>
/// The radio: BeerCSS's <c>radio</c> label around Blazor's <c>InputRadio</c>. The tests cover the
/// label, size and icon classes, the label span, the help text field, the disabled attribute, the
/// checked state in a radio group and the group value change.
/// </summary>
public sealed class RadioTests : BunitContext
{
    private static readonly RenderFragment Label = Fragment("Alpha");

    private static RenderFragment Fragment(string text) => builder =>
    {
        builder.OpenElement(0, "span");
        builder.AddContent(1, text);
        builder.CloseElement();
    };

    /// <summary>
    /// Hosts one <see cref="Radio{TValue}"/> in an <c>InputRadioGroup</c>, because Blazor's
    /// <c>InputRadio</c> needs the group's cascading context.
    /// </summary>
    private sealed class RadioHost : ComponentBase
    {
        [Parameter]
        public string GroupValue { get; set; } = "a";

        [Parameter]
        public string RadioValue { get; set; } = "a";

        [Parameter]
        public RenderFragment? Label { get; set; }

        [Parameter]
        public string? HelpText { get; set; }

        [Parameter]
        public bool Disabled { get; set; }

        [Parameter]
        public string? CssClass { get; set; }

        [Parameter]
        public Size Size { get; set; } = Size.Medium;

        [Parameter]
        public bool Icon { get; set; }

        [Parameter]
        public EventCallback<string> ValueChanged { get; set; }

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent<InputRadioGroup<string>>(0);
            builder.AddAttribute(1, nameof(InputRadioGroup<string>.Value), GroupValue);
            builder.AddAttribute(
                2,
                nameof(InputRadioGroup<string>.ValueExpression),
                (Expression<Func<string>>)(() => GroupValue));
            builder.AddAttribute(3, nameof(InputRadioGroup<string>.ValueChanged), ValueChanged);
            builder.AddAttribute(4, nameof(InputRadioGroup<string>.ChildContent), (RenderFragment)(child =>
            {
                child.OpenComponent<Radio<string>>(0);
                child.AddAttribute(1, nameof(Radio<string>.Value), RadioValue);
                child.AddAttribute(2, nameof(Radio<string>.Label), Label);
                child.AddAttribute(3, nameof(Radio<string>.HelpText), HelpText);
                child.AddAttribute(4, nameof(Radio<string>.Disabled), Disabled);
                child.AddAttribute(5, nameof(Radio<string>.CssClass), CssClass);
                child.AddAttribute(6, nameof(Radio<string>.Size), Size);
                child.AddAttribute(7, nameof(Radio<string>.Icon), Icon);
                child.CloseComponent();
            }));
            builder.CloseComponent();
        }
    }

    private IRenderedComponent<RadioHost> RenderRadio(
        Action<ComponentParameterCollectionBuilder<RadioHost>>? extra = null) =>
        Render<RadioHost>(host => extra?.Invoke(host));

    [Fact]
    public void APlainRadioRendersTheButtonAndAnEmptySpan()
    {
        var cut = RenderRadio();
        var label = cut.Find("label");

        Assert.Equal(["radio"], label.ClassList);
        Assert.Equal(
            ["input", "span"],
            label.Children.Select(child => child.TagName.ToLowerInvariant()));

        var input = cut.Find("input");
        Assert.Equal("radio", input.GetAttribute("type"));
        Assert.Equal("a", input.GetAttribute("value"));

        Assert.Empty(cut.FindAll("div"));
        Assert.Empty(cut.FindAll("output"));
        Assert.Equal(string.Empty, label.Children[1].TextContent.Trim());
    }

    [Fact]
    public void LabelSizeIconAndCssClassAddTheirClassesAndText()
    {
        var cut = RenderRadio(host => host
            .Add(x => x.Label, Label)
            .Add(x => x.Icon, true)
            .Add(x => x.Size, Size.Large)
            .Add(x => x.CssClass, "custom"));

        var label = cut.Find("label");

        foreach (var className in new[] { "radio", "icon", "large", "custom" })
        {
            Assert.Contains(className, label.ClassList);
        }

        Assert.Equal("Alpha", label.Children[1].TextContent.Trim());
    }

    [Fact]
    public void MediumSizeAddsNoSizeClass()
    {
        var medium = RenderRadio().Find("label");
        Assert.DoesNotContain("small", medium.ClassList);

        var small = RenderRadio(host => host.Add(x => x.Size, Size.Small))
            .Find("label");
        Assert.Contains("small", small.ClassList);
    }

    [Fact]
    public void HelpTextWrapsTheRadioInAFieldWithAnOutput()
    {
        var cut = RenderRadio(host => host
            .Add(x => x.Label, Label)
            .Add(x => x.HelpText, "Pick this one"));

        var field = cut.Find("div.field");
        Assert.Equal(
            ["label", "output"],
            field.Children.Select(child => child.TagName.ToLowerInvariant()));
        Assert.Equal("Pick this one", field.Children[1].TextContent.Trim());
        Assert.Contains("radio", field.Children[0].ClassList);
    }

    [Fact]
    public void DisabledSetsAndClearsTheAttributeOnTheInput()
    {
        var cut = RenderRadio(host => host.Add(x => x.Disabled, true));
        Assert.True(cut.Find("input").HasAttribute("disabled"));

        cut.Render(host => host.Add(x => x.Disabled, false));

        Assert.False(cut.Find("input").HasAttribute("disabled"));
    }

    [Fact]
    public void TheRadioIsCheckedWhenItsValueMatchesTheGroup()
    {
        var matching = RenderRadio(host => host
            .Add(x => x.GroupValue, "a")
            .Add(x => x.RadioValue, "a"));
        Assert.True(matching.Find("input").HasAttribute("checked"));

        var other = RenderRadio(host => host
            .Add(x => x.GroupValue, "a")
            .Add(x => x.RadioValue, "b"));
        Assert.False(other.Find("input").HasAttribute("checked"));
    }

    [Fact]
    public void ChangingTheRadioRaisesValueChanged()
    {
        string? changed = null;
        var cut = RenderRadio(host => host
            .Add(x => x.GroupValue, "a")
            .Add(x => x.RadioValue, "b")
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string>(this, value => changed = value)));

        cut.Find("input").Change("b");

        Assert.Equal("b", changed);
    }
}
