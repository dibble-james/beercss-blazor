namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;
using Microsoft.AspNetCore.Components;

public partial class List : IHaveSpacing
{
    /// <summary>
    /// Spacing between the rows. <see cref="Space.None"/> is the height the list always had, so it
    /// keeps its 2.5rem rows.
    /// </summary>
    [Parameter]
    public Space Spacing { get; set; } = Space.None;
}
