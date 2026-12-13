namespace BeerCss.Blazor.Tests.Generated;

using BeerCss.Blazor.Common;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

/// <summary>
/// A test-only component that opts out of the merge into <c>AdditionalAttributes</c>, so the
/// generator has to write the merged class to <c>RootClass</c> and drop it from the attributes.
/// </summary>
[RootClassOnly]
public partial class RootClassOnlyComponent : ComponentBase, IHaveColor
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object> AdditionalAttributes { get; set; } = new();

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, "div");
        builder.AddAttribute(1, "class", RootClass);
        builder.CloseElement();
    }
}
