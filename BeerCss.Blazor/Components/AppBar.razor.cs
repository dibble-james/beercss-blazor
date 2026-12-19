namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;

/// <summary>
/// The page's app bar. By default it renders BeerCSS's top app bar — a <c>primary-container</c>
/// <c>header</c> holding a <c>nav</c> — and with <see cref="Position"/> set to
/// <see cref="AppBarPosition.Bottom"/> it renders the same bar on the page's <c>footer</c>.
/// <para>
/// Only the element changes: BeerCSS's page grid gives <c>header</c> and <c>footer</c> their own
/// rows, with <c>footer</c> below <c>main</c> and a taller minimum height, so the placement is
/// the element rather than a class. The bottom navigation is a different thing: it is
/// <see cref="NavBar"/>'s <c>nav.bottom</c>.
/// </para>
/// <para>
/// The built-in nav is built from <see cref="BackUri"/>, <see cref="Headline"/> and
/// <see cref="IconUri"/>: a back button takes the left when <see cref="BackUri"/> is set, the
/// headline is a title left-aligned after it, and the icon is the bar's mark, centred in the bar
/// on both axes out of the row of controls so neither the button nor the title can push it off
/// centre. Given <see cref="ChildContent"/> instead, a bar replaces the built-in nav and renders
/// the caller's markup directly inside the <c>header</c> or <c>footer</c>.
/// </para>
/// <para>
/// <see cref="Floating"/> renders BeerCSS's other shell: a fixed <c>header</c> over the content,
/// with the caller's own bar inside its <c>margin</c> wrapper. Its own parameters do not apply
/// there — the floating bar is the caller's, always the <c>header</c>, with no
/// <c>primary-container</c> fill — and <see cref="Transparent"/>, <see cref="CenterAlign"/> and
/// <see cref="Min"/> add the modifiers beercss.com's header carries.
/// </para>
/// <para>
/// Colour comes from the colour helper and <see cref="Fill"/> adds BeerCSS's <c>fill</c>. A
/// custom-content bar starts with no colour class, while the built-in bar keeps its
/// <c>primary-container</c> unless <see cref="Fill"/> or <see cref="Color"/> replaces it.
/// </para>
/// </summary>
public partial class AppBar : IHaveColor
{
}
