namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;
using Microsoft.AspNetCore.Components;

public partial class Spacer : IHaveSpacing
{
    /// <summary>
    /// The block size of the gap. <see cref="Space.None"/> draws no height, so a spacer with no
    /// spacing takes no room.
    /// </summary>
    [Parameter]
    public Space Spacing { get; set; } = Space.None;
}
