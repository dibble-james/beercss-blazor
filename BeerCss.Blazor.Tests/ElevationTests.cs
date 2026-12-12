namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using BeerCss.Blazor.Components.Buttons;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The elevation helper the three components take from <c>IHaveElevation</c>: the parameter the
/// generator writes, every class it adds, the caller's <c>class</c> beside it, and one copy after a
/// second render. <c>Elevation.NoElevate</c> adds nothing, so a component that asks for no elevation
/// renders the markup it always has.
/// </summary>
public sealed class ElevationTests : BunitContext
{
    private static readonly RenderFragment Text = builder => builder.AddContent(0, "Text");

    private static readonly (Elevation Value, string Class)[] Values =
    [
        (Elevation.SmallElevate, "small-elevate"),
        (Elevation.MediumElevate, "medium-elevate"),
        (Elevation.LargeElevate, "large-elevate"),
    ];

    [Fact]
    public void ButtonTakesTheElevationHelper() =>
        AssertElevation<Button>(
            "button",
            builder => builder.Add(x => x.ChildContent, Text),
            (builder, elevation) => builder.Add(x => x.Elevation, elevation));

    [Fact]
    public void ChipTakesTheElevationHelper() =>
        AssertElevation<Chip>(
            "button",
            builder => builder.Add(x => x.ChildContent, Text),
            (builder, elevation) => builder.Add(x => x.Elevation, elevation));

    [Fact]
    public void MenuTakesTheElevationHelper() =>
        AssertElevation<Menu>(
            "button",
            builder => builder
                .Add(x => x.ChildContent, Text)
                .Add(x => x.MenuItems, new List<MenuItem>()),
            (builder, elevation) => builder.Add(x => x.Elevation, elevation));

    private void AssertElevation<TComponent>(
        string selector,
        Action<ComponentParameterCollectionBuilder<TComponent>> seed,
        Action<ComponentParameterCollectionBuilder<TComponent>, Elevation> setElevation)
        where TComponent : IComponent
    {
        foreach (var (value, className) in Values)
        {
            var element = Render<TComponent>(builder =>
                {
                    seed(builder);
                    setElevation(builder, value);
                })
                .Find(selector);

            Assert.Contains(className, element.ClassList);
        }

        var plain = Render<TComponent>(seed).Find(selector);

        Assert.All(Values, entry => Assert.DoesNotContain(entry.Class, plain.ClassList));

        var withCallerClass = Render<TComponent>(builder =>
            {
                seed(builder);
                setElevation(builder, Elevation.LargeElevate);
                builder.AddUnmatched("class", "border");
            })
            .Find(selector);

        Assert.Contains("border", withCallerClass.ClassList);
        Assert.Contains("large-elevate", withCallerClass.ClassList);

        var cut = Render<TComponent>(builder =>
        {
            seed(builder);
            setElevation(builder, Elevation.LargeElevate);
        });

        cut.Render();

        Assert.Single(cut.Find(selector).ClassList, className => className == "large-elevate");
    }
}
