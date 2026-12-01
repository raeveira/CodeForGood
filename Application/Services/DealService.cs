
namespace Application.Deals;

internal sealed class DealService(IDealRepository dealRepository) : IDealService
{
    public IReadOnlyList<DealResponseDto> GetAll()
    {
        return dealRepository.GetAll().Select(ConvertToDto).ToList();
    }

    public DealResponseDto? GetById(Guid dealId)
    {
        Deal? deal = dealRepository.GetById(dealId);
        return deal is null ? null : ConvertToDto(deal);
    }

    public void Create(string title, string customer, string description, DateOnly estimatedDeadline)
    {
        Deal newDeal = Deal.Create(title, customer, description, estimatedDeadline);
        dealRepository.Add(newDeal);
    }

    public void ChangeStatus(Guid dealId, EDealStatus status)
    {
        Deal? deal = dealRepository.GetById(dealId);
        if (deal is null)
            throw new InvalidOperationException($"Deal with ID {dealId} not found.");

        deal.ChangeStatus(status);
        dealRepository.Update(deal);
    }

    public void UpdateDealDetails(Guid dealId, string title, string customer, string description, DateOnly estimatedDeadline)
    {
        Deal? deal = dealRepository.GetById(dealId);
        if (deal is null)
            throw new InvalidOperationException($"Deal with ID {dealId} not found.");

        deal.UpdateDetails(title, customer, description, estimatedDeadline);
        dealRepository.Update(deal);
    }

    public void DeleteDeal(Guid dealId)
    {
        Deal? deal = dealRepository.GetById(dealId);
        if (deal is null)
            throw new InvalidOperationException($"Deal with ID {dealId} not found.");

        dealRepository.Remove(deal);
    }

    private static DealResponseDto ConvertToDto(Deal deal)
    {
        return new DealResponseDto(
            Id: deal.Id,
            Title: deal.Title,
            Customer: deal.Customer,
            Status: deal.Status.ToLabel(),
            Description: deal.Description,
            CreatedAt: deal.CreatedAt,
            EstimatedDeadline: deal.EstimatedDeadline
        );
    }
}
