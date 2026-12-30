namespace BeerCss.Blazor.Components.Inputs;

/// <summary>
/// Gives the field inputs the <c>placeholder=" "</c> BeerCSS expects when the caller sets no
/// placeholder, so Blazor writes the attribute and <c>beer.js</c> leaves it alone.
/// </summary>
internal static class FieldPlaceholder
{
    public static IReadOnlyDictionary<string, object> WithDefault(
        IReadOnlyDictionary<string, object>? attributes)
    {
        if (HasPlaceholder(attributes))
        {
            return attributes!;
        }

        var copy = attributes is not null
            ? new Dictionary<string, object>(attributes)
            : new Dictionary<string, object>();

        copy["placeholder"] = " ";
        return copy;
    }

    public static string ValueOrDefault(IReadOnlyDictionary<string, object>? attributes) =>
        HasPlaceholder(attributes)
            ? attributes!["placeholder"].ToString()!
            : " ";

    private static bool HasPlaceholder(IReadOnlyDictionary<string, object>? attributes) =>
        attributes is not null
        && attributes.TryGetValue("placeholder", out var placeholder)
        && !string.IsNullOrEmpty(placeholder?.ToString());
}
