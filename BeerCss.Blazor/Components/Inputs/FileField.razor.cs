namespace BeerCss.Blazor.Components.Inputs;

using BeerCss.Blazor.Common;

/// <summary>
/// A file upload field: BeerCSS's field around Blazor's <c>InputFile</c>, with a read-only text
/// input beside the hidden file input that <c>beer.js</c> mirrors the chosen file's name into, plus
/// optional label, help text, prefix, suffix, progress state, size and rounding.
/// </summary>
/// <remarks>
/// The read-only text input is script-owned: it renders no <c>value</c>, and <c>beer.js</c> copies
/// the chosen file names into it and clears it when no file is selected. <see cref="FileName"/> is
/// set by the change handler and kept for callers; it is not rendered. See
/// <see href="https://dibble-james.github.io/beercss-blazor/?path=/custom/beercss-script-and-blazor">BeerCSS script and Blazor</see>
/// for who owns each element.
/// </remarks>
[RootClassOnly]
public partial class FileField : IHaveRounding, IHaveSize
{
}
