namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;
using BlazorComponentUtilities;
using Microsoft.AspNetCore.Components;

public class Shape : CssClassInjector
{
    [Parameter, EditorRequired]
    public required string ShapeType { get; set; }

    /// <summary>
    /// Shape size. <see cref="Size.Medium"/> adds no class: the module's bare <c>.shape</c> rule is
    /// already 3.5rem, and there is no <c>.shape.small</c> for <see cref="Size.Small"/> to reach.
    /// </summary>
    [Parameter]
    public Size Size { get; set; } = Size.Medium;

    /// <summary>Spins the shape. Still by default.</summary>
    [Parameter]
    public Rotation Rotate { get; set; } = Rotation.Default;

    /// <summary>Lets the surface show through the shape, BeerCSS's <c>transparent</c>.</summary>
    [Parameter]
    public bool Transparent { get; set; }

    /// <summary>Stretches the shape across its flex row, BeerCSS's <c>max</c>.</summary>
    [Parameter]
    public bool Max { get; set; }

    /// <summary>Sizes the shape with BeerCSS's <c>small-width</c> helper.</summary>
    [Parameter]
    public bool SmallWidth { get; set; }

    /// <summary>Sizes the shape with BeerCSS's <c>small-height</c> helper.</summary>
    [Parameter]
    public bool SmallHeight { get; set; }

    /// <summary>Adds BeerCSS's <c>medium-space</c>, the gap a shape inside a chip leaves around itself.</summary>
    [Parameter]
    public bool MediumSpace { get; set; }

    protected override string CssClass => new CssBuilder()
        .AddClass("shape")
        .AddClass(ShapeType)
        .AddClass(Size.ToCssClass())
        .AddClass(Rotate.ToCssClass())
        .AddClass("transparent", Transparent)
        .AddClass("max", Max)
        .AddClass("small-width", SmallWidth)
        .AddClass("small-height", SmallHeight)
        .AddClass("medium-space", MediumSpace)
        .ToString();
}
