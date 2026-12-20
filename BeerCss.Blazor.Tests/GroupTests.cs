namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Components.Buttons;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// A caller's <c>class</c> merges with the classes <see cref="Group"/> adds itself. The merge happens
/// in <c>CssClass</c>, so these tests fail only when the markup lets the caller's raw <c>class</c>
/// replace the whole attribute.
/// </summary>
public sealed class GroupTests : BunitContext
{
    private static readonly RenderFragment Child = builder => builder.AddContent(0, "Button");

    [Fact]
    public void ACallersClassStaysBesideTheGroupsOwn()
    {
        var nav = Render<Group>(group => group
                .Add(x => x.ChildContent, Child)
                .AddUnmatched("class", "border"))
            .Find("nav");

        Assert.Contains("group", nav.ClassList);
        Assert.Contains("border", nav.ClassList);
    }

    [Fact]
    public void WrapAddsTheClassToTheGroup()
    {
        var nav = Render<Group>(group => group
                .Add(x => x.ChildContent, Child)
                .Add(x => x.Wrap, true))
            .Find("nav");

        Assert.Contains("wrap", nav.ClassList);
    }

    [Fact]
    public void ConnectedStaysBesideTheCallersClass()
    {
        var nav = Render<Group>(group => group
                .Add(x => x.ChildContent, Child)
                .Add(x => x.Connected, true)
                .AddUnmatched("class", "border"))
            .Find("nav");

        Assert.Contains("group", nav.ClassList);
        Assert.Contains("connected", nav.ClassList);
        Assert.Contains("border", nav.ClassList);
    }
}
