namespace BeerCss.Blazor.Components.Inputs;

using BeerCss.Blazor.Common;
using Microsoft.AspNetCore.Components;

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
