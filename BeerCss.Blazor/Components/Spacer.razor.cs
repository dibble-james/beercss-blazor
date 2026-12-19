namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;
using Microsoft.AspNetCore.Components;

/// <summary>
/// A flexible spacer: a <c>div</c> taking BeerCSS's spacing helper as a block size, optionally
/// <see cref="Max"/> to fill the free space of a flex row. Give it <see cref="ChildContent"/> to
/// wrap content inside it; pass <c>Spacing="Space.Default"</c> with content to leave out the
/// spacer's default <c>no-space</c>.
/// </summary>
public partial class Spacer : IHaveSpacing
{
    /// <summary>
    /// The block size of the gap. <see cref="Space.None"/> draws no height, so a spacer with no
    /// spacing takes no room.
    /// </summary>
    [Parameter]
    public Space Spacing { get; set; } = Space.None;
}
