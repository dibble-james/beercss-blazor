namespace BeerCss.Blazor.Components.Dialogs;

using System.Diagnostics.CodeAnalysis;

/// <summary>
/// BeerCSS's standard dialog: a title, content and an optional action nav, rendered inside its
/// <see cref="DialogProvider"/>. <see cref="FullScreen"/> adds BeerCSS's <c>max</c> to fill the
/// screen.
/// </summary>
// `Default` is the public name of the dialog component, taken from its Razor file name.
[SuppressMessage(
    "Naming",
    "CA1716:Identifiers should not match keywords",
    Justification = "The component's public name is its Razor file name.")]
public partial class Default
{
}
