namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;

/// <summary>
/// A BeerCSS icon: a Material Symbols ligature inside an <c>i</c>, optionally filled or sized.
/// Another font's icon, such as Font Awesome, is given by class on the icon instead, with the
/// ligature as a fallback. <see cref="Path"/> draws an SVG outline for a mark no ligature has
/// beside the content, where a <see cref="Badge"/> sits. The size and text-colour helpers apply.
/// </summary>
public partial class Icon : IHaveSize, IHaveTextColor
{
}
