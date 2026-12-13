namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Tests.Generated;
using Xunit;

/// <summary>
/// The generator's family table: a type that lists two families gets one property for each, one
/// class list that joins them in a fixed order, and one merge into <c>AdditionalAttributes</c>.
/// </summary>
/// <remarks>
/// The types render nothing, and the assertions read the generated members on the instance. Rendering
/// through bUnit gives <c>ComponentBase</c> the renderer it needs before <c>SetParametersAsync</c> runs.
/// </remarks>
public sealed class GeneratorFamilyTests : BunitContext
{
    [Fact]
    public void ATypeListingTwoFamiliesGetsOnePropertyForEach()
    {
        var textColor = typeof(TwoFamilyComponent).GetProperty("TextColor");
        var color = typeof(TwoFamilyComponent).GetProperty("Color");

        Assert.NotNull(textColor);
        Assert.NotNull(color);
        Assert.Equal(typeof(TextColor), textColor!.PropertyType);
        Assert.Equal(typeof(Color), color!.PropertyType);
    }

    [Fact]
    public void TheTypeHasOneSetParametersAsyncOverride()
    {
        var declared = typeof(TwoFamilyComponent)
            .GetMethods(System.Reflection.BindingFlags.Public
                         | System.Reflection.BindingFlags.Instance
                         | System.Reflection.BindingFlags.DeclaredOnly)
            .Where(method => method.Name == "SetParametersAsync")
            .ToArray();

        Assert.Single(declared);
    }

    [Fact]
    public void BothFamiliesShareOneClassList()
    {
        var cut = Render<TwoFamilyComponent>(b => b
            .Add(x => x.TextColor, TextColor.White)
            .Add(x => x.Color, Color.Primary));

        Assert.Equal("white-text primary", cut.Instance.AdditionalAttributes["class"]);
    }

    [Fact]
    public void PrecedenceDecidesTheOrderNotTheInterfaceList()
    {
        var cut = Render<TwoFamilyReversed>(b => b
            .Add(x => x.TextColor, TextColor.White)
            .Add(x => x.Color, Color.Primary));

        Assert.Equal("white-text primary", cut.Instance.AdditionalAttributes["class"]);
    }

    [Fact]
    public void BothDefaultsAddNoClass()
    {
        var cut = Render<TwoFamilyComponent>(b => b
            .Add(x => x.TextColor, TextColor.Default)
            .Add(x => x.Color, Color.Default));

        Assert.False(cut.Instance.AdditionalAttributes.ContainsKey("class"));
    }

    [Fact]
    public void TheCallersClassComesBeforeBothVariants()
    {
        var cut = Render<TwoFamilyComponent>(b => b
            .Add(x => x.TextColor, TextColor.White)
            .Add(x => x.Color, Color.Primary)
            .AddUnmatched("class", "border"));

        Assert.Equal("border white-text primary", cut.Instance.AdditionalAttributes["class"]);
    }

    [Fact]
    public void GoingBackToBothDefaultsDropsBothClasses()
    {
        var cut = Render<TwoFamilyComponent>(b => b
            .Add(x => x.TextColor, TextColor.White)
            .Add(x => x.Color, Color.Primary));

        cut.Render(b => b
            .Add(x => x.TextColor, TextColor.Default)
            .Add(x => x.Color, Color.Default));

        Assert.False(cut.Instance.AdditionalAttributes.ContainsKey("class"));
    }

    [Fact]
    public void APropertyInheritedFromABaseInterfaceIsFound()
    {
        var cut = Render<InheritedPropertyComponent>(b => b
            .Add(x => x.Color, Color.Primary));

        // The marked interface does not declare Color; its base does. Finding it here also means
        // BSC001 did not fire, because the test project would not build if it had.
        Assert.Equal("primary", cut.Instance.AdditionalAttributes["class"]);
    }

    [Fact]
    public void ARootClassOnlyTypePutsTheMergedClassOnItsRootAndDropsItFromTheAttributes()
    {
        var cut = Render<RootClassOnlyComponent>(b => b
            .Add(x => x.Color, Color.Primary)
            .AddUnmatched("class", "border"));

        Assert.Equal("border primary", cut.Find("div").GetAttribute("class"));
        Assert.False(cut.Instance.AdditionalAttributes.ContainsKey("class"));
    }

    [Fact]
    public void ADeclaredFamilyIsSkippedAndStillJoinsTheClassList()
    {
        var cut = Render<TwoFamilyWithOwnTextColor>(b => b
            .Add(x => x.Color, Color.Primary));

        // The type declares TextColor itself; the generator must not write a second one, and its
        // value still has to reach the joined class list.
        Assert.Equal(TextColor.Black, cut.Instance.TextColor);
        Assert.Equal("black-text primary", cut.Instance.AdditionalAttributes["class"]);
    }
}
