namespace BeerCss.Blazor.Components.Dialogs;

/// <summary>
/// Holds the open dialogs and renders each in its own <c>dialog</c> element with the shared
/// <c>overlay</c> behind them. Every <see cref="Default"/>, <see cref="Modal"/> and
/// <see cref="Sheet"/> needs a provider above it. The provider renders the title in an
/// <c>h5</c>, the content inside a wrapping <c>div</c> unless <see cref="Dialog.RawContent"/> is
/// set, and the action <c>nav</c> when the dialog has one.
/// </summary>
public partial class DialogProvider
{
}
