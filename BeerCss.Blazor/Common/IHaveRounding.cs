namespace BeerCss.Blazor.Common;

/// <summary>
/// A component that takes BeerCSS's corner-rounding helper.
/// </summary>
/// <remarks>
/// The component lists this interface on its <c>.razor.cs</c> partial. The source generator writes
/// the <c>[Parameter]</c>, the CSS class and the merge into <c>AdditionalAttributes</c>, so the
/// component never declares the parameter by hand.
/// </remarks>
[Variant(nameof(Rounding), Precedence = 30)]
public interface IHaveRounding
{
    /// <summary>
    /// Corner rounding, covering every v5 combination. <see cref="Rounding.LeftRound"/> and
    /// <see cref="Rounding.RightRound"/> are for the edge buttons of a <c>Group</c>.
    /// <see cref="Rounding.Default"/> adds no class.
    /// </summary>
    Rounding Rounding { get; set; }
}
