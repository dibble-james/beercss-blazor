namespace BeerCss.Blazor.Components.Inputs;

using BeerCss.Blazor.Common;

/// <summary>
/// A single-line text field bound to a string: BeerCSS's <c>field</c> around Blazor's
/// <c>InputText</c>, with label, help text, prefix, suffix, validation output, size and rounding
/// like the other fields. <c>Disabled</c> sets <c>disabled</c> on the input.
/// </summary>
/// <remarks>
/// <c>beer.js</c> adds <c>placeholder=" "</c> to an input that has no placeholder. The field renders
/// that placeholder itself when the caller gives none (or an empty one), so Blazor owns the
/// attribute and the script leaves it alone. See
/// <see href="https://dibble-james.github.io/beercss-blazor/?path=/custom/beercss-script-and-blazor">BeerCSS script and Blazor</see>
/// for who owns each element.
/// </remarks>
[RootClassOnly]
public partial class TextField : IHaveRounding, IHaveSize
{
}
