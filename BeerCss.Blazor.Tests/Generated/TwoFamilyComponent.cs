namespace BeerCss.Blazor.Tests.Generated;

using BeerCss.Blazor.Common;
using Microsoft.AspNetCore.Components;

/// <summary>
/// A test-only component that lists two families, so the generator has to write two parameters, one
/// class list and one merge. It renders nothing: the test calls <c>SetParametersAsync</c> and reads
/// the generated members, which is the code the generator owns.
/// </summary>
/// <remarks>
/// The second interface is written with its full name on purpose: a qualified base type has to be
/// recognised as a family, not skipped because the name is not a single identifier.
/// </remarks>
public partial class TwoFamilyComponent : ComponentBase, IHaveTextColor, global::BeerCss.Blazor.Common.IHaveColor
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object> AdditionalAttributes { get; set; } = new();
}
