namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The margin helper <c>Margin</c> takes from <c>IHaveMarginSize</c>: the parameter the generator
/// writes, every class it adds, the caller's <c>class</c> beside it, and one copy after a second
/// render. <c>MarginSize.Default</c> is the 1rem a bare <c>.margin</c> already applies, so it adds no
/// class.
/// </summary>
public sealed class MarginSizeTests : BunitContext
{
    private static readonly RenderFragment Text = builder => builder.AddContent(0, "Text");

    private static readonly (MarginSize Value, string Class)[] Values =
    [
        (MarginSize.None, "no-margin"),
        (MarginSize.Tiny, "tiny-margin"),
        (MarginSize.Small, "small-margin"),
        (MarginSize.Large, "large-margin"),
    ];

    [Fact]
    public void MarginTakesTheMarginHelper()
    {
        foreach (var (value, className) in Values)
        {
            var element = Render<Margin>(builder => builder
                    .Add(x => x.ChildContent, Text)
                    .Add(x => x.Size, value))
                .Find("div");

            Assert.Contains(className, element.ClassList);
        }

        var plain = Render<Margin>(builder => builder.Add(x => x.ChildContent, Text)).Find("div");

        Assert.All(Values, entry => Assert.DoesNotContain(entry.Class, plain.ClassList));

        var withCallerClass = Render<Margin>(builder => builder
                .Add(x => x.ChildContent, Text)
                .Add(x => x.Size, MarginSize.Large)
                .AddUnmatched("class", "border"))
            .Find("div");

        Assert.Contains("border", withCallerClass.ClassList);
        Assert.Contains("large-margin", withCallerClass.ClassList);

        var cut = Render<Margin>(builder => builder
            .Add(x => x.ChildContent, Text)
            .Add(x => x.Size, MarginSize.Large));

        cut.Render();

        Assert.Single(cut.Find("div").ClassList, className => className == "large-margin");
    }
}
