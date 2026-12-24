using System.Text;

namespace TypedConfigGen.Emission;

/// <summary>
/// Maps configuration sections and keys to <c>TYPEDCONFIG_*</c> environment variable names.
/// </summary>
internal static class EnvironmentOverrides
{
    private const string Prefix = "TYPEDCONFIG_";

    public static string NameFor(string sectionName, string key) =>
        Prefix + Sanitize(sectionName) + "_" + Sanitize(key);

    private static string Sanitize(string value)
    {
        var builder = new StringBuilder(value.Length);
        foreach (var ch in value)
        {
            builder.Append(char.IsLetterOrDigit(ch) ? char.ToUpperInvariant(ch) : '_');
        }

        return builder.ToString();
    }
}
