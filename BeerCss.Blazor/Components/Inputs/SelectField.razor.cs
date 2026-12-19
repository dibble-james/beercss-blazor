namespace BeerCss.Blazor.Components.Inputs;

using BeerCss.Blazor.Common;

/// <summary>
/// A select bound to <typeparamref name="TValue"/>: BeerCSS's field around Blazor's
/// <c>InputSelect&lt;TValue&gt;</c>, with label, help text, prefix, suffix, validation output, size
/// and rounding like the other fields. <see cref="NoArrow"/> leaves off its
/// <c>arrow_drop_down</c> icon, for a select the site shows bare.
/// </summary>
[RootClassOnly]
public partial class SelectField<TValue> : IHaveRounding, IHaveSize
{
}
