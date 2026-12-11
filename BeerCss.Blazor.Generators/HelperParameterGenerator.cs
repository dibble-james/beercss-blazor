using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace BeerCss.Blazor.Generators;

/// <summary>
/// Writes the members a helper interface declares but Blazor cannot inherit: the <c>[Parameter]</c>
/// property, the class list and the merge into <c>AdditionalAttributes</c>.
/// </summary>
[Generator]
public sealed class HelperParameterGenerator : IIncrementalGenerator
{
    private const string TextColorInterface = "BeerCss.Blazor.Common.IHaveTextColor";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var components = context.SyntaxProvider
            .CreateSyntaxProvider(IsCandidate, Read)
            .Where(static model => model is not null)
            .Select(static (model, _) => model!)
            .Collect();

        context.RegisterSourceOutput(components, Emit);
    }

    private static bool IsCandidate(SyntaxNode node, CancellationToken token) =>
        node is ClassDeclarationSyntax { BaseList: not null } declaration
        && declaration.BaseList.Types.Any(type => type.Type is IdentifierNameSyntax name
                                                  && name.Identifier.ValueText == "IHaveTextColor");

    private static ComponentModel? Read(GeneratorSyntaxContext context, CancellationToken token)
    {
        if (context.Node is not ClassDeclarationSyntax declaration)
        {
            return null;
        }

        if (context.SemanticModel.GetDeclaredSymbol(declaration, token) is not INamedTypeSymbol type)
        {
            return null;
        }

        if (type.ContainingType is not null)
        {
            return null;
        }

        if (!type.AllInterfaces.Any(IsTextColorInterface))
        {
            return null;
        }

        var typeParameters = type.TypeParameters.Length == 0
            ? string.Empty
            : "<" + string.Join(", ", type.TypeParameters.Select(parameter => parameter.Name)) + ">";

        var contract = type.AllInterfaces.First(IsTextColorInterface);
        var declared = contract.GetMembers("TextColor").OfType<IPropertySymbol>().FirstOrDefault();

        return new ComponentModel(
            type.ContainingNamespace.IsGlobalNamespace
                ? "BeerCss.Blazor.Components"
                : type.ContainingNamespace.ToDisplayString(),
            type.Name,
            typeParameters,
            BuildConstraints(type),
            type.GetMembers("TextColor").OfType<IPropertySymbol>().Any(property => !property.IsStatic),
            declared is null ? string.Empty : Documentation(declared));
    }

    private static bool IsTextColorInterface(INamedTypeSymbol type) =>
        type.ToDisplayString() == TextColorInterface;

    private static string BuildConstraints(INamedTypeSymbol type)
    {
        if (type.TypeParameters.Length == 0)
        {
            return string.Empty;
        }

        var builder = new StringBuilder();

        foreach (var parameter in type.TypeParameters)
        {
            var clauses = new List<string>();

            if (parameter.HasUnmanagedTypeConstraint)
            {
                clauses.Add("unmanaged");
            }
            else if (parameter.HasValueTypeConstraint)
            {
                clauses.Add("struct");
            }

            if (parameter.HasReferenceTypeConstraint)
            {
                clauses.Add("class");
            }

            if (parameter.HasNotNullConstraint)
            {
                clauses.Add("notnull");
            }

            foreach (var constraint in parameter.ConstraintTypes)
            {
                clauses.Add(constraint.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat));
            }

            if (parameter.HasConstructorConstraint
                && !parameter.HasValueTypeConstraint
                && !parameter.HasUnmanagedTypeConstraint)
            {
                clauses.Add("new()");
            }

            if (clauses.Count > 0)
            {
                builder.Append(" where ").Append(parameter.Name).Append(" : ").Append(string.Join(", ", clauses));
            }
        }

        return builder.ToString();
    }

    private static string Documentation(IPropertySymbol property)
    {
        var xml = property.GetDocumentationCommentXml();

        if (string.IsNullOrWhiteSpace(xml))
        {
            return string.Empty;
        }

        try
        {
            var root = XDocument.Parse(xml).Root;

            if (root is null)
            {
                return string.Empty;
            }

            var builder = new StringBuilder();

            foreach (var node in root.Nodes())
            {
                foreach (var line in node.ToString().Replace("\r\n", "\n").Split('\n'))
                {
                    builder.Append("        ///");
                    var trimmed = line.Trim();

                    if (trimmed.Length > 0)
                    {
                        builder.Append(' ').Append(trimmed);
                    }

                    builder.Append('\n');
                }
            }

            return builder.ToString();
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    private static void Emit(SourceProductionContext context, ImmutableArray<ComponentModel> models)
    {
        var written = new HashSet<string>(StringComparer.Ordinal);

        foreach (var model in models)
        {
            var hint = model.Namespace + "." + model.ClassName + ".g.cs";

            if (!written.Add(hint))
            {
                continue;
            }

            context.AddSource(hint, SourceText.From(Render(model), Encoding.UTF8));
        }
    }

    private static string Render(ComponentModel model)
    {
        var builder = new StringBuilder();
        builder.AppendLine("// <auto-generated/>");
        builder.AppendLine("#nullable enable");
        builder.AppendLine();
        builder.Append("namespace ").Append(model.Namespace).AppendLine();
        builder.AppendLine("{");
        builder.Append("    public partial class ").Append(model.ClassName).Append(model.TypeParameters)
            .Append(model.Constraints).AppendLine();
        builder.AppendLine("    {");

        if (!model.DeclaresTextColor)
        {
            builder.Append(model.Documentation);
            builder.AppendLine("        [global::Microsoft.AspNetCore.Components.Parameter]");
            builder.AppendLine("        public global::BeerCss.Blazor.Common.TextColor TextColor { get; set; }");
            builder.AppendLine();
        }

        builder.AppendLine("        private string VariantClasses()");
        builder.AppendLine("        {");
        builder.AppendLine("            var classes = new global::System.Collections.Generic.List<string>();");
        builder.AppendLine("            var textColor = global::BeerCss.Blazor.Common.TextColorExtensions.ToCssClass(TextColor);");
        builder.AppendLine("            if (!string.IsNullOrEmpty(textColor))");
        builder.AppendLine("            {");
        builder.AppendLine("                classes.Add(textColor);");
        builder.AppendLine("            }");
        builder.AppendLine();
        builder.AppendLine("            return string.Join(\" \", classes);");
        builder.AppendLine("        }");
        builder.AppendLine();
        builder.AppendLine("        public override async global::System.Threading.Tasks.Task SetParametersAsync(global::Microsoft.AspNetCore.Components.ParameterView parameters)");
        builder.AppendLine("        {");
        builder.AppendLine("            parameters.TryGetValue<string>(\"class\", out var callerClass);");
        builder.AppendLine("            await base.SetParametersAsync(parameters);");
        builder.AppendLine();
        builder.AppendLine("            var classes = new global::System.Collections.Generic.List<string>();");
        builder.AppendLine("            if (!string.IsNullOrWhiteSpace(callerClass))");
        builder.AppendLine("            {");
        builder.AppendLine("                classes.Add(callerClass);");
        builder.AppendLine("            }");
        builder.AppendLine();
        builder.AppendLine("            var variants = VariantClasses();");
        builder.AppendLine("            if (!string.IsNullOrWhiteSpace(variants))");
        builder.AppendLine("            {");
        builder.AppendLine("                classes.Add(variants);");
        builder.AppendLine("            }");
        builder.AppendLine();
        builder.AppendLine("            if (classes.Count == 0)");
        builder.AppendLine("            {");
        builder.AppendLine("                return;");
        builder.AppendLine("            }");
        builder.AppendLine();
        builder.AppendLine("            var attributes = new global::System.Collections.Generic.Dictionary<string, object>(AdditionalAttributes);");
        builder.AppendLine("            attributes[\"class\"] = string.Join(\" \", classes);");
        builder.AppendLine("            AdditionalAttributes = attributes;");
        builder.AppendLine("        }");
        builder.AppendLine("    }");
        builder.AppendLine("}");

        return builder.ToString();
    }

    private sealed class ComponentModel
    {
        public ComponentModel(
            string @namespace,
            string className,
            string typeParameters,
            string constraints,
            bool declaresTextColor,
            string documentation)
        {
            Namespace = @namespace;
            ClassName = className;
            TypeParameters = typeParameters;
            Constraints = constraints;
            DeclaresTextColor = declaresTextColor;
            Documentation = documentation;
        }

        public string Namespace { get; }

        public string ClassName { get; }

        public string TypeParameters { get; }

        public string Constraints { get; }

        public bool DeclaresTextColor { get; }

        public string Documentation { get; }
    }
}
