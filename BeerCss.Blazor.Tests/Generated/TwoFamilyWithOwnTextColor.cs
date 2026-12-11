namespace BeerCss.Blazor.Tests.Generated;

using BeerCss.Blazor.Common;
using Microsoft.AspNetCore.Components;

/// <summary>
/// A test-only component that declares one of its two families by hand, so the generator has to
/// skip that property and still write the other one and the joined class list.
/// </summary>
public partial class TwoFamilyWithOwnTextColor : ComponentBase, IHaveTextColor, global::BeerCss.Blazor.Common.IHaveColor
{
    [Parameter]
    public TextColor TextColor { get; set; } = TextColor.Black;

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object> AdditionalAttributes { get; set; } = new();
}
