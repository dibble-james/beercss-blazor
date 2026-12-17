namespace BeerCss.Blazor.Common;

/// <summary>
/// Which corner or side of the parent a badge sits in. A corner writes both side classes, such as
/// <c>bottom left</c>, because BeerCSS positions the badge with one class per axis.
/// <see cref="Default"/> adds no class; <see cref="Top"/> styles like a bare <c>.badge</c>.
/// </summary>
public enum BadgePosition
{
    Default,
    Top,
    Bottom,
    Left,
    Right,
    TopLeft,
    TopRight,
    BottomLeft,
    BottomRight,
}

public static class BadgePositionExtensions
{
    public static string ToCssClass(this BadgePosition position) => position switch
    {
        BadgePosition.Top => "top",
        BadgePosition.Bottom => "bottom",
        BadgePosition.Left => "left",
        BadgePosition.Right => "right",
        BadgePosition.TopLeft => "top left",
        BadgePosition.TopRight => "top right",
        BadgePosition.BottomLeft => "bottom left",
        BadgePosition.BottomRight => "bottom right",
        _ => string.Empty,
    };
}
