namespace BeerCss.Blazor.Common;

/// <summary>
/// A component that takes BeerCSS's spacing helper.
/// </summary>
/// <remarks>
/// The component lists this interface on its <c>.razor.cs</c> partial. The source generator writes
/// the <c>[Parameter]</c>, the CSS class and the merge into <c>AdditionalAttributes</c>, so the
/// component never declares the parameter by hand.
/// </remarks>
[Variant(nameof(Spacing), Precedence = 60)]
public interface IHaveSpacing
{
    /// <summary>
    /// BeerCSS's spacing helper. What a value draws depends on the element: on a spacer a size is a
    /// block size, on a grid it is the gap, on a list the row height and on a table the cell padding.
    /// <see cref="Space.Small"/> is the class a bare <c>.space</c> carries.
    /// </summary>
    Space Spacing { get; set; }
}
