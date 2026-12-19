# BeerCss.Blazor

A Blazor wrapper for [BeerCSS](https://www.beercss.com/), the Material Design CSS library.

Source is available on [GitHub](https://github.com/dibble-james/beercss-blazor).

## Installation

Grab the package from NuGet [![NuGet Version](https://img.shields.io/nuget/v/BeerCss.Blazor)](https://www.nuget.org/packages/BeerCss.Blazor).

Install the BeerCSS CSS and JavaScript files into your app in your favourite way (CDN, libman and so on).

Add the namespaces to your `_Imports.razor`:

```razor
@using BeerCss.Blazor.Components
@using BeerCss.Blazor.Common
```

Add the root component to your `_MainLayout.razor`:

```razor
@inherits LayoutComponentBase
<Beer>
    @Body
</Beer>
```

## BeerCSS version

The wrapper targets **BeerCSS 5.0.3**. Use the 5.0.3 assets: the `Rounding` side values (`NoRoundLeft`, `NoRoundRight`) rely on the order v5 emits its rounding classes in.

## Documentation

The storybook is the documentation: <https://dibble-james.github.io/beercss-blazor/>.

- [Getting started](https://dibble-james.github.io/beercss-blazor/?path=/custom/docs-getting-started): installation, BeerCSS version, modules, icons and images.
- [Theming](https://dibble-james.github.io/beercss-blazor/?path=/custom/docs-theming): modes, palettes and `prefers-color-scheme`.
- [Helper classes](https://dibble-james.github.io/beercss-blazor/?path=/custom/docs-helper-classes): the shared helper parameters and their rules.
- [Component pages](https://dibble-james.github.io/beercss-blazor/): one playground story per component, with its parameters on the Docs tab.
- [Gallery](https://dibble-james.github.io/beercss-blazor/?path=/story/gallery-app-bars--app-bars): beercss.com's showcase sections, built from the components.

See [the changelog](CHANGELOG.md) for what each release adds.
