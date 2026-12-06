using Application.Deals;

namespace CodeForGood.Tests;

public class DealServiceTests
{
    [Fact]
    public void GetAll_ReturnsDealDetailsAndStatusLabel()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Deal deal = ServiceTestRepositories.CreateDeal();
        deal.ChangeStatus(EDealStatus.DiscussionStage);
        test.Deals.Add(deal);

        // Act
        IReadOnlyList<DealResponseDto> result = test.DealService.GetAll();

        // Assert
        DealResponseDto dto = Assert.Single(result);
        Assert.Equal(deal.Id, dto.Id);
        Assert.Equal(deal.Title, dto.Title);
        Assert.Equal(deal.Customer, dto.Customer);
        Assert.Equal(deal.Description, dto.Description);
        Assert.Equal(deal.EstimatedDeadline, dto.EstimatedDeadline);
        Assert.Equal(deal.CreatedAt, dto.CreatedAt);
        Assert.Equal("Discussion Stage", dto.Status);
    }

    [Fact]
    public void GetById_WhenFound_ReturnsDeal()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Deal deal = ServiceTestRepositories.CreateDeal();
        test.Deals.Add(deal);

        // Act
        DealResponseDto? result = test.DealService.GetById(deal.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(deal.Id, result.Id);
    }

    [Fact]
    public void GetById_WhenMissing_ReturnsNull()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();

        // Act
        DealResponseDto? result = test.DealService.GetById(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Create_AddsDealToRepository()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        DateOnly deadline = DateOnly.FromDateTime(DateTime.Today.AddDays(30));

        // Act
        test.DealService.Create(" Website ", " Customer ", " Details ", deadline);

        // Assert
        Deal deal = Assert.Single(test.Deals.Items);
        Assert.Equal("Website", deal.Title);
        Assert.Equal("Customer", deal.Customer);
        Assert.Equal("Details", deal.Description);
        Assert.Equal(deadline, deal.EstimatedDeadline);
    }

    [Fact]
    public void ChangeStatus_UpdatesDeal()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Deal deal = ServiceTestRepositories.CreateDeal();
        test.Deals.Add(deal);

        // Act
        test.DealService.ChangeStatus(deal.Id, EDealStatus.InDevelopment);

        // Assert
        Assert.Equal(EDealStatus.InDevelopment, deal.Status);
        Assert.Same(deal, test.Deals.Updated);
    }

    [Fact]
    public void UpdateDealDetails_UpdatesDeal()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Deal deal = ServiceTestRepositories.CreateDeal();
        test.Deals.Add(deal);
        DateOnly deadline = DateOnly.FromDateTime(DateTime.Today.AddDays(60));

        // Act
        test.DealService.UpdateDealDetails(deal.Id, "New title", "New customer", "New details", deadline);

        // Assert
        Assert.Same(deal, test.Deals.Updated);
        Assert.Equal("New title", deal.Title);
        Assert.Equal("New customer", deal.Customer);
        Assert.Equal("New details", deal.Description);
        Assert.Equal(deadline, deal.EstimatedDeadline);
    }

    [Fact]
    public void DeleteDeal_RemovesDeal()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Deal deal = ServiceTestRepositories.CreateDeal();
        test.Deals.Add(deal);

        // Act
        test.DealService.DeleteDeal(deal.Id);

        // Assert
        Assert.Empty(test.Deals.Items);
    }

    [Theory]
    [InlineData("status")]
    [InlineData("details")]
    [InlineData("delete")]
    public void ChangeOrDelete_WhenDealMissing_Throws(string operation)
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Guid id = Guid.NewGuid();
        Action change = operation switch
        {
            "status" => () => test.DealService.ChangeStatus(id, EDealStatus.Completed),
            "details" => () => test.DealService.UpdateDealDetails(id, "Title", "Customer", "Details", DateOnly.FromDateTime(DateTime.Today.AddDays(1))),
            _ => () => test.DealService.DeleteDeal(id)
        };

        // Act
        Action act = () => change();

        // Assert
        Assert.Contains(id.ToString(), Assert.Throws<InvalidOperationException>(act).Message);
    }

    [Fact]
    public void UpdateDealDetails_WhenCompleted_DoesNotSave()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Deal deal = ServiceTestRepositories.CreateDeal();
        deal.ChangeStatus(EDealStatus.Completed);
        test.Deals.Add(deal);

        // Act
        Action act = () => test.DealService.UpdateDealDetails(deal.Id, "Title", "Customer", "Details", deal.EstimatedDeadline);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Null(test.Deals.Updated);
    }
}
