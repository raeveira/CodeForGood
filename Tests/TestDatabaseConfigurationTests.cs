using Microsoft.Extensions.Configuration;

namespace CodeForGood.Tests;

public class TestDatabaseConfigurationTests
{
    [Fact]
    public void GetConnectionString_UsesConfiguredTestConnection()
    {
        // Arrange
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string, string?> { ["ConnectionStrings:DefaultConnection"] = "Host=test-server;Username=test-user" }).Build();

        // Act
        string result = TestDatabaseConfiguration.GetConnectionString(configuration, null);

        // Assert
        Assert.Equal("Host=test-server;Username=test-user", result);
    }

    [Fact]
    public void GetConnectionString_EnvironmentOverrideTakesPrecedence()
    {
        // Arrange
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string, string?> { ["ConnectionStrings:DefaultConnection"] = "Host=configured-server" }).Build();

        // Act
        string result = TestDatabaseConfiguration.GetConnectionString(configuration, "Host=override-server");

        // Assert
        Assert.Equal("Host=override-server", result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void GetConnectionString_WhenMissingOrEmpty_Throws(string? environmentConnection)
    {
        // Arrange
        IConfiguration configuration = new ConfigurationBuilder().Build();

        // Act
        Action act = () => TestDatabaseConfiguration.GetConnectionString(configuration, environmentConnection);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }
}
