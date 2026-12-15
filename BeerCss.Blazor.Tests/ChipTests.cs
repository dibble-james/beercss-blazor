namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The classes on <see cref="Chip"/>: the colour helper it takes from <c>IHaveColor</c>, its
/// <c>Medium</c> size and its <c>Direction</c>, and the caller's <c>class</c> beside them. Defaults
/// add nothing, so a chip that asks for none renders the markup it always has.
/// </summary>
public sealed class ChipTests : BunitContext
{
    private static readonly RenderFragment Label = builder => builder.AddContent(0, "Assist");

    private IRenderedComponent<Chip> RenderChip(Action<ComponentParameterCollectionBuilder<Chip>>? extra = null) =>
        Render<Chip>(chip =>
        {
            chip.Add(x => x.ChildContent, Label);
            extra?.Invoke(chip);
        });

    [Theory]
    [InlineData(Color.Primary, "primary")]
    [InlineData(Color.Secondary, "secondary")]
    [InlineData(Color.Tertiary, "tertiary")]
    [InlineData(Color.Error, "error")]
    public void ColorAddsItsClass(Color color, string expected)
    {
        var button = RenderChip(chip => chip.Add(x => x.Color, color)).Find("button");

        Assert.Contains("chip", button.ClassList);
        Assert.Contains(expected, button.ClassList);
    }

    [Fact]
    public void CircleAddsItsClass()
    {
        var button = RenderChip(chip => chip.Add(x => x.Circle, true)).Find("button");

        Assert.Contains("chip", button.ClassList);
        Assert.Contains("circle", button.ClassList);
    }

    [Fact]
    public void MediumAddsItsClass()
    {
        var button = RenderChip(chip => chip.Add(x => x.Medium, true)).Find("button");

        Assert.Contains("chip", button.ClassList);
        Assert.Contains("medium", button.ClassList);
    }

    [Fact]
    public void VerticalDirectionAddsItsClass()
    {
        var button = RenderChip(chip => chip.Add(x => x.Direction, Orientation.Vertical)).Find("button");

        Assert.Contains("chip", button.ClassList);
        Assert.Contains("vertical", button.ClassList);
    }

    [Fact]
    public void HorizontalDirectionAddsNoClass()
    {
        var button = RenderChip(chip => chip.Add(x => x.Direction, Orientation.Horizontal)).Find("button");

        Assert.Equal("chip", button.GetAttribute("class"));
    }

    [Fact]
    public void HrefRendersTheChipAsALink()
    {
        var cut = RenderChip(chip => chip
            .Add(x => x.Href, "/?path=/docs/home-galleries-dividers--docs")
            .AddUnmatched("target", "_top"));

        var anchor = cut.Find("a");

        Assert.Equal("/?path=/docs/home-galleries-dividers--docs", anchor.GetAttribute("href"));
        Assert.Equal("_top", anchor.GetAttribute("target"));
        Assert.Contains("chip", anchor.ClassList);
        Assert.Empty(cut.FindAll("button"));
    }

    [Fact]
    public void DefaultAddsNoColourClass()
    {
        var chip = RenderChip().Find("button");

        Assert.Equal("chip", chip.GetAttribute("class"));
    }

    [Fact]
    public void ColourKeepsTheCallersClass()
    {
        var button = RenderChip(chip => chip
                .Add(x => x.Color, Color.Error)
                .AddUnmatched("class", "border"))
            .Find("button");

        Assert.Contains("chip", button.ClassList);
        Assert.Contains("error", button.ClassList);
        Assert.Contains("border", button.ClassList);
    }

    [Fact]
    public void ASecondRenderLeavesOneCopyOfTheClass()
    {
        var cut = RenderChip(chip => chip.Add(x => x.Color, Color.Primary));

        cut.Render();

        Assert.Single(cut.Find("button").ClassList, className => className == "primary");
    }
}
