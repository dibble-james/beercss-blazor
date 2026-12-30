namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;

/// <summary>
/// A BeerCSS progress bar: a native <c>progress</c> element at a percentage, or an indeterminate bar
/// when nothing is set. The text-colour helper tints it, and <see cref="Circle"/>, <see cref="Wavy"/>,
/// <see cref="Size"/> and <see cref="Max"/> shape it.
/// </summary>
/// <remarks>
/// <c>beer.js</c> writes the inline <c>--_value</c> style on the <c>progress</c> element outside
/// Chrome for Windows, Linux and Android. On macOS Chrome an indeterminate circle gets
/// <c>--_value: 0</c> over the stylesheet's fallback of 50 and can show an empty circle; the
/// <c>value</c> attribute stays omitted so assistive technology sees an indeterminate bar. A caller
/// <c>style</c> can be replaced by a later re-render that changes it. See
/// <see href="https://dibble-james.github.io/beercss-blazor/?path=/custom/beercss-script-and-blazor">BeerCSS script and Blazor</see>
/// for who owns each element.
/// </remarks>
public partial class Progress : IHaveTextColor
{
}
