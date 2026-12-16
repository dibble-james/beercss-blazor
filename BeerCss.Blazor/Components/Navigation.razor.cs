namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;
using Microsoft.AspNetCore.Components;

public partial class Navigation : IHaveColor, IHaveRounding, IHaveSize, IHaveSpacing
{
    /// <summary>
    /// The gap between the items. <see cref="Space.Default"/> keeps the nav's own 1rem gap;
    /// <see cref="Space.Large"/> is the site's <c>large-space</c> 2rem gap.
    /// </summary>
    [Parameter]
    public Space Spacing { get; set; } = Space.Default;
}
