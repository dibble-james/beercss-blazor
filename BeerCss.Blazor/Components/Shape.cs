namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;
using BlazorComponentUtilities;
using Microsoft.AspNetCore.Components;

/// <summary>
/// A BeerCSS shape. It adds its shape class and size by rewriting the one literal element put
/// inside it:
/// <c>&lt;Shape ShapeType="@ShapeTypes.Puffy" Size="Size.Medium"&gt;&lt;div&gt;&lt;/div&gt;&lt;/Shape&gt;</c>.
/// The class goes on the first top-level element, so keep exactly one element in there; when that
/// is not possible, put the class on the element yourself, such as
/// <c>&lt;div class="medium shape puffy"&gt;&lt;/div&gt;</c>.
/// <para>
/// The child has to arrive as markup, because there is nothing else to rewrite: a child component
/// is a frame with no markup of its own, and an element built with <c>OpenElement</c> is element
/// frames rather than markup. Both throw an <c>InvalidOperationException</c> naming the component
/// and the class it wanted, as does plain text; a fragment built with <c>AddMarkupContent</c>
/// works.
/// </para>
/// <para>
/// <see cref="Size"/> is nullable: unset adds no size class (the bare 3.5rem shape), while
/// <see cref="Common.Size.Small"/>, <see cref="Common.Size.Medium"/>, <see cref="Common.Size.Large"/>
/// and <see cref="Common.Size.Extra"/> add their matching classes, including <c>medium</c> for the
/// 4.5rem shape. Shape is the only component that rewrites its child: <c>Wave</c> and <c>Ripple</c>
/// are parameters on <see cref="Buttons.Button"/> and <see cref="Chip"/>, and a class on anything
/// else.
/// </para>
/// </summary>
public class Shape : CssClassInjector
{
    /// <summary>The shape class, one of the <see cref="ShapeTypes"/> values, such as <see cref="ShapeTypes.Puffy"/>.</summary>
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
