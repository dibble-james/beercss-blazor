namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// Stepper navigation, which a screenshot cannot show: the visual suite captures one arrangement of
/// circles, never the click that selects a step, the event behind it, or the layout each orientation
/// and title combination produces.
/// </summary>
public sealed class StepperTests : BunitContext
{
    private static readonly string[] AscendingIndices = new[] { "1", "2", "3" };

    /// <summary>Three steps drawn in order, each joined to the next and nothing after the last.</summary>
    private static readonly string[] ButtonsAndDividers = new[] { "button", "hr", "button", "hr", "button" };

    private static readonly string[] Titles = new[] { "Previous", "Current", "Next" };

    /// <summary>Three steps as the Horizontal and Vertical stories build them.</summary>
    private static Stepper.Step[] ThreeSteps() => new Stepper.Step[]
    {
        new(1, "Previous", false, true),
        new(2, "Current", false, false),
        new(3, "Next", true, false),
    };

    private IRenderedComponent<Stepper> RenderStepper(
        Stepper.Step[] steps,
        Orientation orientation = Orientation.Horizontal,
        Color color = Color.Default,
        bool fill = false,
        bool wrap = false,
        EventCallback<Stepper.Step> onStepSelected = default) =>
        Render<Stepper>(stepper => stepper
            .Add(p => p.Steps, steps)
            .Add(p => p.Orientation, orientation)
            .Add(p => p.Color, color)
            .Add(p => p.Fill, fill)
            .Add(p => p.Wrap, wrap)
            .Add(p => p.OnStepSelected, onStepSelected));

    [Fact]
    public void RendersOneButtonPerStepWithASeparatorBetweenThem()
    {
        var cut = RenderStepper(ThreeSteps());

        Assert.Single(cut.FindAll("nav"));
        Assert.Equal(3, cut.FindAll("nav button").Count);

        // A divider joins each step to the next, so n steps take n - 1 of them and none trails the last.
        Assert.Equal(2, cut.FindAll("nav hr.max").Count);
    }

    [Fact]
    public void StepsRenderInIndexOrder()
    {
        var cut = RenderStepper(new Stepper.Step[]
        {
            new(3, null, false, false),
            new(1, null, false, false),
            new(2, null, false, false),
        });

        var numbers = cut.FindAll("nav button").Select(button => button.TextContent.Trim()).ToArray();

        Assert.Equal(AscendingIndices, numbers);
    }

    [Fact]
    public void DividersSeparateTheStepsInIndexOrderWhenUnsorted()
    {
        // The divider used to be placed by comparing each step to the last item of the array it
        // arrived in, so an unsorted array put one after the last step and left a gap elsewhere.
        var cut = RenderStepper(new Stepper.Step[]
        {
            new(3, null, false, false),
            new(1, null, false, false),
            new(2, null, false, false),
        });

        var children = cut.Find("nav").Children.Select(child => child.TagName.ToLowerInvariant()).ToArray();

        Assert.Equal(ButtonsAndDividers, children);
        Assert.Equal(AscendingIndices, cut.FindAll("nav button").Select(button => button.TextContent.Trim()).ToArray());
    }

    [Fact]
    public void CompleteStepsShowDoneAndTheOthersTheirIndex()
    {
        var buttons = RenderStepper(ThreeSteps()).FindAll("nav button");

        Assert.Equal("done", buttons[0].TextContent.Trim());
        Assert.Equal("done", buttons[0].QuerySelector("i")!.TextContent);

        Assert.Equal("2", buttons[1].TextContent.Trim());
        Assert.Null(buttons[1].QuerySelector("i"));
    }

    [Fact]
    public void DisabledStepsCarryTheDisabledAttribute()
    {
        var buttons = RenderStepper(ThreeSteps()).FindAll("nav button");

        Assert.False(buttons[1].HasAttribute("disabled"));
        Assert.True(buttons[2].HasAttribute("disabled"));
    }

    [Fact]
    public void ClickingAStepSelectsIt()
    {
        Stepper.Step? selected = null;
        var steps = ThreeSteps();
        var cut = RenderStepper(
            steps,
            onStepSelected: EventCallback.Factory.Create<Stepper.Step>(this, (Stepper.Step step) => selected = step));

        cut.FindAll("nav button")[1].Click();

        // The step itself travels, not a copy: the caller matches it against its own array.
        Assert.Same(steps[1], selected);
    }

    [Fact]
    public void WrapAddsTheClassToTheNav()
    {
        var cut = RenderStepper(ThreeSteps(), wrap: true);

        Assert.Contains("wrap", cut.Find("nav").ClassList);
    }

    [Fact]
    public void NoWrapLeavesTheNavClassEmpty()
    {
        var cut = RenderStepper(ThreeSteps());

        Assert.Null(cut.Find("nav").GetAttribute("class"));
    }

    [Fact]
    public void HorizontalRendersTheTitleAfterItsButton()
    {
        var cut = RenderStepper(ThreeSteps());

        var titles = cut.FindAll("nav div").Select(title => title.TextContent.Trim()).ToArray();

        Assert.Equal(Titles, titles);
        Assert.Empty(cut.FindAll(".center-align"));
    }

    [Fact]
    public void VerticalWrapsEachStepInACenteredBlock()
    {
        var cut = RenderStepper(ThreeSteps(), orientation: Orientation.Vertical);

        var blocks = cut.FindAll("nav .center-align");

        Assert.Equal(3, blocks.Count);
        Assert.Equal("Previous", blocks[0].QuerySelector("button + .small-margin")!.TextContent.Trim());
        Assert.Equal("Next", blocks[2].QuerySelector(".small-margin")!.TextContent.Trim());
    }

    [Fact]
    public void StepsWithoutTitlesRenderOnlyTheirButton()
    {
        // The Simple story: no titles, so no layout around the circles either way.
        var cut = RenderStepper(new Stepper.Step[]
        {
            new(1, null, false, true),
            new(2, null, false, false),
        });

        Assert.Equal(2, cut.FindAll("nav button").Count);
        Assert.Empty(cut.FindAll("nav div"));
    }

    [Theory]
    [InlineData(Color.Primary, "primary")]
    [InlineData(Color.Secondary, "secondary")]
    [InlineData(Color.Tertiary, "tertiary")]
    [InlineData(Color.Error, "error")]
    public void ColorReachesTheButtonForEveryValue(Color color, string expected)
    {
        var button = RenderStepper(ThreeSteps(), color: color).Find("nav button");

        Assert.Contains(expected, button.ClassList);
    }

    [Fact]
    public void ADefaultColorAddsNoClassToTheButton()
    {
        var button = RenderStepper(ThreeSteps()).Find("nav button");

        Assert.Equal("circle small", button.GetAttribute("class"));
    }

    [Theory]
    [InlineData(Orientation.Horizontal)]
    [InlineData(Orientation.Vertical)]
    public void FillReachesEveryButton(Orientation orientation)
    {
        var buttons = RenderStepper(ThreeSteps(), orientation: orientation, fill: true).FindAll("nav button");

        Assert.Equal(3, buttons.Count);
        Assert.All(buttons, button => Assert.Contains("fill", button.ClassList));
    }

    [Fact]
    public void FillOffAddsNoClassToTheButton()
    {
        var button = RenderStepper(ThreeSteps(), fill: false).Find("nav button");

        Assert.DoesNotContain("fill", button.ClassList);
    }

    [Fact]
    public void FillOnAStepperButtonSitsBesideItsOwnClassesAndColour()
    {
        var button = Render<StepperButton>(stepperButton => stepperButton
                .Add(x => x.Step, new Stepper.Step(1, null, false, false))
                .Add(x => x.Fill, true)
                .Add(x => x.Color, Color.Secondary)
                .AddUnmatched("class", "border"))
            .Find("button");

        Assert.Contains("circle", button.ClassList);
        Assert.Contains("small", button.ClassList);
        Assert.Contains("fill", button.ClassList);
        Assert.Contains("secondary", button.ClassList);
        Assert.Contains("border", button.ClassList);
    }

    [Fact]
    public void TheCallersClassReachesTheButton()
    {
        var button = Render<StepperButton>(stepperButton => stepperButton
                .Add(x => x.Step, new Stepper.Step(1, null, false, false))
                .Add(x => x.Color, Color.Primary)
                .AddUnmatched("class", "border"))
            .Find("button");

        Assert.Contains("circle", button.ClassList);
        Assert.Contains("small", button.ClassList);
        Assert.Contains("primary", button.ClassList);
        Assert.Contains("border", button.ClassList);
    }

    [Fact]
    public void ASecondRenderLeavesOneCopyOfTheColourClass()
    {
        var cut = RenderStepper(ThreeSteps(), color: Color.Primary);

        cut.Render();

        Assert.Single(cut.Find("nav button").ClassList, className => className == "primary");
    }
}
