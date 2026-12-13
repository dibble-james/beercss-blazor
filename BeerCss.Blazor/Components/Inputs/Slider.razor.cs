namespace BeerCss.Blazor.Components.Inputs;

using BeerCss.Blazor.Common;
using Microsoft.AspNetCore.Components;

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
