namespace BeerCss.Blazor.Components.Inputs;

using BeerCss.Blazor.Common;
using Microsoft.AspNetCore.Components;

/// <summary>
/// A range slider bound to a number: BeerCSS's <c>slider</c> label around Blazor's
/// <c>InputNumber&lt;T&gt;</c>, with <c>Min</c>, <c>Max</c>, <c>Step</c>, an optional value
/// indicator, inset content and help text. <see cref="NoField"/> draws the bare slider without
/// the surrounding field. <see cref="Size"/> defaults to <c>Size.Tiny</c>, the thin 1rem track;
/// <c>Size.Medium</c> adds BeerCSS's <c>medium</c> track, which the size helper cannot name.
/// </summary>
/// <remarks>
/// <c>beer.js</c> writes the slider label's whole inline style with the track variables
/// (<c>--_start</c>, <c>--_end</c>, <c>--_value1</c>, <c>--_value2</c>) and recalculates it on user
/// input or a DOM insertion. A value changed in code can lag until then. See
/// <see href="https://dibble-james.github.io/beercss-blazor/?path=/custom/beercss-script-and-blazor">BeerCSS script and Blazor</see>
/// for who owns each element.
/// </remarks>
[RootClassOnly]
public partial class Slider<T> : IHaveSize
{
    /// <summary>
    /// Size. Defaults to <see cref="Size.Tiny"/> because this slider has always been the thin track;
    /// it is the one default the generator does not know.
    /// </summary>
    [Parameter]
    public Size Size { get; set; } = Size.Tiny;
}
