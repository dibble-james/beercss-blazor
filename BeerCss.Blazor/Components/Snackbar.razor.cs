namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;

/// <summary>
/// A snackbar mounted by its <see cref="SnackbarProvider"/>: it shows when created, stays for
/// <see cref="Timeout"/>, and closes after the timeout, a click or a direct call to
/// <see cref="Close"/>. <see cref="OnClose"/> runs once after it finishes closing, so a caller can
/// mount a fresh snackbar the next time it is shown.
/// </summary>
public partial class Snackbar : IHaveColor, IHavePaletteColor
{
}
