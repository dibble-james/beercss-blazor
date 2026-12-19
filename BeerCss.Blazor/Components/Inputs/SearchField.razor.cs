namespace BeerCss.Blazor.Components.Inputs;

using BeerCss.Blazor.Common;
using Microsoft.AspNetCore.Components;

/// <summary>
/// A search field with results: BeerCSS's search form, with a results menu populated by
/// <c>SearchItems</c> after <c>DebounceInterval</c> and rendered with <c>ItemTemplate</c>.
/// <c>SelectedItem</c> is two-way bound, <c>FullScreen</c> expands the results menu into a full
/// search page and the size and rounding helpers shape the field.
/// </summary>
[RootClassOnly]
public partial class SearchField<TSearchResult> : IHaveRounding, IHaveSize
{
    /// <summary>
    /// Corner rounding. Defaults to <see cref="Rounding.Round"/> because this field has always
    /// been fully rounded; it is the one default the generator does not know.
    /// </summary>
    [Parameter]
    public Rounding Rounding { get; set; } = Rounding.Round;
}
