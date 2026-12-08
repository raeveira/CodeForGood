using Application;
using Application.Deals;
using Application.Messages;
using Application.Modules;
using Application.Requirements;
using Infrastructure;
using Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace CodeForGood.Tests;

public class ServiceIntegrationTests
{
    [Fact]
    public async Task DealService_Create_PersistsForAnotherScope()
    {
        // Arrange
        await using ServiceTestDatabase database = await ServiceTestDatabase.CreateAsync();
        IDealService service = database.Services.GetRequiredService<IDealService>();
        DateOnly deadline = DateOnly.FromDateTime(DateTime.Today.AddDays(30));

        // Act
        service.Create("Website", "Customer", "Details", deadline);

        // Assert
        using IServiceScope scope = database.CreateScope();
        DealResponseDto deal = Assert.Single(scope.ServiceProvider.GetRequiredService<IDealService>().GetAll());
        Assert.Equal("Website", deal.Title);
        Assert.Equal("Customer", deal.Customer);
        Assert.Equal(deadline, deal.EstimatedDeadline);
        Assert.Equal("Talking Stage", deal.Status);
    }

    [Fact]
    public async Task ModuleService_Add_PersistsForAnotherScope()
    {
        // Arrange
        await using ServiceTestDatabase database = await ServiceTestDatabase.CreateAsync();
        ModuleService service = database.Services.GetRequiredService<ModuleService>();

        // Act
        service.Add(" Login ", EIntegrationComplexity.CustomIntegration);

        // Assert
        using IServiceScope scope = database.CreateScope();
        Module module = Assert.Single(scope.ServiceProvider.GetRequiredService<ModuleService>().GetAll());
        Assert.Equal("Login", module.Name);
        Assert.Equal(EIntegrationComplexity.CustomIntegration, module.Complexity);
    }

    [Fact]
    public async Task ModuleRepository_DuplicateName_ReturnsDomainError()
    {
        await using ServiceTestDatabase database = await ServiceTestDatabase.CreateAsync();
        IModuleRepository modules = database.Services.GetRequiredService<IModuleRepository>();
        modules.Add(Module.Create("Login", EIntegrationComplexity.PlugAndPlay));

        Assert.Throws<DuplicateModuleNameException>(() =>
            modules.Add(Module.Create("Login", EIntegrationComplexity.CustomIntegration)));
        Assert.Single(modules.GetAll());
    }

    [Fact]
    public async Task ModuleRepository_RenameToDuplicate_ReturnsDomainError()
    {
        await using ServiceTestDatabase database = await ServiceTestDatabase.CreateAsync();
        IModuleRepository modules = database.Services.GetRequiredService<IModuleRepository>();
        modules.Add(Module.Create("Login", EIntegrationComplexity.PlugAndPlay));
        Module other = Module.Create("Reporting", EIntegrationComplexity.CustomIntegration);
        modules.Add(other);
        other.Update("Login", EIntegrationComplexity.CustomIntegration);

        Assert.Throws<DuplicateModuleNameException>(() => modules.Update(other));
        Assert.Equal("Reporting", modules.GetById(other.Id)!.Name);
    }

    [Fact]
    public async Task RequirementService_UpdateModules_PersistsRelationship()
    {
        // Arrange
        await using ServiceTestDatabase database = await ServiceTestDatabase.CreateAsync();
        IDealService deals = database.Services.GetRequiredService<IDealService>();
        IRequirementService requirements = database.Services.GetRequiredService<IRequirementService>();
        ModuleService modules = database.Services.GetRequiredService<ModuleService>();
        deals.Create("Website", "Customer", "Details", DateOnly.FromDateTime(DateTime.Today.AddDays(30)));
        Guid dealId = Assert.Single(deals.GetAll()).Id;
        requirements.CreateRequirement(dealId, "Login", "Users can sign in", ERequirementType.Technical, ERequirementPriority.High);
        Guid requirementId = Assert.Single(requirements.GetRequirementsForDeal(dealId)).Id;
        modules.Add("Authentication", EIntegrationComplexity.PlugAndPlay);
        Guid moduleId = Assert.Single(modules.GetAll()).Id;

        // Act
        requirements.UpdateModules(requirementId, [moduleId, moduleId]);

        // Assert
        using IServiceScope scope = database.CreateScope();
        RequirementResponseDto? saved = scope.ServiceProvider.GetRequiredService<IRequirementService>().GetRequirementById(requirementId);
        Assert.NotNull(saved);
        Assert.Equal("Technical", saved.Type);
        Assert.Equal("High", saved.Priority);
        Assert.Equal(moduleId, Assert.Single(saved.Modules).Id);
    }

    [Fact]
    public async Task MessageService_SendDeadlineRequest_PersistsPendingRequest()
    {
        // Arrange
        await using ServiceTestDatabase database = await ServiceTestDatabase.CreateAsync();
        IDealService deals = database.Services.GetRequiredService<IDealService>();
        IRequirementService requirements = database.Services.GetRequiredService<IRequirementService>();
        IMessageService messages = database.Services.GetRequiredService<IMessageService>();
        deals.Create("Website", "Customer", "Details", DateOnly.FromDateTime(DateTime.Today.AddDays(30)));
        Guid dealId = Assert.Single(deals.GetAll()).Id;
        requirements.CreateRequirement(dealId, "Login", "Users can sign in", ERequirementType.Functional, ERequirementPriority.Medium);
        Guid requirementId = Assert.Single(requirements.GetRequirementsForDeal(dealId)).Id;
        DateOnly deadline = new(2030, 1, 1);

        // Act
        MessageResponseDto result = messages.SendDeadlineRequest(requirementId, "Developer", deadline);

        // Assert
        using IServiceScope scope = database.CreateScope();
        IMessageService savedMessages = scope.ServiceProvider.GetRequiredService<IMessageService>();
        MessageResponseDto? saved = savedMessages.GetMessageById(result.Id);
        Assert.NotNull(saved);
        Assert.Equal(result.SentAt, saved.SentAt);
        Assert.Equal(deadline, saved.RequestedDeadline);
        Assert.False(saved.DeadlineAdapted);
        Assert.True(savedMessages.HasPendingDeadlineRequest(requirementId));
        Assert.Equal(saved.Id, savedMessages.GetLatestIncomingMessageId(requirementId, "Sales"));
    }

    [Fact]
    public async Task MessageService_GetPage_WithEqualTimestamps_UsesIdAsCursor()
    {
        // Arrange
        await using ServiceTestDatabase database = await ServiceTestDatabase.CreateAsync();
        IDealService deals = database.Services.GetRequiredService<IDealService>();
        IRequirementService requirements = database.Services.GetRequiredService<IRequirementService>();
        IMessageService messages = database.Services.GetRequiredService<IMessageService>();
        IMessageRepository repository = database.Services.GetRequiredService<IMessageRepository>();
        deals.Create("Website", "Customer", "Details", DateOnly.FromDateTime(DateTime.Today.AddDays(30)));
        Guid dealId = Assert.Single(deals.GetAll()).Id;
        requirements.CreateRequirement(dealId, "Login", "Users can sign in", ERequirementType.Functional, ERequirementPriority.Medium);
        Guid requirementId = Assert.Single(requirements.GetRequirementsForDeal(dealId)).Id;
        DateTime time = new(2030, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        Message older = Message.CreateFromDb(Guid.Parse("00000000-0000-0000-0000-000000000001"), requirementId, "Sales", "First", time, null, false);
        Message newer = Message.CreateFromDb(Guid.Parse("00000000-0000-0000-0000-000000000002"), requirementId, "Developer", "Second", time, null, false);
        repository.Add(older);
        repository.Add(newer);

        // Act
        MessagePageResponseDto result = messages.GetPageForRequirement(requirementId, 1, time, newer.Id);

        // Assert
        Assert.False(result.HasMore);
        Assert.Equal(older.Id, Assert.Single(result.Messages).Id);
    }
}

internal sealed class ServiceTestDatabase : IAsyncDisposable
{
    private readonly NpgsqlConnection admin;
    private readonly string databaseName;
    private readonly ServiceProvider provider;
    private readonly IServiceScope scope;

    private ServiceTestDatabase(NpgsqlConnection admin, string databaseName, ServiceProvider provider)
    {
        this.admin = admin;
        this.databaseName = databaseName;
        this.provider = provider;
        scope = provider.CreateScope();
    }

    public IServiceProvider Services => scope.ServiceProvider;
    public IServiceScope CreateScope() => provider.CreateScope();

    public static async Task<ServiceTestDatabase> CreateAsync()
    {
        NpgsqlConnectionStringBuilder settings = new NpgsqlConnectionStringBuilder(TestDatabaseConfiguration.GetConnectionString())
        {
            Database = "postgres",
            Pooling = false
        };
        NpgsqlConnection admin = new NpgsqlConnection(settings.ConnectionString);
        await admin.OpenAsync();
        string name = "cfg_service_test_" + Guid.NewGuid().ToString("N");
        await using (NpgsqlCommand command = new NpgsqlCommand($"CREATE DATABASE \"{name}\"", admin))
            await command.ExecuteNonQueryAsync();

        settings.Database = name;
        ServiceCollection services = new ServiceCollection();
        services.AddApplication();
        services.AddInfrastructure(settings.ConnectionString, false);
        ServiceProvider provider = services.BuildServiceProvider();
        ServiceTestDatabase database = new ServiceTestDatabase(admin, name, provider);
        try
        {
            await DatabaseMigrator.MigrateAsync(provider);
            return database;
        }
        catch
        {
            await database.DisposeAsync();
            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        scope.Dispose();
        await provider.DisposeAsync();
        try
        {
            await using NpgsqlCommand command = new NpgsqlCommand($"DROP DATABASE \"{databaseName}\"", admin);
            await command.ExecuteNonQueryAsync();
        }
        finally
        {
            await admin.DisposeAsync();
        }
    }
}
