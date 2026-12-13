namespace BeerCss.Blazor.Components.Inputs;

using BeerCss.Blazor.Common;

/// <summary>
/// A hex colour bound to a <c>string</c>: the BeerCSS field around an <c>input type="color"</c>, with
/// the label, help text, prefix, suffix, size, rounding and validation output every other field gets.
/// </summary>
/// <remarks>
/// <para>
/// A BeerCSS colour field is two inputs, and this renders both. The stylesheet hides the colour input
/// — <c>opacity: 0</c>, stretched over the field — so the field itself is the click target and the
/// native swatch is never drawn, and <c>beer.js</c> mirrors the chosen value into the read-only text
/// input that follows it. Without that second input the field would show nothing at all.
/// </para>
/// <para>
/// The value is the hex string the input holds, <c>#rrggbb</c> in a browser. <c>Disabled</c> sets
/// <c>disabled</c> on the colour input, which is what dims the field.
/// </para>
/// <code>
/// &lt;ColorField @bind-Value="_brand" Label="Brand colour" HelpText="Any hex value." /&gt;
/// </code>
/// </remarks>
[RootClassOnly]
public partial class ColorField : IHaveRounding, IHaveSize
{
}
