using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;

namespace TypedConfigGen;

internal enum ConfigValueKind
{
    String,
    Integer,
    Boolean,
    Number,
}

internal sealed class ConfigProperty
{
    public ConfigProperty(string name, ConfigValueKind kind, string clrType, string defaultLiteral)
    {
        Name = name;
        Kind = kind;
        ClrType = clrType;
        DefaultLiteral = defaultLiteral;
    }

    public string Name { get; }

    public ConfigValueKind Kind { get; }

    public string ClrType { get; }

    public string DefaultLiteral { get; }
}

internal static class ConfigSchemaReader
{
    public static IReadOnlyList<ConfigProperty> Read(string json, string sectionName)
    {
        var properties = new List<ConfigProperty>();
        using var document = JsonDocument.Parse(json);

        if (document.RootElement.ValueKind != JsonValueKind.Object ||
            !document.RootElement.TryGetProperty(sectionName, out var section) ||
            section.ValueKind != JsonValueKind.Object)
        {
            return properties;
        }

        foreach (var entry in section.EnumerateObject())
        {
            if (entry.Value.ValueKind is JsonValueKind.Object or JsonValueKind.Array)
            {
                // Nested sections are modelled by their own [ConfigSection] classes.
                continue;
            }

            properties.Add(entry.Value.ValueKind switch
            {
                JsonValueKind.Number when entry.Value.TryGetInt32(out var integer) =>
                    new ConfigProperty(entry.Name, ConfigValueKind.Integer, "int", integer.ToString(CultureInfo.InvariantCulture)),
                JsonValueKind.Number =>
                    new ConfigProperty(entry.Name, ConfigValueKind.Number, "double", entry.Value.GetDouble().ToString("R", CultureInfo.InvariantCulture)),
                JsonValueKind.True =>
                    new ConfigProperty(entry.Name, ConfigValueKind.Boolean, "bool", "true"),
                JsonValueKind.False =>
                    new ConfigProperty(entry.Name, ConfigValueKind.Boolean, "bool", "false"),
                JsonValueKind.String =>
                    new ConfigProperty(entry.Name, ConfigValueKind.String, "string", JsonSerializer.Serialize(entry.Value.GetString() ?? string.Empty)),
                _ =>
                    new ConfigProperty(entry.Name, ConfigValueKind.String, "string", "\"\""),
            });
        }

        return properties;
    }
}
