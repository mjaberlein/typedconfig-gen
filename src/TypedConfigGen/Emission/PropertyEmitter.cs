namespace TypedConfigGen.Emission;

/// <summary>
/// Builds the generated property declarations and binding expressions, checking the
/// matching <c>TYPEDCONFIG_*</c> environment variable before appsettings.json.
/// </summary>
internal static class PropertyEmitter
{
    public static string Declaration(ConfigProperty property) =>
        "    public " + property.ClrType + " " + property.Name + " { get; init; } = " + property.DefaultLiteral + ";";

    public static string ReadExpression(ConfigProperty property, string sectionName, int index)
    {
        var envName = EnvironmentOverrides.NameFor(sectionName, property.Name);
        var key = Quote(property.Name);
        var value = "global::System.Environment.GetEnvironmentVariable(" + Quote(envName) + ") ?? section[" + key + "]";

        return property.Kind switch
        {
            ConfigValueKind.Integer =>
                "global::System.Int32.TryParse(" + value + ", global::System.Globalization.NumberStyles.Integer, " +
                "global::System.Globalization.CultureInfo.InvariantCulture, out var v" + index + ") ? v" + index + " : " + property.DefaultLiteral,
            ConfigValueKind.Number =>
                "global::System.Double.TryParse(" + value + ", global::System.Globalization.NumberStyles.Float, " +
                "global::System.Globalization.CultureInfo.InvariantCulture, out var v" + index + ") ? v" + index + " : " + property.DefaultLiteral,
            ConfigValueKind.Boolean =>
                "global::System.Boolean.TryParse(" + value + ", out var v" + index + ") ? v" + index + " : " + property.DefaultLiteral,
            _ => value + " ?? " + property.DefaultLiteral,
        };
    }

    public static string Quote(string value) => Microsoft.CodeAnalysis.CSharp.SymbolDisplay.FormatLiteral(value, quote: true);
}
