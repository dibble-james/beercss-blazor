namespace BeerCss.Blazor.Common;

/// <summary>
/// A component that takes BeerCSS's elevation helper.
/// </summary>
/// <remarks>
/// The component lists this interface on its <c>.razor.cs</c> partial. The source generator writes
/// the <c>[Parameter]</c>, the CSS class and the merge into <c>AdditionalAttributes</c>, so the
/// component never declares the parameter by hand.
/// </remarks>
[Variant(nameof(Elevation), Precedence = 40)]
public interface IHaveElevation
{
    /// <summary>
    /// BeerCSS's elevation helper. <see cref="Elevation.NoElevate"/> adds no class.
    /// </summary>
    Elevation Elevation { get; set; }
}
