namespace BeerCss.Blazor.Components.Inputs;

using BeerCss.Blazor.Common;

/// <summary>
/// A file upload field: BeerCSS's field around Blazor's <c>InputFile</c>, with a read-only text
/// input beside the hidden file input that <c>beer.js</c> mirrors the chosen file's name into, plus
/// optional label, help text, prefix, suffix, progress state, size and rounding.
/// </summary>
[RootClassOnly]
public partial class FileField : IHaveRounding, IHaveSize
{
}
