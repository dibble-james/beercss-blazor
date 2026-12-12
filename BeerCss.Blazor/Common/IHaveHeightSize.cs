namespace BeerCss.Blazor.Common;

/// <summary>
/// A component that takes BeerCSS's height helper.
/// </summary>
/// <remarks>
/// The component lists this interface on its <c>.razor.cs</c> partial. The source generator writes
/// the <c>[Parameter]</c>, the CSS class and the merge into <c>AdditionalAttributes</c>, so the
/// component never declares the parameter by hand.
/// </remarks>
[Variant(nameof(Height), Precedence = 80)]
public interface IHaveHeightSize
{
    /// <summary>
    /// BeerCSS's height helper: <c>small-height</c> is 12rem, <c>medium-height</c> 24rem and
    /// <c>large-height</c> 36rem. <see cref="HeightSize.Default"/> leaves the height alone.
    /// </summary>
    HeightSize Height { get; set; }
}
