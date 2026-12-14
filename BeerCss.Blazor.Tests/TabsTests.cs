namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Xunit;

/// <summary>
/// Tab switching, which a screenshot cannot show: the visual suite captures one active tab, never
/// the click that moves the active class to another link and page, or the change event behind it.
/// </summary>
public sealed class TabsTests : BunitContext
{
    /// <summary>Long enough for the tabs' first-render registration, short enough to fail fast.</summary>
    private static readonly TimeSpan WaitLimit = TimeSpan.FromSeconds(5);

    private static RenderFragment Text(string value) => builder => builder.AddContent(0, value);

    /// <summary>Three tabs with the middle one active, as the story renders them.</summary>
    private static RenderFragment TabStrip() => builder =>
    {
        var sequence = 0;
        var tabs = new (string Title, string Content, bool Active)[]
        {
            ("Tab 1", "Tab 1 Content", false),
            ("Tab 2", "Tab 2 Content", true),
            ("Tab 3", "Tab 3 Content", false),
        };

        foreach (var (title, content, active) in tabs)
        {
            builder.OpenComponent<Tab>(sequence++);
            builder.AddAttribute(sequence++, nameof(Tab.Title), Text(title));
            builder.AddAttribute(sequence++, nameof(Tab.Content), Text(content));
            builder.AddAttribute(sequence++, nameof(Tab.Active), active);
            builder.CloseComponent();
        }
    };

    private IRenderedComponent<Tabs> RenderTabs(
        bool pills = false,
        EventCallback<Tab?> onChanged = default,
        Orientation direction = Orientation.Horizontal,
        HorizontalPosition? align = null) =>
        Render<Tabs>(tabs =>
        {
            tabs.Add(p => p.Pills, pills);
            tabs.Add(p => p.OnTabChanged, onChanged);
            tabs.Add(p => p.Direction, direction);
            tabs.Add(p => p.Align, align);
            tabs.AddChildContent(TabStrip());
        });

    [Fact]
    public void RendersOneLinkAndOnePagePerTab()
    {
        var cut = RenderTabs();

        cut.WaitForAssertion(() => Assert.Equal(3, cut.FindAll(".tabs a").Count), WaitLimit);

        var links = cut.FindAll(".tabs a");
        Assert.DoesNotContain("active", links[0].ClassList);
        Assert.Contains("active", links[1].ClassList);
        Assert.DoesNotContain("active", links[2].ClassList);

        var pages = cut.FindAll(".page");
        Assert.Equal(3, pages.Count);
        Assert.DoesNotContain("active", pages[0].ClassList);
        Assert.Contains("active", pages[1].ClassList);
        Assert.Equal("Tab 1 Content", pages[0].TextContent.Trim());
    }

    [Fact]
    public void ClickingATabActivatesItAndRaisesTheChange()
    {
        Tab? changed = null;
        var cut = RenderTabs(onChanged: EventCallback.Factory.Create<Tab?>(this, (Tab? tab) => changed = tab));
        cut.WaitForAssertion(() => Assert.Equal(3, cut.FindAll(".tabs a").Count), WaitLimit);

        cut.FindAll(".tabs a")[2].Click();

        cut.WaitForAssertion(() =>
        {
            Assert.Contains("active", cut.FindAll(".tabs a")[2].ClassList);
            Assert.DoesNotContain("active", cut.FindAll(".tabs a")[1].ClassList);
            Assert.Contains("active", cut.FindAll(".page")[2].ClassList);
            Assert.DoesNotContain("active", cut.FindAll(".page")[1].ClassList);
        });

        Assert.Same(cut.FindComponents<Tab>()[2].Instance, changed);
    }

    [Fact]
    public void ClickingTheActiveTabRaisesNothing()
    {
        var raises = 0;
        var cut = RenderTabs(onChanged: EventCallback.Factory.Create<Tab?>(this, (Tab? _) => raises++));
        cut.WaitForAssertion(() => Assert.Equal(3, cut.FindAll(".tabs a").Count), WaitLimit);

        cut.FindAll(".tabs a")[1].Click();

        // Re-selecting the tab that is already active is not a change, so nothing is raised.
        Assert.Equal(0, raises);
    }

    [Fact]
    public void TheStripTakesMinAndMax()
    {
        var cut = Render<Tabs>(tabs => tabs
            .Add(p => p.Min, true)
            .Add(p => p.Max, true));

        var strip = cut.Find(".tabs");
        Assert.Contains("min", strip.ClassList);
        Assert.Contains("max", strip.ClassList);
    }

    [Theory]
    [InlineData(HorizontalPosition.Left, "left-align")]
    [InlineData(HorizontalPosition.Center, "center-align")]
    [InlineData(HorizontalPosition.Right, "right-align")]
    public void AlignPutsTheStripInItsPlace(HorizontalPosition align, string expected)
    {
        var strip = RenderTabs(align: align).Find(".tabs");

        Assert.Contains(expected, strip.ClassList);
    }

    [Fact]
    public void AVerticalDirectionStacksEachLinkAndLeavesThePagesAlone()
    {
        var cut = RenderTabs(direction: Orientation.Vertical);

        cut.WaitForAssertion(() => Assert.Equal(3, cut.FindAll(".tabs a.vertical").Count), WaitLimit);
        Assert.All(cut.FindAll(".page"), page => Assert.DoesNotContain("vertical", page.ClassList));
    }

    [Fact]
    public void AHorizontalDirectionAddsNothingToTheLinks()
    {
        var cut = RenderTabs(direction: Orientation.Horizontal);

        cut.WaitForAssertion(() => Assert.Equal(3, cut.FindAll(".tabs a").Count), WaitLimit);
        Assert.Empty(cut.FindAll(".tabs a.vertical"));
    }

    [Fact]
    public void PillsRendersTheTabbedNav()
    {
        var cut = RenderTabs(pills: true);

        cut.WaitForAssertion(() => Assert.Equal(3, cut.FindAll("nav.tabbed a").Count), WaitLimit);
        Assert.Empty(cut.FindAll(".tabs"));
    }
}
