namespace BeerCss.Blazor.Components.Inputs;

using BeerCss.Blazor.Common;

/// <summary>
/// A numeric field bound to <typeparamref name="TValue"/>: BeerCSS's <c>field</c> around Blazor's
/// <c>InputNumber&lt;TValue&gt;</c>, with label, help text, prefix, suffix, validation output, size
/// and rounding like the other fields.
/// </summary>
/// <remarks>
/// <c>beer.js</c> adds <c>placeholder=" "</c> when the input has none, and sets the <c>value</c>
/// property of an empty number input to <c>""</c> at setup. The field renders <c>placeholder=" "</c>
/// itself when the caller gives none (or an empty one), so Blazor owns that attribute and the
/// script leaves it alone. See
/// <see href="https://dibble-james.github.io/beercss-blazor/?path=/custom/beercss-script-and-blazor">BeerCSS script and Blazor</see>
/// for who owns each element.
/// </remarks>
[RootClassOnly]
public partial class NumberField<TValue> : IHaveRounding, IHaveSize
{
}
