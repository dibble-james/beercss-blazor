namespace BeerCss.Blazor.Common;

using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.RenderTree;

/// <summary>
/// Merges <see cref="CssClass"/> into the <c>class</c> of the single element in <see cref="ChildContent"/>,
/// which is rewritten in place so the class lands on the element instead of a wrapper.
/// </summary>
public abstract partial class CssClassInjector : ComponentBase
{
    /// <summary>
    /// A <c>class</c> attribute whose name starts the tag or follows whitespace, so <c>data-class</c> is not a match.
    /// </summary>
    [GeneratedRegex("(?<![^\\s])class\\s*=\\s*[\"']", RegexOptions.IgnoreCase)]
    private static partial Regex ClassAttribute();

    [Parameter, EditorRequired]
    public required RenderFragment ChildContent { get; set; }

    protected abstract string CssClass { get; }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "BL0006:Do not use RenderTree types", Justification = "ChildContent is read as a frame so its class can be merged into the single literal element it has to contain.")]
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        base.BuildRenderTree(builder);

        builder.AddContent(0, this.ChildContent);

        var markup = SingleElementMarkup(builder.GetFrames(), out var problem);
        builder.Clear();

        if (markup is null || !TryAddClass(markup, out var rewritten))
        {
            throw new InvalidOperationException(
                $"{this.GetType().Name} adds \"{this.CssClass}\" to the one element inside it, so ChildContent "
                + $"must be a single literal element such as <div class=\"medium\"></div>, but {problem ?? "it does not start with an element"}. "
                + $"Put the class on the element instead: <div class=\"medium {this.CssClass}\"></div>.");
        }

        builder.AddMarkupContent(0, rewritten);
    }

    /// <summary>
    /// Returns the child content's markup when it is exactly one element, or <see langword="null"/> with the
    /// reason the injector cannot rewrite it.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "BL0006:Do not use RenderTree types", Justification = "ChildContent is read as a frame so its class can be merged into the single literal element it has to contain.")]
    private static string? SingleElementMarkup(ArrayRange<RenderTreeFrame> frames, out string? problem)
    {
        problem = null;
        string? markup = null;

        for (var index = 1; index < frames.Count; index++)
        {
            var frame = frames.Array[index];

            if (frame.FrameType != RenderTreeFrameType.Markup)
            {
                problem = frame.FrameType == RenderTreeFrameType.Component
                    ? "a child component has no markup to rewrite"
                    : $"it renders a {frame.FrameType} instead of an element";
                return null;
            }

            if (string.IsNullOrWhiteSpace(frame.MarkupContent))
            {
                continue;
            }

            if (markup is not null)
            {
                problem = "it has more than one top-level element";
                return null;
            }

            markup = frame.MarkupContent;
        }

        problem = markup is null ? "nothing was rendered" : null;
        return markup;
    }

    /// <summary>
    /// Adds the class to the start tag of the markup's first element.
    /// </summary>
    private bool TryAddClass(string markup, [NotNullWhen(true)] out string? rewritten)
    {
        rewritten = null;

        var tagStart = 0;

        while (tagStart < markup.Length && char.IsWhiteSpace(markup[tagStart]))
        {
            tagStart++;
        }

        if (tagStart + 1 >= markup.Length || markup[tagStart] != '<' || markup[tagStart + 1] is '/' or '!' or '?')
        {
            return false;
        }

        var tagEnd = EndOfStartTag(markup, tagStart);

        if (tagEnd < 0)
        {
            return false;
        }

        rewritten = string.Concat(markup[..tagStart], "<", this.AddClass(markup[(tagStart + 1)..tagEnd]), markup[tagEnd..]);
        return true;
    }

    /// <summary>
    /// Finds the <c>&gt;</c> that closes the start tag, skipping quoted attribute values.
    /// </summary>
    private static int EndOfStartTag(string markup, int tagStart)
    {
        var quote = '\0';

        for (var index = tagStart + 1; index < markup.Length; index++)
        {
            var character = markup[index];

            if (quote != '\0')
            {
                if (character == quote)
                {
                    quote = '\0';
                }
            }
            else if (character is '"' or '\'')
            {
                quote = character;
            }
            else if (character == '>')
            {
                return index;
            }
            else if (character == '<')
            {
                break;
            }
        }

        return -1;
    }

    /// <summary>
    /// Appends the class to an existing <c>class</c> attribute of the tag, or adds the attribute.
    /// </summary>
    private string AddClass(string tag)
    {
        var classAttribute = ClassAttribute().Match(tag);

        if (classAttribute.Success)
        {
            var quote = classAttribute.Value[^1];
            var valueStart = classAttribute.Index + classAttribute.Length;
            var valueEnd = tag.IndexOf(quote, valueStart);

            if (valueEnd >= valueStart)
            {
                var separator = valueEnd > valueStart && !char.IsWhiteSpace(tag[valueEnd - 1]) ? " " : string.Empty;
                return tag.Insert(valueEnd, separator + this.CssClass);
            }
        }

        var insertAt = tag.EndsWith('/') ? tag.Length - 1 : tag.Length;
        var prefix = insertAt > 0 && char.IsWhiteSpace(tag[insertAt - 1]) ? string.Empty : " ";

        return tag.Insert(insertAt, $"{prefix}class=\"{this.CssClass}\"");
    }
}
