namespace BeerCss.Blazor.Components;

/// <summary>
/// BeerCSS's two page navigations from one component: the rail the page grid sets beside
/// <c>main</c> (<c>nav.m.l.left</c>, with a header whose button expands and collapses it) and the
/// mobile bar below it (<c>nav.s.bottom</c>).
/// <para>
/// <see cref="ChildContent"/> is the rail's items, and the mobile bar shows them too unless
/// <see cref="BottomContent"/> gives it a list of its own — how beercss.com's home page has an
/// index of sections above and five destinations below. <see cref="Expanded"/> starts the rail at
/// BeerCSS's <c>max</c>, the wide rail with its labels, instead of the <c>min</c> the header's
/// button expands it from, and <see cref="Scroll"/> keeps an index taller than the viewport
/// inside it. Both are the rail's alone: the bar has one shape. Unmatched attributes land on the
/// rail, which is where a page's <c>id</c> belongs; the mobile bar takes its own id through
/// <see cref="BarId"/>.
/// </para>
/// </summary>
public partial class NavBar
{
}
