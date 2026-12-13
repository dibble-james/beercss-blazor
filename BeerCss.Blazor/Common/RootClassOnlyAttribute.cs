namespace BeerCss.Blazor.Common;

/// <summary>
/// Marks a component whose merged class belongs to its root element only: the generator writes the
/// caller's <c>class</c> and the family variants to a <c>RootClass</c> property and keeps them out of
/// <c>AdditionalAttributes</c>, which the inner elements receive.
/// </summary>
/// <remarks>
/// A field renders Blazor's <c>InputBase</c>, which writes <c>AdditionalAttributes</c> on the inner
/// <c>input</c> as well as on the field. Without this marker, a helper class on the field would style
/// the <c>input</c> too. The component's markup puts <c>RootClass</c> on the element that carries its
/// own class; every other attribute still reaches the <c>input</c>.
/// </remarks>
[AttributeUsage(AttributeTargets.Class)]
public sealed class RootClassOnlyAttribute : Attribute
{
}
