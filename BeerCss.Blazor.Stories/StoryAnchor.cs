namespace BeerCss.Blazor.Stories;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Builds a section link against the current canvas URL. The canvas sets its base href to the site
/// root, so a bare <c>#section</c> link leaves the iframe instead of scrolling the story.
/// </summary>
internal static class StoryAnchor
{
    public static string Href(NavigationManager navigation, string target) =>
        $"{new Uri(navigation.Uri).GetLeftPart(UriPartial.Query)}#{target}";
}
