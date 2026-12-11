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
/// <remarks>
/// A family is an interface marked <c>[Variant]</c>. The marker names the interface's property, so
/// the generator takes the parameter's type, name and doc comment from that property, and orders
/// the families by <c>Precedence</c>.
/// </remarks>
[Generator]
public sealed class HelperParameterGenerator : IIncrementalGenerator
{
    private const string ParameterAttribute = "global::Microsoft.AspNetCore.Components.Parameter";
    private const string ParameterViewType = "global::Microsoft.AspNetCore.Components.ParameterView";
    private const string TaskType = "global::System.Threading.Tasks.Task";
    private const string StringListType = "global::System.Collections.Generic.List<string>";
    private const string ClassDictionaryType = "global::System.Collections.Generic.Dictionary<string, object>";

    // The marker an interface carries to become a family. The generator never references the
    // library, so it matches the attribute by name.
    private const string VariantAttributeName = "BeerCss.Blazor.Common.VariantAttribute";

    private static readonly DiagnosticDescriptor MissingVariantProperty = new(
        id: "BSC001",
        title: "[Variant] names a property the interface does not have",
        messageFormat: "'{1}' is not a property of '{0}', so the [Variant] attribute finds no family. Name the property with nameof.",
        category: "BeerCss.Blazor",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "A renamed property must be renamed in the [Variant] attribute too, or the generator writes no parameter for the family.");

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var components = context.SyntaxProvider
            .CreateSyntaxProvider(IsCandidate, Read)
            .Where(static model => model is not null)
            .Select(static (model, _) => model!)
            .Collect();

        context.RegisterSourceOutput(components, Emit);

        // A marked interface whose property is missing would be dropped without a word by `Read`,
        // which runs on classes and cannot report on an interface. This pass visits each attribute
        // application instead, so a rename is an error and not a missing parameter.
        var missing = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                VariantAttributeName,
                static (node, _) => node is InterfaceDeclarationSyntax,
                static (attribute, _) => MissingProperty(attribute))
            .Where(static diagnostic => diagnostic is not null)
            .Select(static (diagnostic, _) => diagnostic!);

        context.RegisterSourceOutput(missing, static (context, diagnostic) =>
            context.ReportDiagnostic(diagnostic));
    }

    // A syntax-only filter cannot see an attribute on an interface, so any class with a base list
    // is a candidate and `Read` resolves the interfaces it lists.
    private static bool IsCandidate(SyntaxNode node, CancellationToken token) =>
        node is ClassDeclarationSyntax { BaseList: not null };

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

        var families = ImmutableArray.CreateBuilder<FamilyModel>();

        foreach (var contract in type.AllInterfaces)
        {
            var variant = Variant(contract);

            if (variant is null)
            {
                continue;
            }

            var declared = VariantProperty(contract, variant.Property);

            // Without the property there is no type to write and no doc comment to copy, so a marked
            // interface whose property is missing or renamed contributes no family.
            if (declared is null)
            {
                continue;
            }

            var exists = type.GetMembers(variant.Property)
                .OfType<IPropertySymbol>()
                .Any(property => !property.IsStatic);

            families.Add(new FamilyModel(
                variant.Precedence,
                variant.Property,
                declared.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                ExtensionsType(declared.Type),
                exists,
                Documentation(declared)));
        }

        if (families.Count == 0)
        {
            return null;
        }

        // `OrderBy` is stable, so families with the same `Precedence` keep the order the component
        // lists their interfaces.
        return new ComponentModel(
            type.ContainingNamespace.IsGlobalNamespace ? null : type.ContainingNamespace.ToDisplayString(),
            type.Name,
            type.TypeParameters.Select(TypeParameterModel.From).ToImmutableArray(),
            families.OrderBy(family => family.Precedence).ToImmutableArray());
    }

    /// <summary>
    /// Finds the property a marker names, on the interface or on one it inherits. A marked family may
    /// take its property from a base interface, so declared members alone are not enough.
    /// </summary>
    private static IPropertySymbol? VariantProperty(INamedTypeSymbol contract, string name) =>
        contract.GetMembers(name)
            .Concat(contract.AllInterfaces.SelectMany(parent => parent.GetMembers(name)))
            .OfType<IPropertySymbol>()
            .FirstOrDefault(property => !property.IsStatic);

    /// <summary>
    /// Reports the marker when the property it names is not on the interface. The lookup is the same
    /// one <see cref="Read"/> uses, so the error and the dropped family agree.
    /// </summary>
    private static Diagnostic? MissingProperty(GeneratorAttributeSyntaxContext context)
    {
        if (context.TargetSymbol is not INamedTypeSymbol contract)
        {
            return null;
        }

        var attribute = contract.GetAttributes().FirstOrDefault(candidate =>
            candidate.AttributeClass?.ToDisplayString() == VariantAttributeName);

        if (attribute is null)
        {
            return null;
        }

        var property = attribute.ConstructorArguments.Length == 1
            ? attribute.ConstructorArguments[0].Value as string
            : null;

        if (!string.IsNullOrWhiteSpace(property) && VariantProperty(contract, property!) is not null)
        {
            return null;
        }

        var location = attribute.ApplicationSyntaxReference?.GetSyntax().GetLocation()
            ?? context.TargetNode.GetLocation();

        return Diagnostic.Create(MissingVariantProperty, location, contract.Name, property ?? string.Empty);
    }

    /// <summary>
    /// Reads the marker from a contract, or returns <see langword="null"/> when the interface does
    /// not carry it. Only an interface in this compilation or a reference can be marked, and the
    /// attribute's property name is a constant, so no symbol lookup on the attribute is needed.
    /// </summary>
    private static VariantModel? Variant(INamedTypeSymbol contract)
    {
        var attribute = contract.GetAttributes().FirstOrDefault(candidate =>
            candidate.AttributeClass?.ToDisplayString() == VariantAttributeName);

        if (attribute is null || attribute.ConstructorArguments.Length != 1)
        {
            return null;
        }

        if (attribute.ConstructorArguments[0].Value is not string property)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(property))
        {
            return null;
        }

        var precedence = attribute.NamedArguments
            .Where(argument => argument.Key == "Precedence")
            .Select(argument => argument.Value.Value)
            .OfType<int>()
            .DefaultIfEmpty(0)
            .First();

        return new VariantModel(property, precedence);
    }

    // Every family's enum sits beside its extensions class: `TextColor` and `TextColorExtensions` in
    // the same namespace. The name is built from the property's type instead of written down twice.
    private static string ExtensionsType(ITypeSymbol type) =>
        type.ContainingNamespace is null || type.ContainingNamespace.IsGlobalNamespace
            ? "global::" + type.Name + "Extensions"
            : "global::" + type.ContainingNamespace.ToDisplayString() + "." + type.Name + "Extensions";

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
        foreach (var family in model.Families)
        {
            if (!family.Declared)
            {
                yield return FamilyProperty(family);
            }
        }

        yield return VariantClassesMethod(model);
        yield return SetParametersMethod();
    }

    private static PropertyDeclarationSyntax FamilyProperty(FamilyModel model) =>
        PropertyDeclaration(ParseTypeName(model.ValueType), Identifier(model.Property))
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

    private static MethodDeclarationSyntax VariantClassesMethod(ComponentModel model)
    {
        var statements = new List<StatementSyntax>
        {
            LocalDeclarationStatement(
                VariableDeclaration(IdentifierName("var")).AddVariables(
                    VariableDeclarator(Identifier("classes")).WithInitializer(
                        EqualsValueClause(
                            ObjectCreationExpression(ParseTypeName(StringListType))
                                .WithArgumentList(ArgumentList()))))),
        };

        foreach (var family in model.Families)
        {
            var argument = family.Argument;

            statements.Add(LocalDeclarationStatement(
                VariableDeclaration(IdentifierName("var")).AddVariables(
                    VariableDeclarator(Identifier(argument)).WithInitializer(
                        EqualsValueClause(
                            StaticCall(
                                family.ExtensionsType,
                                "ToCssClass",
                                IdentifierName(family.Property)))))));

            statements.Add(IfNotWhiteSpace(
                argument,
                ExpressionStatement(Call(IdentifierName("classes"), "Add", IdentifierName(argument)))));
        }

        statements.Add(ReturnStatement(Call(StringType, "Join", Text(" "), IdentifierName("classes"))));

        return MethodDeclaration(PredefinedType(Token(SyntaxKind.StringKeyword)), Identifier("VariantClasses"))
            .WithModifiers(TokenList(Token(SyntaxKind.PrivateKeyword)))
            .WithBody(Block(statements));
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

    /// <summary>The marker's data, read from an interface's <c>[Variant]</c> attribute.</summary>
    private sealed class VariantModel
    {
        public VariantModel(string property, int precedence)
        {
            Property = property;
            Precedence = precedence;
        }

        public string Property { get; }

        public int Precedence { get; }
    }

    private sealed class FamilyModel
    {
        public FamilyModel(
            int precedence,
            string property,
            string valueType,
            string extensionsType,
            bool declared,
            string documentation)
        {
            Precedence = precedence;
            Property = property;
            ValueType = valueType;
            ExtensionsType = extensionsType;
            Declared = declared;
            Documentation = documentation;
            Argument = char.ToLowerInvariant(property[0]) + property.Substring(1);
        }

        public int Precedence { get; }

        public string Property { get; }

        public string ValueType { get; }

        public string ExtensionsType { get; }

        public bool Declared { get; }

        public string Documentation { get; }

        /// <summary>The local variable the class list is built in: <c>TextColor</c> to <c>textColor</c>.</summary>
        public string Argument { get; }
    }

    private sealed class ComponentModel
    {
        public ComponentModel(
            string? @namespace,
            string className,
            ImmutableArray<TypeParameterModel> typeParameters,
            ImmutableArray<FamilyModel> families)
        {
            Namespace = @namespace;
            ClassName = className;
            TypeParameters = typeParameters;
            Families = families;
        }

        public string? Namespace { get; }

        public string ClassName { get; }

        public ImmutableArray<TypeParameterModel> TypeParameters { get; }

        public ImmutableArray<FamilyModel> Families { get; }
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
