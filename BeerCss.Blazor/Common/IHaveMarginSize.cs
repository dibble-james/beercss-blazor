namespace BeerCss.Blazor.Common;

/// <summary>
/// A component that takes BeerCSS's margin helper.
/// </summary>
/// <remarks>
/// The component lists this interface on its <c>.razor.cs</c> partial. The source generator writes
/// the <c>[Parameter]</c>, the CSS class and the merge into <c>AdditionalAttributes</c>, so the
/// component never declares the parameter by hand.
/// </remarks>
[Variant(nameof(Size), Precedence = 70)]
public interface IHaveMarginSize
{
    /// <summary>
    /// BeerCSS's margin helper. <see cref="MarginSize.Default"/> is the 1rem a bare
    /// <c>.margin</c> already applies, so it adds no class.
    /// </summary>
    MarginSize Size { get; set; }
}
