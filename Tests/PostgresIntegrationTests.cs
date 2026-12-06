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

public sealed class PostgreSqlFactAttribute : FactAttribute
{
    public PostgreSqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("CFG_TEST_POSTGRES")))
            Skip = "Set CFG_TEST_POSTGRES to a PostgreSQL test server connection string to run integration tests.";
    }
}

public class PostgresIntegrationTests
{
    [PostgreSqlFact]
    public async Task MigrationsAndRepositories_PersistAndIsolateData()
    {
        NpgsqlConnectionStringBuilder adminSettings = new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("CFG_TEST_POSTGRES"))
        {
            Database = "postgres",
            Pooling = false
        };
        string database = "cfg_test_" + Guid.NewGuid().ToString("N");
        await using NpgsqlConnection admin = new NpgsqlConnection(adminSettings.ConnectionString);
        await admin.OpenAsync();
        await using (NpgsqlCommand create = new NpgsqlCommand($"CREATE DATABASE \"{database}\"", admin))
            await create.ExecuteNonQueryAsync();

        try
        {
            adminSettings.Database = database;
            using ServiceProvider development = CreateServices(adminSettings.ConnectionString, true);
            using ServiceProvider production = CreateServices(adminSettings.ConnectionString, false);

            await Task.WhenAll(DatabaseMigrator.MigrateAsync(development), DatabaseMigrator.MigrateAsync(development));
            await DatabaseMigrator.MigrateAsync(production);
            using IServiceScope devScope = development.CreateScope();
            using IServiceScope prodScope = production.CreateScope();
            IDealRepository devDeals = devScope.ServiceProvider.GetRequiredService<IDealRepository>();
            IDealRepository deals = prodScope.ServiceProvider.GetRequiredService<IDealRepository>();
            IRequirementRepository requirements = prodScope.ServiceProvider.GetRequiredService<IRequirementRepository>();
            IMessageRepository messages = prodScope.ServiceProvider.GetRequiredService<IMessageRepository>();
            IModuleRepository modules = prodScope.ServiceProvider.GetRequiredService<IModuleRepository>();
            Assert.NotEmpty(devDeals.GetAll());
            IReadOnlyList<Message> seedMessages = devScope.ServiceProvider.GetRequiredService<IMessageRepository>().GetAll();
            Assert.NotEmpty(seedMessages);
            Assert.All(seedMessages, message => Assert.Contains(message.Author, new[] { "Sales", "Developer" }));
            Assert.Empty(deals.GetAll());

            int seedCount = devDeals.GetAll().Count;
            devDeals.Remove(devDeals.GetAll()[0]);
            await DatabaseMigrator.MigrateAsync(development);
            Assert.Equal(seedCount - 1, devDeals.GetAll().Count);

            Deal deal = Deal.Create("Test", "Customer", "Description", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)));
            deal.ChangeStatus(EDealStatus.Completed);
            deals.Add(deal);
            Assert.Equal(EDealStatus.Completed, deals.GetById(deal.Id)!.Status);
            deal.ChangeStatus(EDealStatus.InDevelopment);
            deals.Update(deal);
            Assert.Equal(EDealStatus.InDevelopment, deals.GetById(deal.Id)!.Status);
            Assert.Null(devDeals.GetById(deal.Id));

            Module module = Module.Create("Example", EIntegrationComplexity.CustomIntegration);
            modules.Add(module);
            Requirement requirement = Requirement.Create(deal.Id, "Requirement", "Details", ERequirementType.Technical, ERequirementPriority.High, [module.Id]);
            requirement.UpdateDeadline(new DateOnly(2030, 1, 1));
            requirements.Add(requirement);
            Requirement loaded = requirements.GetById(requirement.Id)!;
            Assert.Equal(requirement.Id, loaded.Id);
            Assert.Equal(ERequirementType.Technical, loaded.Type);
            Assert.Equal(ERequirementPriority.High, loaded.Priority);
            Assert.Equal(requirement.Deadline, loaded.Deadline);
            Assert.Equal(module.Id, Assert.Single(loaded.ModuleIds));
            loaded.UpdateModules([]);
            requirements.Update(loaded);
            Assert.Empty(requirements.GetById(requirement.Id)!.ModuleIds);

            Message request = Message.CreateDeadlineRequest(requirement.Id, "Developer", new DateOnly(2030, 2, 1));
            messages.Add(request);
            Assert.True(messages.HasPendingDeadlineRequest(requirement.Id));
            Message persistedRequest = messages.GetById(request.Id)!;
            Assert.Equal(request.SentAt, persistedRequest.SentAt);
            persistedRequest.AdaptDeadline();
            messages.Update(persistedRequest);
            Assert.False(messages.HasPendingDeadlineRequest(requirement.Id));
            Assert.Equal(request.Id, messages.GetLatestIncomingMessageId(requirement.Id, "Sales"));
            Assert.Null(messages.GetLatestIncomingMessageId(requirement.Id, "developer"));

            DateTime timestamp = new(2031, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            Message first = Message.CreateFromDb(Guid.Parse("00000000-0000-0000-0000-000000000001"), requirement.Id, "Sales", "first", timestamp, null, false);
            Message second = Message.CreateFromDb(Guid.Parse("00000000-0000-0000-0000-000000000002"), requirement.Id, "Sales", "second", timestamp, null, false);
            messages.Add(first);
            messages.Add(second);
            Assert.Equal(second.Id, messages.GetPageByRequirementId(requirement.Id, null, null, 1)[0].Id);
            Assert.Equal(first.Id, messages.GetPageByRequirementId(requirement.Id, timestamp, second.Id, 1)[0].Id);

            prodScope.ServiceProvider.GetRequiredService<ModuleService>().Delete(module.Id);
            Assert.Null(modules.GetById(module.Id));
            deals.Remove(deal);
            Assert.Null(requirements.GetById(requirement.Id));
            Assert.Null(messages.GetById(request.Id));
        }
        finally
        {
            await using NpgsqlCommand drop = new NpgsqlCommand($"DROP DATABASE \"{database}\"", admin);
            await drop.ExecuteNonQueryAsync();
        }
    }

    private static ServiceProvider CreateServices(string connectionString, bool development)
    {
        ServiceCollection services = new ServiceCollection();
        services.AddApplication();
        services.AddInfrastructure(connectionString, development);
        return services.BuildServiceProvider();
    }
}
