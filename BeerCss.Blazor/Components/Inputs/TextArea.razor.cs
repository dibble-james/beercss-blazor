namespace BeerCss.Blazor.Components.Inputs;

using BeerCss.Blazor.Common;

/// <summary>
/// A multi-line text field bound to a string: BeerCSS's <c>field</c> around Blazor's
/// <c>InputTextArea</c>, with label, help text, prefix, suffix, validation output, size and
/// rounding like the other fields.
/// </summary>
[RootClassOnly]
public partial class TextArea : IHaveRounding, IHaveSize
{
}
