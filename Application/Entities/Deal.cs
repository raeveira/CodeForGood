using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Application.Deals;

public sealed class Deal
{
    public Guid Id { get; }
    public string Title { get; private set; }
    public string Customer { get; private set; }
    public string Description { get; private set; }
    public DateOnly EstimatedDeadline { get; private set; }
    public EDealStatus Status { get; private set; }
    public DateTime CreatedAt { get; }

    private Deal(Guid id, string title, string customer, string description, DateOnly estimatedDeadline, EDealStatus status, DateTime createdAt)
    {
        this.Id = id;
        this.Title = title;
        this.Customer = customer;
        this.Description = description;
        this.EstimatedDeadline = estimatedDeadline;
        this.Status = status;
        this.CreatedAt = createdAt;
    }

    public static Deal CreateFromDb(Guid id, string title, string customer, string description, DateOnly estimatedDeadline, EDealStatus status, DateTime createdAt)
    {
        return new Deal(id, title.Trim(), customer.Trim(), description?.Trim() ?? string.Empty, estimatedDeadline, status, createdAt);
    }

    private Deal(string title, string customer, string description, DateOnly estimatedDeadline)
    {
        Id = Guid.NewGuid();
        Title = title;
        Customer = customer;
        Description = description;
        EstimatedDeadline = estimatedDeadline;
        Status = EDealStatus.TalkingStage;
        CreatedAt = DateTime.UtcNow;
    }

    public static Deal Create(string title, string customer, string description, DateOnly estimatedDeadline)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("A deal needs a title.");
        if (string.IsNullOrWhiteSpace(customer))
            throw new ArgumentException("A deal needs a customer.");
        if (estimatedDeadline < DateOnly.FromDateTime(DateTime.Now))
            throw new ArgumentException("The end date cannot be in the past.");

        return new Deal(title.Trim(), customer.Trim(), description?.Trim() ?? string.Empty, estimatedDeadline);
    }

    public void UpdateDetails(string title, string customer, string description, DateOnly estimatedDeadline)
    {
        if (Status == EDealStatus.Completed)
            throw new InvalidOperationException("A completed deal cannot be changed.");
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("A deal needs a title.");
        if (string.IsNullOrWhiteSpace(customer))
            throw new ArgumentException("A deal needs a customer.");

        Title = title.Trim();
        Customer = customer.Trim();
        Description = description?.Trim() ?? string.Empty;
        EstimatedDeadline = estimatedDeadline;
    }

    public void ChangeStatus(EDealStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));

        Status = status;
    }
}
