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
/// <para>
/// The read-only text input is script-owned: it renders no <c>value</c>, and <c>beer.js</c> copies
/// the colour input's value into it at setup and on change. A value changed in code can wait for
/// the next script run. See
/// <see href="https://dibble-james.github.io/beercss-blazor/?path=/custom/beercss-script-and-blazor">BeerCSS script and Blazor</see>
/// for who owns each element.
/// </para>
/// </remarks>
[RootClassOnly]
public partial class ColorField : IHaveRounding, IHaveSize
{
}
