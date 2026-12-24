using Microsoft.Extensions.Configuration;
using TypedConfigGen;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddEnvironmentVariables()
    .Build();

var database = DatabaseConfig.FromConfiguration(configuration);
Console.WriteLine($"ConnectionString: {database.ConnectionString}");
Console.WriteLine($"MaxRetries: {database.MaxRetries}, EnablePooling: {database.EnablePooling}, Timeout: {database.CommandTimeoutSeconds}s");

[ConfigSection("Database")]
public partial class DatabaseConfig
{
}
