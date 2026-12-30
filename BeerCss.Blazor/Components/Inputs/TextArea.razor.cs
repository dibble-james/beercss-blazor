namespace BeerCss.Blazor.Components.Inputs;

using BeerCss.Blazor.Common;

/// <summary>
/// A multi-line text field bound to a string: BeerCSS's <c>field</c> around Blazor's
/// <c>InputTextArea</c>, with label, help text, prefix, suffix, validation output, size and
/// rounding like the other fields.
/// </summary>
/// <remarks>
/// <c>beer.js</c> adds <c>placeholder=" "</c> when the textarea has none, and writes an inline
/// <c>block-size</c> after setup and each input outside Chrome for Windows, Linux and Android. The
/// field renders <c>placeholder=" "</c> itself when the caller gives none (or an empty one), so
/// Blazor owns that attribute. A caller <c>style</c> can be replaced by a later re-render that changes it. See
/// <see href="https://dibble-james.github.io/beercss-blazor/?path=/custom/beercss-script-and-blazor">BeerCSS script and Blazor</see>
/// for who owns each element.
/// </remarks>
[RootClassOnly]
public partial class TextArea : IHaveRounding, IHaveSize
{
}
