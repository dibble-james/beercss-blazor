namespace BeerCss.Blazor.Common;

/// <summary>
/// A component that takes BeerCSS's colour helper.
/// </summary>
/// <remarks>
/// The component lists this interface on its <c>.razor.cs</c> partial. The source generator writes
/// the <c>[Parameter]</c>, the CSS class and the merge into <c>AdditionalAttributes</c>, so the
/// component never declares the parameter by hand.
/// </remarks>
[Variant(nameof(Color), Precedence = 20)]
public interface IHaveColor
{
    /// <summary>
    /// BeerCSS's colour helper. <see cref="Color.Default"/> leaves the element the colours it
    /// inherits, which is what an element without one of these classes already has.
    /// </summary>
    Color Color { get; set; }
}
