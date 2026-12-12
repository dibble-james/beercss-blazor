namespace BeerCss.Blazor.Tests.Generated;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Lists the same two families as <see cref="TwoFamilyComponent"/> in the opposite order, so a test
/// can show that <c>Precedence</c>, not the interface list, decides the class order.
/// </summary>
public partial class TwoFamilyReversed
    : ComponentBase, global::BeerCss.Blazor.Common.IHaveColor, global::BeerCss.Blazor.Common.IHaveTextColor
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object> AdditionalAttributes { get; set; } = new();
}
