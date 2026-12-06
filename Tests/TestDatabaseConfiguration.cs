using Microsoft.Extensions.Configuration;

namespace CodeForGood.Tests;

internal static class TestDatabaseConfiguration
{
    public static string GetConnectionString()
    {
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddUserSecrets(typeof(TestDatabaseConfiguration).Assembly, optional: true)
            .Build();

        return GetConnectionString(configuration, Environment.GetEnvironmentVariable("CFG_TEST_POSTGRES"));
    }

    internal static string GetConnectionString(IConfiguration configuration, string? environmentConnection)
    {
        string? connection = environmentConnection ?? configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connection))
            throw new InvalidOperationException("Configure the test ConnectionStrings:DefaultConnection or CFG_TEST_POSTGRES.");
        return connection;
    }
}
