namespace Application.Deals;

public interface IDealService
{
    IReadOnlyList<DealResponseDto> GetAll();
    DealResponseDto? GetById(Guid id);
    void Create(string title, string customer, string description, DateOnly estimatedDeadline);
    void ChangeStatus(Guid dealId, EDealStatus status);
    void UpdateDealDetails(Guid dealId, string title, string customer, string description, DateOnly estimatedDeadline);
    void DeleteDeal(Guid dealId);
}
