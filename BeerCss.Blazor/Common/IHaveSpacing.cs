namespace BeerCss.Blazor.Common;

/// <summary>
/// A component that takes BeerCSS's spacing helper.
/// </summary>
/// <remarks>
/// The component lists this interface on its <c>.razor.cs</c> partial. The source generator writes
/// the <c>[Parameter]</c>, the CSS class and the merge into <c>AdditionalAttributes</c>; a component
/// whose default differs from <see cref="Space.Small"/> declares the parameter itself, as
/// <c>List</c>, <c>Spacer</c> and <c>Navigation</c> do.
/// </remarks>
[Variant(nameof(Spacing), Precedence = 60)]
public interface IHaveSpacing
{
    /// <summary>
    /// BeerCSS's spacing helper. What a value draws depends on the element: on a spacer a size is a
    /// block size, on a grid it is the gap, on a list the row height and on a table the cell padding.
    /// <see cref="Space.Small"/> is the class a bare <c>.space</c> carries. <see cref="Space.Default"/>
    /// adds no class and keeps the element's own gap or padding; <c>Navigation</c> defaults to it.
    /// </summary>
    Space Spacing { get; set; }
}
