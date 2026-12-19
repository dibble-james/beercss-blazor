namespace BeerCss.Blazor.Components.Inputs;

using BeerCss.Blazor.Common;

/// <summary>
/// A single-line text field bound to a string: BeerCSS's <c>field</c> around Blazor's
/// <c>InputText</c>, with label, help text, prefix, suffix, validation output, size and rounding
/// like the other fields. <c>Disabled</c> sets <c>disabled</c> on the input.
/// </summary>
[RootClassOnly]
public partial class TextField : IHaveRounding, IHaveSize
{
}
