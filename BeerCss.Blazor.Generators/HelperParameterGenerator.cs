using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace BeerCss.Blazor.Generators;

/// <summary>
/// Writes the members a helper interface declares but Blazor cannot inherit: the <c>[Parameter]</c>
/// property, the class list and the merge into <c>AdditionalAttributes</c>.
/// </summary>
[Generator]
public sealed class HelperParameterGenerator : IIncrementalGenerator
{
    private const string TextColorInterface = "BeerCss.Blazor.Common.IHaveTextColor";
    private const string TextColorType = "global::BeerCss.Blazor.Common.TextColor";
    private const string TextColorExtensionsType = "global::BeerCss.Blazor.Common.TextColorExtensions";
    private const string ParameterAttribute = "global::Microsoft.AspNetCore.Components.Parameter";
    private const string ParameterViewType = "global::Microsoft.AspNetCore.Components.ParameterView";
    private const string TaskType = "global::System.Threading.Tasks.Task";
    private const string StringListType = "global::System.Collections.Generic.List<string>";
    private const string ClassDictionaryType = "global::System.Collections.Generic.Dictionary<string, object>";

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

        var contract = type.AllInterfaces.First(IsTextColorInterface);
        var declared = contract.GetMembers("TextColor").OfType<IPropertySymbol>().FirstOrDefault();

        return new ComponentModel(
            type.ContainingNamespace.IsGlobalNamespace ? null : type.ContainingNamespace.ToDisplayString(),
            type.Name,
            type.TypeParameters.Select(TypeParameterModel.From).ToImmutableArray(),
            type.GetMembers("TextColor").OfType<IPropertySymbol>().Any(property => !property.IsStatic),
            declared is null ? string.Empty : Documentation(declared));
    }

    private static bool IsTextColorInterface(INamedTypeSymbol type) =>
        type.ToDisplayString() == TextColorInterface;

    private static string Documentation(IPropertySymbol property)
    {
        var xml = property.GetDocumentationCommentXml();

        if (string.IsNullOrWhiteSpace(xml))
        {
            return string.Empty;
        }

        var root = XDocument.Parse(xml).Root;

        if (root is null)
        {
            return string.Empty;
        }

        // `GetDocumentationCommentXml` resolves every `cref` to a doc-comment ID, so the copy
        // still binds in the component's namespace, where the interface's usings are absent.
        var lines = root.Nodes()
            .SelectMany(node => node.ToString().Replace("\r\n", "\n").Split('\n'))
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .Select(line => "/// " + line);

        return string.Join("\r\n", lines) + "\r\n";
    }

    private static void Emit(SourceProductionContext context, ImmutableArray<ComponentModel> models)
    {
        var written = new HashSet<string>(StringComparer.Ordinal);

        foreach (var model in models)
        {
            var hint = (model.Namespace is null ? string.Empty : model.Namespace + ".") + model.ClassName + ".g.cs";

            if (!written.Add(hint))
            {
                continue;
            }

            context.AddSource(hint, SourceText.From(Render(model), Encoding.UTF8));
        }
    }

    private static string Render(ComponentModel model)
    {
        MemberDeclarationSyntax declaration = Class(model);

        if (model.Namespace is not null)
        {
            declaration = NamespaceDeclaration(ParseName(model.Namespace))
                .WithMembers(SingletonList(declaration));
        }

        return CompilationUnit()
            .WithMembers(SingletonList(declaration))
            .NormalizeWhitespace()
            .WithLeadingTrivia(
                TriviaList(Comment("// <auto-generated/>"), EndOfLine("\r\n"))
                    .AddRange(ParseLeadingTrivia("#nullable enable\r\n")))
            .ToFullString();
    }

    private static ClassDeclarationSyntax Class(ComponentModel model)
    {
        var declaration = ClassDeclaration(model.ClassName)
            .WithModifiers(TokenList(Token(SyntaxKind.PublicKeyword), Token(SyntaxKind.PartialKeyword)));

        if (model.TypeParameters.Length > 0)
        {
            declaration = declaration.WithTypeParameterList(
                TypeParameterList(SeparatedList(model.TypeParameters.Select(parameter => TypeParameter(parameter.Name)))));
        }

        var clauses = model.TypeParameters
            .Where(parameter => parameter.Constraints.Length > 0)
            .Select(parameter => TypeParameterConstraintClause(
                IdentifierName(parameter.Name),
                SeparatedList(parameter.Constraints.Select(Constraint))))
            .ToArray();

        if (clauses.Length > 0)
        {
            declaration = declaration.WithConstraintClauses(List(clauses));
        }

        return declaration.WithMembers(List(Members(model)));
    }

    private static IEnumerable<MemberDeclarationSyntax> Members(ComponentModel model)
    {
        if (!model.DeclaresTextColor)
        {
            yield return TextColorProperty(model);
        }

        yield return VariantClassesMethod();
        yield return SetParametersMethod();
    }

    private static PropertyDeclarationSyntax TextColorProperty(ComponentModel model) =>
        PropertyDeclaration(ParseTypeName(TextColorType), Identifier("TextColor"))
            .WithAttributeLists(SingletonList(
                AttributeList(SingletonSeparatedList(Attribute(ParseName(ParameterAttribute))))))
            .WithModifiers(TokenList(Token(SyntaxKind.PublicKeyword)))
            .WithAccessorList(AccessorList(List(new[]
            {
                AccessorDeclaration(SyntaxKind.GetAccessorDeclaration)
                    .WithSemicolonToken(Token(SyntaxKind.SemicolonToken)),
                AccessorDeclaration(SyntaxKind.SetAccessorDeclaration)
                    .WithSemicolonToken(Token(SyntaxKind.SemicolonToken)),
            })))
            .WithLeadingTrivia(ParseLeadingTrivia(model.Documentation));

    private static MethodDeclarationSyntax VariantClassesMethod()
    {
        var classes = LocalDeclarationStatement(
            VariableDeclaration(IdentifierName("var")).AddVariables(
                VariableDeclarator(Identifier("classes")).WithInitializer(
                    EqualsValueClause(
                        ObjectCreationExpression(ParseTypeName(StringListType))
                            .WithArgumentList(ArgumentList())))));

        var textColor = LocalDeclarationStatement(
            VariableDeclaration(IdentifierName("var")).AddVariables(
                VariableDeclarator(Identifier("textColor")).WithInitializer(
                    EqualsValueClause(
                        StaticCall(TextColorExtensionsType, "ToCssClass", IdentifierName("TextColor"))))));

        var addClass = IfNotWhiteSpace(
            "textColor",
            ExpressionStatement(Call(IdentifierName("classes"), "Add", IdentifierName("textColor"))));

        var @return = ReturnStatement(Call(StringType, "Join", Text(" "), IdentifierName("classes")));

        return MethodDeclaration(PredefinedType(Token(SyntaxKind.StringKeyword)), Identifier("VariantClasses"))
            .WithModifiers(TokenList(Token(SyntaxKind.PrivateKeyword)))
            .WithBody(Block(classes, textColor, addClass, @return));
    }

    private static MethodDeclarationSyntax SetParametersMethod()
    {
        var readClass = ExpressionStatement(Call(
            IdentifierName("parameters"),
            GenericName("TryGetValue").WithTypeArgumentList(TypeArgumentList(
                SingletonSeparatedList<TypeSyntax>(StringType))),
            Argument(Text("class")),
            Argument(DeclarationExpression(
                    IdentifierName("var"),
                    SingleVariableDesignation(Identifier("callerClass"))))
                .WithRefKindKeyword(Token(SyntaxKind.OutKeyword))));

        // Whether the view carries the attributes tells a class the caller passed from one this method
        // wrote on an earlier render: `base` only assigns what the view carries, so a missing dictionary
        // leaves the old one, with the old class, in place.
        var readAttributes = LocalDeclarationStatement(
            VariableDeclaration(IdentifierName("var")).AddVariables(
                VariableDeclarator(Identifier("hasCallerAttributes")).WithInitializer(
                    EqualsValueClause(Call(
                        IdentifierName("parameters"),
                        GenericName("TryGetValue").WithTypeArgumentList(TypeArgumentList(
                            SingletonSeparatedList<TypeSyntax>(PredefinedType(Token(SyntaxKind.ObjectKeyword))))),
                        Argument(Text("AdditionalAttributes")),
                        Argument(DeclarationExpression(IdentifierName("var"), DiscardDesignation()))
                            .WithRefKindKeyword(Token(SyntaxKind.OutKeyword)))))));

        var callBase = ExpressionStatement(AwaitExpression(
            Call(BaseExpression(), "SetParametersAsync", IdentifierName("parameters"))));

        var classes = LocalDeclarationStatement(
            VariableDeclaration(IdentifierName("var")).AddVariables(
                VariableDeclarator(Identifier("classes")).WithInitializer(
                    EqualsValueClause(
                        ObjectCreationExpression(ParseTypeName(StringListType))
                            .WithArgumentList(ArgumentList())))));

        var addCallerClass = IfNotWhiteSpace(
            "callerClass",
            ExpressionStatement(Call(IdentifierName("classes"), "Add", IdentifierName("callerClass"))));

        var variants = LocalDeclarationStatement(
            VariableDeclaration(IdentifierName("var")).AddVariables(
                VariableDeclarator(Identifier("variants")).WithInitializer(
                    EqualsValueClause(InvocationExpression(IdentifierName("VariantClasses"))))));

        var addVariants = IfNotWhiteSpace(
            "variants",
            ExpressionStatement(Call(IdentifierName("classes"), "Add", IdentifierName("variants"))));

        var keepCallerClass = BinaryExpression(
            SyntaxKind.LogicalOrExpression,
            IdentifierName("hasCallerAttributes"),
            PrefixUnaryExpression(
                SyntaxKind.LogicalNotExpression,
                Call(IdentifierName("AdditionalAttributes"), "ContainsKey", Text("class"))));

        var dropClass = LocalDeclarationStatement(
            VariableDeclaration(IdentifierName("var")).AddVariables(
                VariableDeclarator(Identifier("withoutClass")).WithInitializer(
                    EqualsValueClause(
                        ObjectCreationExpression(ParseTypeName(ClassDictionaryType)).WithArgumentList(
                            ArgumentList(SingletonSeparatedList(
                                Argument(IdentifierName("AdditionalAttributes")))))))));

        var removeClass = ExpressionStatement(Call(IdentifierName("withoutClass"), "Remove", Text("class")));

        var writeWithoutClass = ExpressionStatement(AssignmentExpression(
            SyntaxKind.SimpleAssignmentExpression,
            IdentifierName("AdditionalAttributes"),
            IdentifierName("withoutClass")));

        var empty = IfStatement(
            BinaryExpression(
                SyntaxKind.EqualsExpression,
                MemberAccessExpression(
                    SyntaxKind.SimpleMemberAccessExpression,
                    IdentifierName("classes"),
                    IdentifierName("Count")),
                LiteralExpression(SyntaxKind.NumericLiteralExpression, Literal(0))),
            Block(
                IfStatement(keepCallerClass, Block(ReturnStatement())),
                dropClass,
                removeClass,
                writeWithoutClass,
                ReturnStatement()));

        var attributes = LocalDeclarationStatement(
            VariableDeclaration(IdentifierName("var")).AddVariables(
                VariableDeclarator(Identifier("attributes")).WithInitializer(
                    EqualsValueClause(
                        ObjectCreationExpression(ParseTypeName(ClassDictionaryType)).WithArgumentList(
                            ArgumentList(SingletonSeparatedList(
                                Argument(IdentifierName("AdditionalAttributes")))))))));

        var setClass = ExpressionStatement(AssignmentExpression(
            SyntaxKind.SimpleAssignmentExpression,
            ElementAccessExpression(IdentifierName("attributes")).WithArgumentList(
                BracketedArgumentList(SingletonSeparatedList(Argument(Text("class"))))),
            Call(StringType, "Join", Text(" "), IdentifierName("classes"))));

        var writeAttributes = ExpressionStatement(AssignmentExpression(
            SyntaxKind.SimpleAssignmentExpression,
            IdentifierName("AdditionalAttributes"),
            IdentifierName("attributes")));

        return MethodDeclaration(ParseTypeName(TaskType), Identifier("SetParametersAsync"))
            .WithModifiers(TokenList(
                Token(SyntaxKind.PublicKeyword),
                Token(SyntaxKind.OverrideKeyword),
                Token(SyntaxKind.AsyncKeyword)))
            .WithParameterList(ParameterList(SingletonSeparatedList(
                Parameter(Identifier("parameters")).WithType(ParseTypeName(ParameterViewType)))))
            .WithBody(Block(
                readClass,
                readAttributes,
                callBase,
                classes,
                addCallerClass,
                variants,
                addVariants,
                empty,
                attributes,
                setClass,
                writeAttributes));
    }

    private static IfStatementSyntax IfNotWhiteSpace(string name, StatementSyntax body) =>
        IfStatement(
            PrefixUnaryExpression(
                SyntaxKind.LogicalNotExpression,
                Call(StringType, "IsNullOrWhiteSpace", IdentifierName(name))),
            Block(body));

    private static TypeParameterConstraintSyntax Constraint(string constraint) => constraint switch
    {
        "class" => ClassOrStructConstraint(SyntaxKind.ClassConstraint),
        "struct" => ClassOrStructConstraint(SyntaxKind.StructConstraint),
        "unmanaged" => ClassOrStructConstraint(SyntaxKind.StructConstraint)
            .WithClassOrStructKeyword(Token(SyntaxKind.UnmanagedKeyword)),
        "notnull" => TypeConstraint(IdentifierName("notnull")),
        "new()" => ConstructorConstraint(),
        _ => TypeConstraint(ParseTypeName(constraint)),
    };

    private static PredefinedTypeSyntax StringType => PredefinedType(Token(SyntaxKind.StringKeyword));

    private static InvocationExpressionSyntax StaticCall(string type, string method, params ExpressionSyntax[] arguments) =>
        Call(ParseName(type), method, arguments);

    private static InvocationExpressionSyntax Call(
        ExpressionSyntax target,
        string method,
        params ExpressionSyntax[] arguments) =>
        Call(target, IdentifierName(method), arguments.Select(argument => Argument(argument)).ToArray());

    private static InvocationExpressionSyntax Call(
        ExpressionSyntax target,
        SimpleNameSyntax method,
        params ArgumentSyntax[] arguments) =>
        InvocationExpression(MemberAccessExpression(
                SyntaxKind.SimpleMemberAccessExpression,
                target,
                method))
            .WithArgumentList(ArgumentList(SeparatedList(arguments)));

    private static LiteralExpressionSyntax Text(string value) =>
        LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(value));

    private sealed class ComponentModel
    {
        public ComponentModel(
            string? @namespace,
            string className,
            ImmutableArray<TypeParameterModel> typeParameters,
            bool declaresTextColor,
            string documentation)
        {
            Namespace = @namespace;
            ClassName = className;
            TypeParameters = typeParameters;
            DeclaresTextColor = declaresTextColor;
            Documentation = documentation;
        }

        public string? Namespace { get; }

        public string ClassName { get; }

        public ImmutableArray<TypeParameterModel> TypeParameters { get; }

        public bool DeclaresTextColor { get; }

        public string Documentation { get; }
    }

    private sealed class TypeParameterModel
    {
        private TypeParameterModel(string name, ImmutableArray<string> constraints)
        {
            Name = name;
            Constraints = constraints;
        }

        public string Name { get; }

        public ImmutableArray<string> Constraints { get; }

        public static TypeParameterModel From(ITypeParameterSymbol parameter)
        {
            var constraints = ImmutableArray.CreateBuilder<string>();

            if (parameter.HasUnmanagedTypeConstraint)
            {
                constraints.Add("unmanaged");
            }
            else if (parameter.HasValueTypeConstraint)
            {
                constraints.Add("struct");
            }

            if (parameter.HasReferenceTypeConstraint)
            {
                constraints.Add("class");
            }

            if (parameter.HasNotNullConstraint)
            {
                constraints.Add("notnull");
            }

            constraints.AddRange(parameter.ConstraintTypes.Select(
                constraint => constraint.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)));

            if (parameter.HasConstructorConstraint
                && !parameter.HasValueTypeConstraint
                && !parameter.HasUnmanagedTypeConstraint)
            {
                constraints.Add("new()");
            }

            return new TypeParameterModel(parameter.Name, constraints.ToImmutable());
        }
    }
}
