namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;

/// <summary>
/// A BeerCSS badge, positioned in a corner of its parent — which needs <c>position: relative</c> —
/// or in the flow with <c>None</c>. It takes the colour and text-colour helpers, so a badge can be
/// <c>primary</c> or <c>primary-container</c> without a raw class, and a border badge
/// <c>primary-border</c> with <c>primary-text</c>. <see cref="Border"/>, <see cref="Circle"/>,
/// <see cref="Square"/> and <see cref="Min"/> change its shape.
/// </summary>
public partial class Badge : IHaveColor, IHaveTextColor, IHaveRounding
{
}
