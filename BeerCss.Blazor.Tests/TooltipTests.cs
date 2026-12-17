namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// A caller's <c>class</c> merges with the classes <see cref="Tooltip"/> adds to the button it renders.
/// The merge happens in <c>ButtonCssClass</c>, so this test fails only when the markup lets the
/// caller's raw <c>class</c> replace the whole attribute.
/// </summary>
public sealed class TooltipTests : BunitContext
{
    private static readonly RenderFragment Child = builder => builder.AddContent(0, "Hover");
    private static readonly RenderFragment Text = builder => builder.AddContent(0, "Tip");

    [Fact]
    public void ACallersClassStaysBesideTheTooltipsOwn()
    {
        var button = Render<Tooltip>(tooltip => tooltip
                .Add(x => x.ChildContent, Child)
                .Add(x => x.Text, Text)
                .AddUnmatched("class", "border"))
            .Find("button");

        Assert.Contains("chip", button.ClassList);
        Assert.Contains("circle", button.ClassList);
        Assert.Contains("border", button.ClassList);
    }

    [Fact]
    public void DefaultButtonIsStillTheCircleChip()
    {
        var button = Render<Tooltip>(tooltip => tooltip
                .Add(x => x.ChildContent, Child)
                .Add(x => x.Text, Text))
            .Find("button");

        Assert.Equal("chip circle", button.GetAttribute("class"));
    }

    [Fact]
    public void RoundDrawsTheTextChipInsteadOfTheCircle()
    {
        var button = Render<Tooltip>(tooltip => tooltip
                .Add(x => x.ChildContent, Child)
                .Add(x => x.Text, Text)
                .Add(x => x.Round, true))
            .Find("button");

        Assert.Equal("chip round", button.GetAttribute("class"));
        Assert.DoesNotContain("circle", button.ClassList);
    }

    [Fact]
    public void WrappedPutsTheButtonAndTooltipSideBySideInsideADiv()
    {
        var cut = Render<Tooltip>(tooltip => tooltip
            .Add(x => x.ChildContent, Child)
            .Add(x => x.Text, Text)
            .Add(x => x.Round, true)
            .Add(x => x.Wrapped, true));
        var wrapper = cut.Find("div");
        var button = wrapper.Children[0];
        var tooltip = wrapper.Children[1];

        Assert.Equal(2, wrapper.Children.Length);
        Assert.Equal("button", button.TagName.ToLowerInvariant());
        Assert.Equal("div", tooltip.TagName.ToLowerInvariant());
        Assert.Equal("chip round", button.GetAttribute("class"));
        Assert.Equal("Hover", button.TextContent.Trim());
        Assert.Contains("tooltip", tooltip.ClassList);
        Assert.Equal("Tip", tooltip.TextContent.Trim());
        Assert.Empty(button.QuerySelectorAll(".tooltip"));
    }

    [Fact]
    public void WrappedKeepsTheCallersClassOnTheButtonAndMaxOnTheTooltip()
    {
        var cut = Render<Tooltip>(tooltip => tooltip
            .Add(x => x.ChildContent, Child)
            .Add(x => x.Text, Text)
            .Add(x => x.Round, true)
            .Add(x => x.Wrapped, true)
            .Add(x => x.Max, true)
            .AddUnmatched("class", "border"));
        var wrapper = cut.Find("div");
        var button = wrapper.Children[0];
        var tooltip = wrapper.Children[1];

        Assert.Empty(wrapper.ClassList);
        Assert.Contains("chip", button.ClassList);
        Assert.Contains("round", button.ClassList);
        Assert.Contains("border", button.ClassList);
        Assert.Contains("tooltip", tooltip.ClassList);
        Assert.Contains("max", tooltip.ClassList);
    }
}
