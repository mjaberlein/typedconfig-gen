using System;

namespace TypedConfigGen;

/// <summary>
/// Marks a partial class as a strongly typed view of a configuration section.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class ConfigSectionAttribute : Attribute
{
    public ConfigSectionAttribute(string sectionName)
    {
        SectionName = sectionName;
    }

    /// <summary>Name of the top-level appsettings.json section to generate from.</summary>
    public string SectionName { get; }
}
