namespace BeerCss.Blazor.Tests.Generated;

using BeerCss.Blazor.Common;
using Microsoft.AspNetCore.Components;

/// <summary>Declares the property the marked family below inherits.</summary>
public interface IHaveBaseColor
{
    Color Color { get; set; }
}

/// <summary>
/// A family whose property comes from <see cref="IHaveBaseColor"/>, so the lookup has to search the
/// base interfaces and not only the marked one.
/// </summary>
[Variant(nameof(Color), Precedence = 20)]
public interface IHaveInheritedColor : IHaveBaseColor
{
}

/// <summary>A test-only component that lists the family with the inherited property.</summary>
public partial class InheritedPropertyComponent : ComponentBase, IHaveInheritedColor
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object> AdditionalAttributes { get; set; } = new();
}
