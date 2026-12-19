namespace BeerCss.Blazor.Components.Inputs;

using BeerCss.Blazor.Common;

/// <summary>
/// A numeric field bound to <typeparamref name="TValue"/>: BeerCSS's <c>field</c> around Blazor's
/// <c>InputNumber&lt;TValue&gt;</c>, with label, help text, prefix, suffix, validation output, size
/// and rounding like the other fields.
/// </summary>
[RootClassOnly]
public partial class NumberField<TValue> : IHaveRounding, IHaveSize
{
}
