namespace BeerCss.Blazor.Tests;

using System.Linq.Expressions;
using Bunit;
using BeerCss.Blazor.Components.Inputs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Xunit;

/// <summary>
/// The date field: BeerCSS's <c>field</c> wrapper around Blazor's <c>InputDate</c>. The tests cover
/// the four <c>InputDateType</c> values, the flag classes, the markup order, the progress state and
/// the validation message.
/// </summary>
public sealed class DateFieldTests : BunitContext
{
    private static readonly RenderFragment Prefix = Fragment("prefix");
    private static readonly RenderFragment Suffix = Fragment("suffix");
    private static readonly string[] FieldClasses = ["field", "fill", "border", "prefix", "suffix", "label"];
    private static readonly string[] FieldChildren = ["span", "input", "label", "output", "span"];

    private readonly DateTime _date = new(2026, 12, 22);
    private readonly TimeOnly _time = new(12, 30);

    private sealed class Model
    {
        public DateTime Start { get; set; } = new(2026, 12, 22);
    }

    private static RenderFragment Fragment(string text) => builder =>
    {
        builder.OpenElement(0, "span");
        builder.AddContent(1, text);
        builder.CloseElement();
    };

    private void AddValue(ComponentParameterCollectionBuilder<DateField<DateTime>> field)
    {
        field.Add(x => x.Value, _date);
        field.Add(x => x.ValueExpression, (Expression<Func<DateTime>>)(() => _date));
    }

    private IRenderedComponent<DateField<DateTime>> RenderField(
        Action<ComponentParameterCollectionBuilder<DateField<DateTime>>>? extra = null) =>
        Render<DateField<DateTime>>(field =>
        {
            AddValue(field);
            extra?.Invoke(field);
        });

    [Fact]
    public void APlainFieldRendersOnlyTheDateInput()
    {
        var cut = RenderField();
        var root = cut.Find("div");

        Assert.Equal(["field"], root.ClassList);

        var input = cut.Find("input");
        Assert.Equal("date", input.GetAttribute("type"));
        Assert.Equal("2026-12-22", input.GetAttribute("value"));
        Assert.Equal(" ", input.GetAttribute("placeholder"));
        Assert.Single(root.Children);
        Assert.Empty(cut.FindAll("label"));
        Assert.Empty(cut.FindAll("output"));
    }

    [Fact]
    public void TheCallerPlaceholderIsKept()
    {
        var cut = RenderField(field => field.AddUnmatched("placeholder", "Pick a day"));

        Assert.Equal("Pick a day", cut.Find("input").GetAttribute("placeholder"));
    }

    [Theory]
    [InlineData(InputDateType.DateTimeLocal, "datetime-local")]
    [InlineData(InputDateType.Month, "month")]
    public void TypeMapsToTheInputType(InputDateType type, string expected)
    {
        var cut = RenderField(field => field.Add(x => x.Type, type));

        Assert.Equal(expected, cut.Find("input").GetAttribute("type"));
    }

    [Fact]
    public void TimeOnlyRendersATimeInput()
    {
        var cut = Render<DateField<TimeOnly>>(field =>
        {
            field.Add(x => x.Value, _time);
            field.Add(x => x.ValueExpression, (Expression<Func<TimeOnly>>)(() => _time));
            field.Add(x => x.Type, InputDateType.Time);
        });

        Assert.Equal("time", cut.Find("input").GetAttribute("type"));
    }

    [Fact]
    public void FlagsAddTheirClassesAndMarkupInOrder()
    {
        var cut = RenderField(field => field
            .Add(x => x.Fill, true)
            .Add(x => x.Border, true)
            .Add(x => x.Label, "Start date")
            .Add(x => x.HelpText, "Pick a day")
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
        Assert.Equal("Start date", root.Children[2].TextContent.Trim());
        Assert.Equal("Pick a day", root.Children[3].TextContent.Trim());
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
        var cut = Render<DateField<DateTime>>(field =>
        {
            field.AddCascadingValue(editContext);
            field.Add(x => x.Value, model.Start);
            field.Add(x => x.ValueExpression, (Expression<Func<DateTime>>)(() => model.Start));
            field.Add(x => x.HelpText, "Pick a day");
        });

        Assert.Equal("Pick a day", cut.Find("output").TextContent.Trim());

        await cut.InvokeAsync(() =>
        {
            messages.Add(new FieldIdentifier(model, nameof(Model.Start)), "Start is required.");
            editContext.NotifyValidationStateChanged();
        });
        cut.Render();

        var output = cut.Find("output");
        Assert.Contains("invalid", output.ClassList);
        Assert.Equal("Start is required.", output.TextContent.Trim());
    }
}
