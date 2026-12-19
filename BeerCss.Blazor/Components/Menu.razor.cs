namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;

/// <summary>
/// A trigger button with BeerCSS's <c>menu</c> popup. The popup's items are given as
/// <see cref="MenuItems"/> — a <see cref="LinkMenuItem"/> navigates and an
/// <see cref="ActionMenuItem"/> runs its delegate — or as arbitrary markup in
/// <see cref="MenuContent"/>, which replaces the list.
/// <para>
/// BeerCSS positions the popup absolutely, so an open one is drawn outside the button's box, over
/// whatever follows it. <see cref="PopupRoom"/> leaves that room in the flow — a
/// <c>margin-block-end</c> below the button, or a <c>margin-block-start</c> when
/// <see cref="Vertical"/> is <see cref="VerticalPosition.Top"/>, the side the popup opens
/// towards — and is only written while the menu is <see cref="Active"/>, because a closed popup
/// takes no space. It takes any CSS length, since how tall the popup is depends on how many items
/// it holds.
/// </para>
/// <para>
/// <see cref="Active"/> itself is BeerCSS's <c>active</c> class, the state <c>beer.js</c> toggles on
/// click, so a menu can be open before anyone has clicked it; a menu with neither renders closed
/// and reserves nothing. <see cref="Unstyled"/> drops the trigger's <c>button</c> class,
/// <see cref="PopupColor"/> paints the popup without painting the trigger, and
/// <see cref="Rounding"/> rounds the trigger. <see cref="Nested"/> renders only the popup, for a
/// menu inside another menu's content, and takes the same popup parameters including
/// <see cref="PopupColor"/>.
/// </para>
/// </summary>
public partial class Menu : IHaveColor, IHaveElevation, IHaveRounding, IHaveSize, IHavePaletteColor
{
}
