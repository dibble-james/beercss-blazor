namespace BeerCss.Blazor.Stories;

using BeerCss.Blazor.Common;

/// <summary>
/// The rail and bottom bar position choices shared by the home story and its Navigations gallery.
/// </summary>
public sealed class HomeNavigationState
{
    /// <summary>Raised when one of the position choices changes.</summary>
    public event Action? Changed;

    /// <summary>The rail side, <c>left</c> or <c>right</c>.</summary>
    public string RailPosition { get; private set; } = "left";

    /// <summary>The bar edge, <c>top</c> or <c>bottom</c>.</summary>
    public string BarPosition { get; private set; } = "bottom";

    /// <summary>True when the layout is narrow and the radios drive the bottom bar.</summary>
    public bool IsHorizontal { get; private set; }

    /// <summary>The value of the radio group currently in view.</summary>
    public string RadioPosition => IsHorizontal ? BarPosition : RailPosition;

    /// <summary>The rail side as a BeerCSS direction.</summary>
    public Direction RailDirection => RailPosition == "right" ? Direction.Right : Direction.Left;

    /// <summary>The bar edge as a BeerCSS direction.</summary>
    public Direction BarDirection => BarPosition == "top" ? Direction.Top : Direction.Bottom;

    /// <summary>Switches the radio group between the desktop rail side and the narrow bar edge.</summary>
    public void SetHorizontal(bool isHorizontal)
    {
        if (IsHorizontal == isHorizontal)
        {
            return;
        }

        IsHorizontal = isHorizontal;
        Changed?.Invoke();
    }

    /// <summary>Applies one of the four position values used by the radios and bottom bar.</summary>
    public void SetPosition(string position)
    {
        if (position is "left" or "right")
        {
            if (RailPosition == position)
            {
                return;
            }

            RailPosition = position;
        }
        else if (position is "top" or "bottom")
        {
            if (BarPosition == position)
            {
                return;
            }

            BarPosition = position;
        }
        else
        {
            return;
        }

        Changed?.Invoke();
    }
}
