namespace BeerCss.Blazor.Common;

using System.Globalization;
using System.Text;

public class BeerTheme
{
    public required string Primary { get; init; }
    public required string OnPrimary { get; init; }
    public required string PrimaryContainer { get; init; }
    public required string OnPrimaryContainer { get; init; }
    public required string Secondary { get; init; }
    public required string OnSecondary { get; init; }
    public required string SecondaryContainer { get; init; }
    public required string OnSecondaryContainer { get; init; }
    public required string Tertiary { get; init; }
    public required string OnTertiary { get; init; }
    public required string TertiaryContainer { get; init; }
    public required string OnTertiaryContainer { get; init; }
    public required string Error { get; init; }
    public required string OnError { get; init; }
    public required string ErrorContainer { get; init; }
    public required string OnErrorContainer { get; init; }
    public required string Background { get; init; }
    public required string OnBackground { get; init; }
    public required string Surface { get; init; }
    public required string OnSurface { get; init; }
    public required string SurfaceVariant { get; init; }
    public required string OnSurfaceVariant { get; init; }
    public required string Outline { get; init; }
    public required string OutlineVariant { get; init; }
    public required string Shadow { get; init; }
    public required string Scrim { get; init; }
    public required string InverseSurface { get; init; }
    public required string InverseOnSurface { get; init; }
    public required string InversePrimary { get; init; }
    public required string SurfaceDim { get; init; }
    public required string SurfaceBright { get; init; }
    public required string SurfaceContainerLowest { get; init; }
    public required string SurfaceContainerLow { get; init; }
    public required string SurfaceContainer { get; init; }
    public required string SurfaceContainerHigh { get; init; }
    public required string SurfaceContainerHighest { get; init; }
    public string Font { get; init; } = @"Inter, Roboto, ""Helvetica Neue"", ""Arial Nova"", ""Nimbus Sans"", Noto Sans, Arial, sans-serif";

    /// <summary>
    /// Builds the CSS that paints the document and the component root for <paramref name="mode"/>.
    /// </summary>
    /// <param name="mode">
    /// The variant to write. <see cref="BeerMode.System"/> writes this palette as the default and
    /// repeats both blocks for <see cref="Dark"/> inside a <c>prefers-color-scheme: dark</c> media
    /// query.
    /// </param>
    public string GetTheme(BeerMode mode = BeerMode.Light) => GetTheme(mode, null);

    /// <summary>
    /// Builds the CSS that paints the document and the component root for <paramref name="mode"/>,
    /// pairing the palette with <paramref name="darkTheme"/> when a second palette is needed.
    /// </summary>
    /// <param name="mode">
    /// The variant to write. <see cref="BeerMode.System"/> writes this palette as the default and
    /// repeats both blocks for <paramref name="darkTheme"/> inside a
    /// <c>prefers-color-scheme: dark</c> media query.
    /// </param>
    /// <param name="darkTheme">
    /// The dark palette to use when <paramref name="mode"/> is <see cref="BeerMode.System"/>
    /// (falling back to <see cref="Dark"/>) or when a dark palette is supplied for an explicit
    /// <see cref="BeerMode.Dark"/>. Left out for <see cref="BeerMode.Dark"/>, the palette this
    /// method is called on is written, as before.
    /// </param>
    public string GetTheme(BeerMode mode, BeerTheme? darkTheme)
    {
        var theme = new StringBuilder();

        if (mode == BeerMode.System)
        {
            AppendSystemTheme(theme, darkTheme ?? BeerTheme.Dark);
            return theme.ToString();
        }

        var palette = mode == BeerMode.Dark && darkTheme is not null ? darkTheme : this;

        // Written twice on purpose. The first block carries the document surface, so the page behind
        // the component is painted instead of being left as the browser's canvas. The second repeats
        // the tokens on the root element's mode class, because BeerCSS sets the same names at element
        // scope, where it outranks :root (0,2,0 against 0,1,0). Both blocks have the same specificity
        // as BeerCSS's and this one is injected after its stylesheet, so it wins on document order.
        AppendPalette(theme, palette, ":root", painted: true, colorScheme: mode == BeerMode.Dark ? "dark" : "light");
        AppendPalette(theme, palette, mode == BeerMode.Dark ? ".beer.dark" : ".beer.light", painted: false);

        return theme.ToString();
    }

    private void AppendSystemTheme(StringBuilder theme, BeerTheme dark)
    {
        // BeerCSS keys its dark tokens off the dark class, which a CSS-only system mode cannot add.
        // The same two blocks are written for the light palette and repeated under the media query,
        // so the browser switches them live when the operating system preference changes. The root
        // carries the system class instead of light or dark, so it repeats the surface background
        // BeerCSS removes from a root with neither mode class, and the dark block restores the
        // progress image BeerCSS sets on .dark.
        AppendPalette(theme, this, ":root", painted: true, colorScheme: "light dark");
        AppendPalette(theme, this, ".beer.system", painted: false, paintsSurface: true);

        theme.AppendLine("@media (prefers-color-scheme: dark) {");
        AppendPalette(theme, dark, ":root", painted: true, colorScheme: "dark", indent: "  ");
        AppendPalette(theme, dark, ".beer.system", painted: false, paintsSurface: true, darkImage: true, indent: "  ");
        theme.AppendLine("}");
    }

    private static void AppendPalette(
        StringBuilder theme,
        BeerTheme palette,
        string selector,
        bool painted,
        string? colorScheme = null,
        bool paintsSurface = false,
        bool darkImage = false,
        string indent = "")
    {
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}{selector} {{");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--primary: {palette.Primary};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--on-primary: {palette.OnPrimary};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--primary-container: {palette.PrimaryContainer};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--on-primary-container: {palette.OnPrimaryContainer};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--secondary: {palette.Secondary};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--on-secondary: {palette.OnSecondary};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--secondary-container: {palette.SecondaryContainer};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--on-secondary-container: {palette.OnSecondaryContainer};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--tertiary: {palette.Tertiary};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--on-tertiary: {palette.OnTertiary};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--tertiary-container: {palette.TertiaryContainer};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--on-tertiary-container: {palette.OnTertiaryContainer};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--error: {palette.Error};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--on-error: {palette.OnError};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--error-container: {palette.ErrorContainer};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--on-error-container: {palette.OnErrorContainer};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--background: {palette.Background};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--on-background: {palette.OnBackground};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--surface: {palette.Surface};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--on-surface: {palette.OnSurface};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--surface-variant: {palette.SurfaceVariant};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--on-surface-variant: {palette.OnSurfaceVariant};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--outline: {palette.Outline};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--outline-variant: {palette.OutlineVariant};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--shadow: {palette.Shadow};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--scrim: {palette.Scrim};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--inverse-surface: {palette.InverseSurface};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--inverse-on-surface: {palette.InverseOnSurface};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--inverse-primary: {palette.InversePrimary};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--surface-dim: {palette.SurfaceDim};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--surface-bright: {palette.SurfaceBright};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--surface-container-lowest: {palette.SurfaceContainerLowest};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--surface-container-low: {palette.SurfaceContainerLow};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--surface-container: {palette.SurfaceContainer};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--surface-container-high: {palette.SurfaceContainerHigh};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--surface-container-highest: {palette.SurfaceContainerHighest};");
        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--font: {palette.Font};");
        if (painted)
        {
            theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}background: var(--background);");
            theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}color-scheme: {colorScheme ?? "light"};");
        }

        if (paintsSurface)
        {
            theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}background-color: var(--surface);");
        }

        if (darkImage)
        {
            theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}--image: {DarkImage};");
        }

        theme.AppendLine(CultureInfo.InvariantCulture, $"{indent}}}");
    }

    // BeerCSS sets this token on .dark, for the indeterminate progress track. In System mode no
    // element carries .dark, so the dark palette block repeats the same pixel for the token.
    private const string DarkImage = "url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR4AWL6//+/FAAAAP//qSv5QwAAAAZJREFUAwAJIAMaJWjIvQAAAABJRU5ErkJggg==)";

    public static readonly BeerTheme Dark = new()
    {
        Primary = "#cfbcff",
        OnPrimary = "#381e72",
        PrimaryContainer = "#4f378a",
        OnPrimaryContainer = "#e9ddff",
        Secondary = "#cbc2db",
        OnSecondary = "#332d41",
        SecondaryContainer = "#4a4458",
        OnSecondaryContainer = "#e8def8",
        Tertiary = "#efb8c8",
        OnTertiary = "#4a2532",
        TertiaryContainer = "#633b48",
        OnTertiaryContainer = "#ffd9e3",
        Error = "#ffb4ab",
        OnError = "#690005",
        ErrorContainer = "#93000a",
        OnErrorContainer = "#ffb4ab",
        Background = "#1c1b1e",
        OnBackground = "#e6e1e6",
        Surface = "#141316",
        OnSurface = "#e6e1e6",
        SurfaceVariant = "#49454e",
        OnSurfaceVariant = "#cac4cf",
        Outline = "#948f99",
        OutlineVariant = "#49454e",
        Shadow = "#000000",
        Scrim = "#000000",
        InverseSurface = "#e6e1e6",
        InverseOnSurface = "#313033",
        InversePrimary = "#6750a4",
        SurfaceDim = "#141316",
        SurfaceBright = "#3a383c",
        SurfaceContainerLowest = "#0f0e11",
        SurfaceContainerLow = "#1c1b1e",
        SurfaceContainer = "#201f22",
        SurfaceContainerHigh = "#2b292d",
        SurfaceContainerHighest = "#363438",
    };

    public static readonly BeerTheme Light = new()
    {
        Primary = "#6750a4",
        OnPrimary = "#ffffff",
        PrimaryContainer = "#e9ddff",
        OnPrimaryContainer = "#22005d",
        Secondary = "#625b71",
        OnSecondary = "#ffffff",
        SecondaryContainer = "#e8def8",
        OnSecondaryContainer = "#1e192b",
        Tertiary = "#7e5260",
        OnTertiary = "#ffffff",
        TertiaryContainer = "#ffd9e3",
        OnTertiaryContainer = "#31101d",
        Error = "#ba1a1a",
        OnError = "#ffffff",
        ErrorContainer = "#ffdad6",
        OnErrorContainer = "#410002",
        Background = "#fffbff",
        OnBackground = "#1c1b1e",
        Surface = "#fdf8fd",
        OnSurface = "#1c1b1e",
        SurfaceVariant = "#e7e0eb",
        OnSurfaceVariant = "#49454e",
        Outline = "#7a757f",
        OutlineVariant = "#cac4cf",
        Shadow = "#000000",
        Scrim = "#000000",
        InverseSurface = "#313033",
        InverseOnSurface = "#f4eff4",
        InversePrimary = "#cfbcff",
        SurfaceDim = "#ddd8dd",
        SurfaceBright = "#fdf8fd",
        SurfaceContainerLowest = "#ffffff",
        SurfaceContainerLow = "#f7f2f7",
        SurfaceContainer = "#f2ecf1",
        SurfaceContainerHigh = "#ece7eb",
        SurfaceContainerHighest = "#e6e1e6",
    };
}