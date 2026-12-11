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
}
