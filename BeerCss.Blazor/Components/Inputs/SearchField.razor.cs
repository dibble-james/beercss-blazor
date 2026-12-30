namespace BeerCss.Blazor.Components.Inputs;

using BeerCss.Blazor.Common;
using Microsoft.AspNetCore.Components;

/// <summary>
/// A search field with results: BeerCSS's search form, with a results menu populated by
/// <c>SearchItems</c> after <c>DebounceInterval</c> and rendered with <c>ItemTemplate</c>.
/// <c>SelectedItem</c> is two-way bound, <c>FullScreen</c> expands the results menu into a full
/// search page and the size and rounding helpers shape the field.
/// </summary>
/// <remarks>
/// Both text inputs render the caller's placeholder, or <c>placeholder=" "</c> when the caller
/// gives none or an empty one, so the placeholder <c>beer.js</c> adds to an input without one does
/// nothing. See
/// <see href="https://dibble-james.github.io/beercss-blazor/?path=/custom/beercss-script-and-blazor">BeerCSS script and Blazor</see>
/// for who owns each element.
/// </remarks>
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
