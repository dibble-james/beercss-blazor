namespace BeerCss.Blazor.Common;

/// <summary>A menu entry: its text and what choosing it does.</summary>
public abstract record MenuItem(string Text);

/// <summary>A menu entry that navigates to <paramref name="Href"/> when chosen; a null href keeps the current URI.</summary>
public record LinkMenuItem(string Text, string? Href) : MenuItem(Text);

/// <summary>A menu entry that runs <paramref name="OnClick"/> when chosen.</summary>
public record ActionMenuItem(string Text, Action OnClick) : MenuItem(Text);