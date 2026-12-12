namespace BeerCss.Blazor.Common;

/// <summary>
/// A component that takes BeerCSS's size helper.
/// </summary>
/// <remarks>
/// The component lists this interface on its <c>.razor.cs</c> partial. The source generator writes
/// the <c>[Parameter]</c>, the CSS class and the merge into <c>AdditionalAttributes</c>, so the
/// component never declares the parameter by hand.
/// </remarks>
[Variant(nameof(Size), Precedence = 50)]
public interface IHaveSize
{
    /// <summary>
    /// BeerCSS's size helper. <see cref="Size.Medium"/> adds no class, because it is the size the
    /// element already has.
    /// </summary>
    Size Size { get; set; }
}
