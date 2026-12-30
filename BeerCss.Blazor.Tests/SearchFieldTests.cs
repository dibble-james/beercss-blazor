namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Components.Inputs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Xunit;

/// <summary>
/// The search field: BeerCSS's search form with a results menu filled by <c>SearchItems</c>. The
/// tests cover the markup, the full-screen menu, the search after typing, the rendered results,
/// the selection callback and the cleared selection when the criteria change.
/// </summary>
public sealed class SearchFieldTests : BunitContext
{
    private static readonly TimeSpan WaitLimit = TimeSpan.FromSeconds(5);

    private static readonly RenderFragment<string> Template = item => builder => builder.AddContent(0, item);

    private static readonly Func<string?, CancellationToken, Task<IReadOnlyCollection<string>>> NoResults =
        (_, _) => Task.FromResult<IReadOnlyCollection<string>>([]);

    private IRenderedComponent<SearchField<string>> RenderField(
        Func<string?, CancellationToken, Task<IReadOnlyCollection<string>>>? search = null,
        Action<ComponentParameterCollectionBuilder<SearchField<string>>>? extra = null) =>
        Render<SearchField<string>>(field =>
        {
            field.Add(x => x.ItemTemplate, Template);
            field.Add(x => x.SearchItems, search ?? NoResults);
            field.Add(x => x.DebounceInterval, TimeSpan.Zero);
            extra?.Invoke(field);
        });

    [Fact]
    public void APlainSearchFieldRendersAFieldWithASearchIconAndAMenu()
    {
        var cut = RenderField();
        var root = cut.Find("div");

        Assert.Contains("field", root.ClassList);
        Assert.Contains("prefix", root.ClassList);
        Assert.Contains("fill", root.ClassList);
        Assert.Contains("round", root.ClassList);
        Assert.Equal("search", cut.Find("i.front").TextContent.Trim());
        Assert.Equal(2, cut.FindAll("input").Count);
        Assert.All(cut.FindAll("input"), input => Assert.Equal(" ", input.GetAttribute("placeholder")));

        var menu = cut.Find("menu");
        Assert.Contains("min", menu.ClassList);
        Assert.DoesNotContain("max", menu.ClassList);
        Assert.Single(cut.FindAll("menu li"));
    }

    [Fact]
    public void TheCallerPlaceholderIsKeptOnBothInputs()
    {
        var cut = RenderField(extra: field => field.AddUnmatched("placeholder", "Find a drink"));

        Assert.All(
            cut.FindAll("input"),
            input => Assert.Equal("Find a drink", input.GetAttribute("placeholder")));
    }

    [Fact]
    public void FullScreenMakesTheMenuMax()
    {
        var cut = RenderField(extra: field => field.Add(x => x.FullScreen, true));

        var menu = cut.Find("menu");
        Assert.Contains("max", menu.ClassList);
        Assert.DoesNotContain("min", menu.ClassList);
    }

    [Fact]
    public void TypingRunsTheSearchAndRendersEachResult()
    {
        string? searched = null;
        var cut = RenderField(search: (criteria, _) =>
        {
            searched = criteria;
            return Task.FromResult<IReadOnlyCollection<string>>(["Alpha", "Beta"]);
        });

        cut.FindAll("input")[1].Input("alp");

        Assert.Equal("alp", searched);
        cut.WaitForAssertion(() => Assert.Equal(3, cut.FindAll("menu li").Count), WaitLimit);
        Assert.Equal("alp", cut.FindAll("input")[0].GetAttribute("value"));
        Assert.Contains("Alpha", cut.Find("menu").TextContent);
        Assert.Contains("Beta", cut.Find("menu").TextContent);
    }

    [Fact]
    public void TypingClearsTheSelectedItem()
    {
        string? cleared = "none";
        var cut = RenderField(
            extra: field => field
                .Add(x => x.SelectedItem, "Alpha")
                .Add(x => x.SelectedItemChanged, EventCallback.Factory.Create<string>(this, value => cleared = value)));

        cut.FindAll("input")[1].Input("new");

        Assert.Null(cleared);
    }

    [Fact]
    public async Task SelectingAResultRaisesSelectedItemChanged()
    {
        string? selected = null;
        var cut = RenderField(
            search: (_, _) => Task.FromResult<IReadOnlyCollection<string>>(["Alpha"]),
            extra: field => field
                .Add(x => x.SelectedItemChanged, EventCallback.Factory.Create<string>(this, value => selected = value)));

        cut.FindAll("input")[1].Input("a");
        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll("menu li").Count), WaitLimit);

        await cut.FindAll("menu li")[1].TriggerEventAsync("onmousedown", new MouseEventArgs());

        Assert.Equal("Alpha", selected);
    }
}
