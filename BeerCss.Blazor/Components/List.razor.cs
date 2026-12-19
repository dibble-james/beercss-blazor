namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;
using Microsoft.AspNetCore.Components;

/// <summary>
/// A BeerCSS list: a <c>ul.list</c>, optionally bordered with <see cref="Border"/>, with its row
/// spacing from the spacing helper — <see cref="Space.None"/> by default, the list's own 2.5rem
/// rows.
/// </summary>
public partial class List : IHaveSpacing
{
    /// <summary>
    /// Spacing between the rows. <see cref="Space.None"/> is the height the list always had, so it
    /// keeps its 2.5rem rows.
    /// </summary>
    [Parameter]
    public Space Spacing { get; set; } = Space.None;
}
