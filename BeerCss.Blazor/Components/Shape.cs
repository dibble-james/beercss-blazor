namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;
using BlazorComponentUtilities;
using Microsoft.AspNetCore.Components;

public class Shape : CssClassInjector
{
    [Parameter, EditorRequired]
    public required string ShapeType { get; set; }

    /// <summary>
    /// Shape size. Null — the default — adds no class and keeps the module's bare 3.5rem <c>.shape</c>
    /// rule; each value names its size class, including <see cref="Size.Medium"/> for the 4.5rem shape.
    /// </summary>
    [Parameter]
    public Size? Size { get; set; }

    /// <summary>
    /// The size class. <see cref="SizeExtensions.ToCssClass"/> leaves <see cref="Common.Size.Medium"/> out
    /// because it is the base size of the components that use it; for a shape the bare element is the base,
    /// so every size names a class.
    /// </summary>
    private string SizeClass => Size switch
    {
        Common.Size.Tiny => "tiny",
        Common.Size.Small => "small",
        Common.Size.Medium => "medium",
        Common.Size.Large => "large",
        Common.Size.Extra => "extra",
        _ => string.Empty,
    };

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
        .AddClass(SizeClass)
        .AddClass(Rotate.ToCssClass())
        .AddClass("transparent", Transparent)
        .AddClass("max", Max)
        .AddClass("small-width", SmallWidth)
        .AddClass("small-height", SmallHeight)
        .AddClass("medium-space", MediumSpace)
        .ToString();
}
