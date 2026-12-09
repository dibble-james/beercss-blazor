namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components.Buttons;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The <c>button</c> element <see cref="Button"/> renders: the <c>button</c> class it adds on its own,
/// and the two flags a rail's header chip needs to drop it and keep the shape helpers.
/// </summary>
public sealed class ButtonTests : BunitContext
{
    private static readonly RenderFragment Label = builder => builder.AddContent(0, "Get started");

    [Fact]
    public void AButtonCarriesTheButtonClassAndTheButtonType()
    {
        var button = Render<Button>(b => b.Add(x => x.ChildContent, Label)).Find("button");

        Assert.Equal("button", button.GetAttribute("class"));
        Assert.Equal("button", button.GetAttribute("type"));
    }

    [Fact]
    public void UnstyledDropsTheButtonClassAndKeepsTheShapeHelpers()
    {
        var button = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.Unstyled, true)
                .Add(x => x.Square, true)
                .Add(x => x.Rounding, Rounding.Round)
                .Add(x => x.Extend, "Get started"))
            .Find("button");

        Assert.Equal("square round extend", button.GetAttribute("class"));
        Assert.Equal("button", button.GetAttribute("type"));
        Assert.Contains("Get started", button.TextContent);
    }

    [Fact]
    public void SquareIsOffUnlessAskedFor()
    {
        var button = Render<Button>(b => b
                .Add(x => x.ChildContent, Label)
                .Add(x => x.Unstyled, true))
            .Find("button");

        Assert.Equal(string.Empty, button.GetAttribute("class"));
    }
}
