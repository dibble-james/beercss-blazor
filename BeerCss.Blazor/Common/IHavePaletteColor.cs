namespace BeerCss.Blazor.Common;

/// <summary>
/// A component that takes one of BeerCSS's palette colours.
/// </summary>
/// <remarks>
/// The component lists this interface on its <c>.razor.cs</c> partial. The source generator writes
/// the <c>[Parameter]</c>, the CSS class and the merge into <c>AdditionalAttributes</c>, so the
/// component never declares the parameter by hand. The parameter is called <c>Palette</c> rather than
/// <c>PaletteColor</c>, so a caller writes the type once: <c>Palette="PaletteColor.Yellow4"</c>.
/// </remarks>
[Variant(nameof(Palette), Precedence = 90)]
public interface IHavePaletteColor
{
    /// <summary>
    /// One of BeerCSS's palette colours — a hue and a shade, such as
    /// <see cref="PaletteColor.Yellow4"/>, or a plain hue such as <see cref="PaletteColor.Red"/>.
    /// <see cref="PaletteColor.Default"/> paints nothing, which is what an element without one of
    /// these classes already has.
    /// </summary>
    PaletteColor Palette { get; set; }
}
