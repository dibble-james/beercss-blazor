namespace BeerCss.Blazor.Components;

/// <summary>
/// Groups fields inside a native <c>fieldset</c>, with a <c>legend</c> when <see cref="Legend"/> is
/// supplied.
/// </summary>
/// <remarks>
/// <para>
/// BeerCSS styles the two elements and nothing else: its summary lists no helper for <c>fieldset</c>
/// or <c>legend</c>, and the 5.0.3 stylesheet only gives the fieldset its border, padding and
/// rounding, pulls the legend into that border and drops the top margin of the element after it. So
/// the component adds no class of its own, and a <c>class</c> in the markup reaches the element
/// untouched.
/// </para>
/// <para>
/// There is no <c>Disabled</c> or <c>HelpText</c> parameter, because BeerCSS has no rule for either
/// on a fieldset. A <c>disabled</c> attribute is still worth putting in the markup: disabling a
/// fieldset disables the controls inside it, which is the element's own behaviour rather than a
/// class.
/// </para>
/// <code>
/// &lt;Fieldset Legend="Contact details"&gt;
///     &lt;TextField @bind-Value="_first" Label="First name" /&gt;
/// &lt;/Fieldset&gt;
/// </code>
/// </remarks>
public partial class Fieldset
{
}
