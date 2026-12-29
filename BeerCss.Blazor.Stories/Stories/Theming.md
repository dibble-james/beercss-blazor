---
$attribute: CustomPage("Theming guide")
---

# Theming

`<Beer>` takes a palette and says which variant of it to render:

```razor
<Beer Mode="BeerMode.Dark">
    @Body
</Beer>
```

`Mode` defaults to `Light`. The component renders `light`, `dark` or `system` on its root element, paints
the page background from the palette and writes the matching `color-scheme`, so the page scrollbar and the
native controls Blazor does not draw follow the mode too.

A `BeerTheme` is one palette, not a mode. For a branded dark mode, supply both; leaving `DarkTheme` out
falls back to the built-in `BeerTheme.Dark`, so `Mode="Dark"` alone always renders something coherent:

```razor
<Beer Mode="_mode" Theme="Brand.Light" DarkTheme="Brand.Dark">
    @Body
</Beer>
```

## Following the operating system

Set `Mode` to `BeerMode.System` to follow the operating system's colour scheme:

```razor
<Beer Mode="BeerMode.System" Theme="Brand.Light" DarkTheme="Brand.Dark">
    @Body
</Beer>
```

`<Beer>` writes both palettes into the page head and switches them with a
`prefers-color-scheme: dark` media query. A change to the system preference applies live, without a
reload, and the mode works on static pages as well as interactive ones because it needs no JavaScript.
`Theme` is used when the system prefers light and `DarkTheme` when it prefers dark; leaving
`DarkTheme` out falls back to the built-in `BeerTheme.Dark`.
