namespace BeerCss.Blazor.Common;

using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.RenderTree;

public abstract class CssClassInjector : ComponentBase
{
    [Parameter, EditorRequired]
    public required RenderFragment ChildContent { get; set; }

    protected abstract string CssClass { get; }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "BL0006:Do not use RenderTree types", Justification = "<Pending>")]
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        base.BuildRenderTree(builder);

        builder.AddContent(0, this.ChildContent);

        var frames = builder.GetFrames();
        var childContentMarkup = frames.Count == 2 && frames.Array[1].FrameType == RenderTreeFrameType.Markup
            ? frames.Array[1].MarkupContent
            : null;
        builder.Clear();

        if (string.IsNullOrWhiteSpace(childContentMarkup))
        {
            throw new InvalidOperationException(
                $"{this.GetType().Name} adds \"{this.CssClass}\" to the one element inside it, so ChildContent "
                + "must be a single literal element such as <div class=\"medium\"></div>. Put the class on the "
                + $"element instead: <div class=\"medium {this.CssClass}\"></div>.");
        }

        var firstOpeningBraceIndex = childContentMarkup.IndexOf('<');
        var firstClosingBraceIndex = childContentMarkup.IndexOf('>');

        var elementDefinition = childContentMarkup[firstOpeningBraceIndex..(firstClosingBraceIndex + 1)];

        var classStart = elementDefinition.IndexOf("class", StringComparison.InvariantCultureIgnoreCase);

        var newMarkup = new StringBuilder();

        if (classStart == -1)
        {
            newMarkup.Append(childContentMarkup[firstOpeningBraceIndex..firstClosingBraceIndex]);
            newMarkup.Append(CultureInfo.CurrentCulture, @$" class=""{this.CssClass}""");
            newMarkup.Append(childContentMarkup[firstClosingBraceIndex..]);
        }
        else
        {
            var classEnd = elementDefinition.IndexOf('"', classStart + 7);
            var cssClass = elementDefinition[(classStart + 7)..classEnd];
            cssClass += $" {this.CssClass}";

            newMarkup.Append(childContentMarkup[firstOpeningBraceIndex..(firstOpeningBraceIndex + classStart)]);
            newMarkup.Append(@"class=""");
            newMarkup.Append(cssClass);
            newMarkup.Append(childContentMarkup[(firstOpeningBraceIndex + classEnd)..]);
        }

        builder.AddMarkupContent(0, newMarkup.ToString());
    }
}
