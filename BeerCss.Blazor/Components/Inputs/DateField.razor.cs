namespace BeerCss.Blazor.Components.Inputs;

using BeerCss.Blazor.Common;

/// <summary>
/// A date, month, time or date-and-time input: the BeerCSS field around the <c>input</c> that
/// <see cref="Microsoft.AspNetCore.Components.Forms.InputDate{TValue}"/> builds, with the label,
/// help text, prefix, suffix and validation output that every other field gets.
/// </summary>
/// <remarks>
/// <para>
/// The field renders all four <see cref="Microsoft.AspNetCore.Components.Forms.InputDateType"/>
/// values. The inherited <c>Type</c> parameter maps <c>Date</c> to <c>type="date"</c>, the default,
/// <c>DateTimeLocal</c> to <c>type="datetime-local"</c>, <c>Month</c> to <c>type="month"</c> and
/// <c>Time</c> to <c>type="time"</c>.
/// </para>
/// <para>
/// <c>TValue</c> is one of the types <c>InputDate&lt;TValue&gt;</c> accepts — <c>DateTime</c>,
/// <c>DateTimeOffset</c>, <c>DateOnly</c> and <c>TimeOnly</c> — or a nullable form of one of them.
/// <c>TimeSpan</c> is not one of them, and the field throws for it: a time input binds to a
/// <c>TimeOnly</c>.
/// </para>
/// <code>
/// &lt;DateField TValue="TimeOnly" Type="InputDateType.Time" @bind-Value="_start" Label="Start" /&gt;
/// </code>
/// </remarks>
/// <typeparam name="TValue">
/// <c>DateTime</c>, <c>DateTimeOffset</c>, <c>DateOnly</c> or <c>TimeOnly</c>, or a nullable form of
/// one of them.
/// </typeparam>
[RootClassOnly]
public partial class DateField<TValue> : IHaveRounding, IHaveSize
{
}
