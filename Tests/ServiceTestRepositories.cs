using Application;
using Application.Deals;
using Application.Messages;
using Application.Modules;
using Application.Requirements;
using Microsoft.Extensions.DependencyInjection;

namespace CodeForGood.Tests;

internal sealed class ServiceTestRepositories : IDisposable
{
    private readonly ServiceProvider provider;

    public DealRepositoryStub Deals { get; } = new();
    public RequirementRepositoryStub Requirements { get; } = new();
    public ModuleRepositoryStub Modules { get; } = new();
    public MessageRepositoryStub Messages { get; } = new();

    public ServiceTestRepositories()
    {
        ServiceCollection services = new ServiceCollection();
        services.AddApplication();
        services.AddSingleton<IDealRepository>(Deals);
        services.AddSingleton<IRequirementRepository>(Requirements);
        services.AddSingleton<IModuleRepository>(Modules);
        services.AddSingleton<IMessageRepository>(Messages);
        provider = services.BuildServiceProvider();
    }

    public IDealService DealService => provider.GetRequiredService<IDealService>();
    public IRequirementService RequirementService => provider.GetRequiredService<IRequirementService>();
    public ModuleService ModuleService => provider.GetRequiredService<ModuleService>();
    public IMessageService MessageService => provider.GetRequiredService<IMessageService>();

    public void Dispose() => provider.Dispose();

    public static Deal CreateDeal() =>
        Deal.Create("Website", "Customer", "Description", DateOnly.FromDateTime(DateTime.Today.AddDays(30)));

    public static Requirement CreateRequirement(Guid dealId, params Guid[] modules) =>
        Requirement.Create(dealId, "Requirement", "Description", ERequirementType.Functional, ERequirementPriority.Medium, modules.ToList());
}

internal sealed class DealRepositoryStub : IDealRepository
{
    public List<Deal> Items { get; } = [];
    public Deal? Updated { get; private set; }
    public IReadOnlyList<Deal> GetAll() => Items;
    public Deal? GetById(Guid id) => Items.Find(deal => deal.Id == id);
    public void Add(Deal deal) => Items.Add(deal);
    public void Update(Deal deal) => Updated = deal;
    public void Remove(Deal deal) => Items.Remove(deal);
}

internal sealed class RequirementRepositoryStub : IRequirementRepository
{
    public List<Requirement> Items { get; } = [];
    public Requirement? Updated { get; private set; }
    public IReadOnlyList<Requirement> GetAll() => Items;
    public IReadOnlyList<Requirement> GetByDealId(Guid dealId) => Items.Where(item => item.DealId == dealId).ToList();
    public Requirement? GetById(Guid id) => Items.Find(item => item.Id == id);
    public void Add(Requirement requirement) => Items.Add(requirement);
    public void Update(Requirement requirement) => Updated = requirement;
    public void Remove(Requirement requirement) => Items.Remove(requirement);
}

internal sealed class ModuleRepositoryStub : IModuleRepository
{
    public List<Module> Items { get; } = [];
    public Module? Updated { get; private set; }
    public IReadOnlyList<Module> GetAll() => Items;
    public Module? GetById(Guid id) => Items.Find(item => item.Id == id);
    public void Add(Module module) => Items.Add(module);
    public bool Update(Module module) { Updated = module; return true; }
    public bool Remove(Guid id) => Items.RemoveAll(item => item.Id == id) > 0;
}

internal sealed class MessageRepositoryStub : IMessageRepository
{
    public List<Message> Items { get; } = [];
    public Message? Updated { get; private set; }
    public int? LastPageLimit { get; private set; }
    public IReadOnlyList<Message> GetAll() => Items;
    public Message? GetById(Guid id) => Items.Find(item => item.Id == id);
    public void Add(Message message) => Items.Add(message);
    public void Update(Message message) => Updated = message;
    public void Remove(Message message) => Items.Remove(message);
    public IReadOnlyList<Message> GetPageByRequirementId(Guid requirementId, DateTime? beforeSentAt, Guid? beforeMessageId, int limit)
    {
        LastPageLimit = limit;
        return Items.Where(item => item.RequirementId == requirementId
                && (!beforeSentAt.HasValue || item.SentAt < beforeSentAt
                    || (item.SentAt == beforeSentAt && item.Id.CompareTo(beforeMessageId!.Value) < 0)))
            .OrderByDescending(item => item.SentAt).ThenByDescending(item => item.Id).Take(limit).ToList();
    }
    public Guid? GetLatestIncomingMessageId(Guid requirementId, string currentAuthor) =>
        Items.Where(item => item.RequirementId == requirementId && !item.Author.Equals(currentAuthor, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(item => item.SentAt).ThenByDescending(item => item.Id).Select(item => (Guid?)item.Id).FirstOrDefault();
    public bool HasPendingDeadlineRequest(Guid requirementId) =>
        Items.Any(item => item.RequirementId == requirementId && item.RequestedDeadline.HasValue && !item.DeadlineAdapted);
}
