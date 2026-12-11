namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components.Buttons;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// A caller's <c>class</c> merges with the classes <see cref="Split"/> adds itself, including the one
/// its <c>Color</c> adds. The merge happens in <c>CssClass</c>, so these tests fail only when the
/// markup lets the caller's raw <c>class</c> replace the whole attribute.
/// </summary>
public sealed class SplitTests : BunitContext
{
    private static readonly RenderFragment Action = builder => builder.AddContent(0, "Action");
    private static readonly RenderFragment MenuContent = builder => builder.AddContent(0, "Menu");

    [Theory]
    [InlineData(Color.Primary, "primary")]
    [InlineData(Color.Secondary, "secondary")]
    [InlineData(Color.Tertiary, "tertiary")]
    [InlineData(Color.Error, "error")]
    public void ColorAddsItsClass(Color color, string expected)
    {
        var nav = Render<Split>(split => split
                .Add(x => x.Button, Action)
                .Add(x => x.Menu, MenuContent)
                .Add(x => x.Color, color))
            .Find("nav");

        Assert.Contains("group", nav.ClassList);
        Assert.Contains("split", nav.ClassList);
        Assert.Contains(expected, nav.ClassList);
    }

    [Fact]
    public void ADefaultColorAddsNoClass()
    {
        var nav = Render<Split>(split => split
                .Add(x => x.Button, Action)
                .Add(x => x.Menu, MenuContent))
            .Find("nav");

        Assert.Equal("group split", nav.GetAttribute("class"));
    }

    [Fact]
    public void ASecondRenderLeavesOneCopyOfTheClass()
    {
        var cut = Render<Split>(split => split
            .Add(x => x.Button, Action)
            .Add(x => x.Menu, MenuContent)
            .Add(x => x.Color, Color.Primary));

        cut.Render();

        Assert.Single(cut.Find("nav").ClassList, className => className == "primary");
    }

    [Fact]
    public void ACallersClassStaysBesideTheSplitsOwn()
    {
        var nav = Render<Split>(split => split
                .Add(x => x.Button, Action)
                .Add(x => x.Menu, MenuContent)
                .Add(x => x.Color, Color.Primary)
                .AddUnmatched("class", "border"))
            .Find("nav");

        Assert.Contains("group", nav.ClassList);
        Assert.Contains("split", nav.ClassList);
        Assert.Contains("primary", nav.ClassList);
        Assert.Contains("border", nav.ClassList);
    }
}
