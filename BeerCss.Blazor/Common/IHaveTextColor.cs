namespace BeerCss.Blazor.Common;

/// <summary>
/// A component that takes BeerCSS's text-colour helper.
/// </summary>
/// <remarks>
/// The component lists this interface on its <c>.razor.cs</c> partial. The source generator writes
/// the <c>[Parameter]</c>, the CSS class and the merge into <c>AdditionalAttributes</c>, so the
/// component never declares the parameter by hand.
/// </remarks>
[Variant(nameof(TextColor), Precedence = 10)]
public interface IHaveTextColor
{
    /// <summary>
    /// BeerCSS's text-colour helper. <see cref="TextColor.Default"/> leaves the text the colour it
    /// inherits, which is what an element without one of these classes already has.
    /// </summary>
    TextColor TextColor { get; set; }
}
