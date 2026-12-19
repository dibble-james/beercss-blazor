---
$attribute: CustomPage("Docs/Helper classes")
---

# Helper classes

The helper parameters share one contract. Each family is an interface in `BeerCss.Blazor.Common` —
`IHaveColor`, `IHaveTextColor`, `IHaveElevation`, `IHaveRounding`, `IHaveSize`, `IHaveSpacing`,
`IHaveMarginSize`, `IHaveHeightSize`, `IHavePaletteColor` — and a component lists the ones it takes on
its `.razor.cs` partial. A source generator supplies the named `[Parameter]`, its doc and its class, so
the helper is typed, checked at compile time and visible to IntelliSense. A component that does not list
the interface does not take the helper.

Three rules hold for every family:

- **The root element.** The class joins the component's own classes on its root element, beside a
  caller's `class`. A field is different: Blazor's `InputBase` writes the component's attributes on the
  inner `input` too, so a field keeps its merged class on its own element and leaves `class` out of the
  attributes the `input` gets. Every other attribute still reaches the `input`. `Slider` puts the class
  on its `label`, where `slider` sits; every other field puts it on its `div`.
- **A default adds no class.** `Color.Default`, `Size.Medium`, `Elevation.NoElevate`,
  `Rounding.Default`, `MarginSize.Default`, `HeightSize.Default` and `PaletteColor.Default` draw
  nothing.
- **The order is fixed, the string is not.** Families join in this order after the component's own
  classes: `TextColor`, `Color`, `Rounding`, `Elevation`, `Size`, `Spacing`, `MarginSize`,
  `HeightSize`, `PaletteColor`. The set of classes is stable; the string in `class` can change between
  releases, so do not match on it.

## The families

- **Rounding** (`IHaveRounding`, parameter `Rounding`): `Round`, `NoRound`, `SmallRound`, `LeftRound`,
  `RightRound`, the four corner pairs (`LeftTopRound`, `LeftBottomRound`, `RightTopRound`,
  `RightBottomRound`), `TopRound`, `BottomRound`, `NoRoundLeft`, `NoRoundRight`. `Rounding.Default`
  adds no class. The older `Round` bool is gone: `Rounding="Round"` is the only spelling.
- **Elevation** (`IHaveElevation`, parameter `Elevation`): `SmallElevate`, `MediumElevate`,
  `LargeElevate`. `Elevation.NoElevate` adds no class.
- **Size** (`IHaveSize`, parameter `Size`): `Tiny`, `Small`, `Medium`, `Large`, `Extra`. `Size.Medium`
  adds no class except where the base element has its own size, as on `Image` and `Shape`. Each
  component's Docs page gives its own size rules, such as `Slider` and `Chip`.
- **Text colour** (`IHaveTextColor`, parameter `TextColor`): `Black`, `White`, `Primary`, `Secondary`,
  `Tertiary`, `Error`, `InversePrimary`. It also names the nineteen palette hues, `Amber` through
  `Yellow`, which paint the hue's text class: `TextColor.LightGreen` renders `light-green-text`.
  `TextColor.Default` adds no class.
- **Spacing** (`IHaveSpacing`, parameter `Spacing`): `Default`, `Small`, `None`, `Medium`, `Large`.
  `Default` adds no class. `Grid` and `Table` default to `Small`, `List` and `Spacer` to `None`, and
  `Navigation` to `Default`. `Grid` calls its parameter `Spacing`; `Tooltip` and `Divider` keep their
  own spacing parameters, because a tooltip's spacing class belongs to its popup and a divider's sizes
  are `hr` rules.
- **Margin size** (`IHaveMarginSize`, parameter `MarginSize`): `Default`, `None`, `Tiny`, `Small`,
  `Large`. The default adds no class.
- **Height size** (`IHaveHeightSize`, parameter `HeightSize`): `Default`, `Small`, `Medium`, `Large`.
  The default adds no class.
- **Palette** (`IHavePaletteColor`, parameter `Palette`): one of BeerCSS's nineteen palette hues in ten
  shades each, `Amber1` through `Yellow10`, and each plain hue class plus `Black` and `White`.
  `PaletteColor.Default` adds no class. The value is the stylesheet's own class name:
  `Palette="PaletteColor.Yellow4"` renders `yellow4`, `Palette="PaletteColor.BlueGrey10"` renders
  `blue-grey10` and `Palette="PaletteColor.Red"` renders `red`. Every value has a rule, and the enum
  is the whole list, so the parameter cannot name a class BeerCSS does not define. `Button`, `Card`,
  `Chip`, `Menu`, `Padding`, `Snackbar`, `Split`, `StepperButton` and `Align` take it. Palette colours
  are the tonal shades beside the theme colours, not a replacement for them: `Color` paints the
  theme's own `primary` and its containers, `Palette` paints a shade the theme does not name.
- **Colour** (`IHaveColor`, parameter `Color`): the four fills (`Primary`, `Secondary`, `Tertiary`,
  `Error`), their tonal containers (`PrimaryContainer`, `SecondaryContainer`, `TertiaryContainer`,
  `ErrorContainer`), the border colours (`PrimaryBorder`, `SecondaryBorder`, `TertiaryBorder`,
  `ErrorBorder`) that emit `primary-border` and its siblings, the neutral surfaces (`SurfaceDim`,
  `SurfaceBright`, `SurfaceVariant`, `Surface`, `Background` and the five `SurfaceContainer` steps),
  `InverseSurface` and `InversePrimary`. `Color.Default` adds no class.

Each component's Docs page lists the helper parameters it takes, with the details and defaults for that
component. Everything a story passes to its component can also be changed live in the Controls panel.
