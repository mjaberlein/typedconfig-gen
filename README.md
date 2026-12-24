# TypedConfigGen

TypedConfigGen is an incremental C# source generator that turns sections of
`appsettings.json` into strongly typed properties at compile time. No reflection,
no runtime configuration binding, and no trimming surprises.

Mark a `partial class` with `[ConfigSection("...")]`, add `appsettings.json` as an
`AdditionalFiles` item, and the generator emits the properties plus a
`FromConfiguration(IConfiguration)` factory that parses typed values.

## Why

- **Compile-time shape.** Rename a key in `appsettings.json` and the generated
  property changes with it; there is no dictionary lookup hiding in application code.
- **AOT friendly.** The generated code uses plain property initializers and
  `TryParse`, so it works with NativeAOT and trimming.
- **Small surface.** One attribute, one generator, no MSBuild targets beyond
  the standard analyzer wiring.

## Target frameworks

| Component | Target framework |
| --- | --- |
| `TypedConfigGen` generator | `netstandard2.0` (Roslyn 4.12+) |
| Sample console app | `net9.0` |

## Install

Reference the generator project (or package) as an analyzer and copy the
attribute into the compilation:

```xml
<ProjectReference Include="../../src/TypedConfigGen/TypedConfigGen.csproj"
                  OutputItemType="Analyzer"
                  ReferenceOutputAssembly="true" />

<AdditionalFiles Include="appsettings.json" />
```

`Microsoft.Extensions.Configuration.IConfiguration` must be available in the
consuming project; the generated factory references it by full name.

## Usage

`appsettings.json`:

```json
{
  "Database": {
    "ConnectionString": "Host=localhost;Port=5432;Database=orders",
    "MaxRetries": 3,
    "EnablePooling": true,
    "CommandTimeoutSeconds": 30.5
  }
}
```

`Program.cs`:

```csharp
using Microsoft.Extensions.Configuration;
using TypedConfigGen;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddEnvironmentVariables()
    .Build();

var database = DatabaseConfig.FromConfiguration(configuration);
Console.WriteLine(database.ConnectionString);

[ConfigSection("Database")]
public partial class DatabaseConfig
{
}
```

Generated members for the sample above:

```csharp
public partial class DatabaseConfig
{
    public string ConnectionString { get; init; } = "Host=localhost;Port=5432;Database=orders";
    public int MaxRetries { get; init; } = 3;
    public bool EnablePooling { get; init; } = true;
    public double CommandTimeoutSeconds { get; init; } = 30.5;

    public static DatabaseConfig FromConfiguration(IConfiguration configuration) { /* ... */ }
}
```

Supported value kinds: `string`, `int`, `bool`, and `double`. Nested objects and
arrays are skipped; model them as separate `[ConfigSection]` classes.

## Analyzer rules

| ID | Severity | Meaning |
| --- | --- | --- |
| `TCG001` | Warning | No `appsettings.json` `AdditionalText` was supplied. |
| `TCG002` | Warning | The requested section is missing from `appsettings.json`. |
| `TCG003` | Error | `appsettings.json` could not be parsed as JSON. |

## Layout

```
src/TypedConfigGen/            generator project and attribute
  ConfigSectionAttribute.cs    [ConfigSection("...")] marker
  ConfigSchemaReader.cs        reads a section from appsettings.json
  ConfigSectionGenerator.cs    incremental generator and diagnostics
samples/ConsoleApp/            runnable sample using the generated factory
```

Build the sample with `dotnet run --project samples/ConsoleApp`.
