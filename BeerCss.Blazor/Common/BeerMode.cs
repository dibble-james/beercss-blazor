namespace BeerCss.Blazor.Common;

/// <summary>
/// Which of a theme's two variants <c>Beer</c> renders.
/// </summary>
/// <remarks>
/// A <see cref="BeerTheme"/> is one palette, not a mode; say which variant of it you want here.
/// <see cref="System"/> follows the operating system's <c>prefers-color-scheme</c> with the CSS
/// <c>Beer</c> writes into the page head, so it also works on pages without Blazor interactivity.
/// </remarks>
public enum BeerMode
{
    /// <summary>The default. Renders the <c>light</c> class and the <see cref="BeerTheme"/> passed as the theme.</summary>
    Light,

    /// <summary>Renders the <c>dark</c> class and the <c>DarkTheme</c>, falling back to the built-in <see cref="BeerTheme.Dark"/>.</summary>
    Dark,

    /// <summary>
    /// Renders the <c>system</c> class and follows <c>prefers-color-scheme</c>: the light
    /// <see cref="BeerTheme"/> normally, and the <c>DarkTheme</c> while the operating system
    /// prefers dark. Changes to the preference apply live, without a reload or JavaScript.
    /// </summary>
    System,
}
