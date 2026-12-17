namespace BeerCss.Blazor.Common;

public enum Rounding
{
    Default,
    Round,
    NoRound,
    LeftRound,
    RightRound,
    /// <summary>Square on the left, rounded on the right.</summary>
    NoRoundLeft,
    /// <summary>Rounded on the left, square on the right.</summary>
    NoRoundRight,
    /// <summary>The 0.5rem corner, BeerCSS's <c>small-round</c>.</summary>
    SmallRound,
    /// <summary>The left and top corners, BeerCSS's <c>left-round top-round</c>.</summary>
    LeftTopRound,
    /// <summary>The left and bottom corners, BeerCSS's <c>left-round bottom-round</c>.</summary>
    LeftBottomRound,
    /// <summary>The right and top corners, BeerCSS's <c>right-round top-round</c>.</summary>
    RightTopRound,
    /// <summary>The right and bottom corners, BeerCSS's <c>right-round bottom-round</c>.</summary>
    RightBottomRound,
    /// <summary>The two top corners, BeerCSS's <c>top-round</c>.</summary>
    TopRound,
    /// <summary>The two bottom corners, BeerCSS's <c>bottom-round</c>.</summary>
    BottomRound,
}

public static class RoundingExtensions
{
    public static string ToCssClass(this Rounding rounding) => rounding switch
    {
        Rounding.Round => "round",
        Rounding.NoRound => "no-round",
        Rounding.LeftRound => "left-round",
        Rounding.RightRound => "right-round",
        // v5's `border-radius: 0 !important` for `no-round` comes after the side classes' shared
        // `.5rem` shorthand but before their per-side longhands, so the side class names the rounded side.
        Rounding.NoRoundLeft => "no-round right-round",
        Rounding.NoRoundRight => "no-round left-round",
        // `small-round` alone rounds every corner: the shared `[class*=-round]` rule matches it and sets
        // the `--_round` variable from the width, and its own rule brings that width down to 0.5rem.
        Rounding.SmallRound => "small-round",
        // Two side classes at once, which is how the stylesheet names a pair of adjacent corners: one
        // longhand each, and the corner the two sides do not share stays at the shared 0.5rem.
        Rounding.LeftTopRound => "left-round top-round",
        Rounding.LeftBottomRound => "left-round bottom-round",
        Rounding.RightTopRound => "right-round top-round",
        Rounding.RightBottomRound => "right-round bottom-round",
        Rounding.TopRound => "top-round",
        Rounding.BottomRound => "bottom-round",
        _ => string.Empty,
    };
}
