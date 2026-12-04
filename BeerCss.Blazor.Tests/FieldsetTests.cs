namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The fieldset markup, which the visual suite only ever shows with a legend: the <c>legend</c> is
/// rendered only when one is supplied, and the element carries no class of its own — BeerCSS styles
/// <c>fieldset</c> and <c>legend</c> by element, so everything else is the caller's markup.
/// </summary>
public sealed class FieldsetTests : BunitContext
{
    private static RenderFragment Content() => builder =>
    {
        builder.OpenElement(0, "span");
        builder.AddContent(1, "First name");
        builder.CloseElement();
    };

    private IRenderedComponent<Fieldset> RenderFieldset(
        Action<ComponentParameterCollectionBuilder<Fieldset>>? extra = null) =>
        Render<Fieldset>(fieldset =>
        {
            fieldset.Add(x => x.ChildContent, Content());
            extra?.Invoke(fieldset);
        });

    [Fact]
    public void LegendLeadsTheFieldsetWhenSupplied()
    {
        var fieldset = RenderFieldset(f => f.Add(x => x.Legend, "Contact details")).Find("fieldset");

        // HTML only counts a legend it is the first child of; anywhere else the browser hoists it.
        Assert.Equal("legend", fieldset.Children[0].TagName.ToLowerInvariant());
        Assert.Equal("Contact details", fieldset.Children[0].TextContent.Trim());
        Assert.Equal("span", fieldset.Children[1].TagName.ToLowerInvariant());
    }

    [Fact]
    public void NoLegendIsRenderedWhenNoneIsSupplied()
    {
        var fieldset = RenderFieldset().Find("fieldset");

        // An empty legend would still be drawn in the fieldset's top border, so it is left out.
        Assert.Empty(fieldset.QuerySelectorAll("legend"));
        Assert.Equal("span", fieldset.Children[0].TagName.ToLowerInvariant());
        Assert.Equal("First name", fieldset.TextContent.Trim());
    }

    [Fact]
    public void UnmatchedAttributesLandOnTheFieldset()
    {
        // BeerCSS has no rule for a disabled fieldset or a class on one, so both are the caller's:
        // `disabled` disables the controls inside the fieldset in the browser, and `class` is the
        // only way to reach the element's margin and position rules from outside.
        var fieldset = RenderFieldset(f =>
        {
            f.AddUnmatched("disabled", true);
            f.AddUnmatched("class", "no-margin");
        }).Find("fieldset");

        Assert.True(fieldset.HasAttribute("disabled"));
        Assert.Contains("no-margin", fieldset.ClassList);
    }
}
