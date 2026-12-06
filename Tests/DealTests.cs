using Application.Deals;
using Xunit;

namespace CodeForGood.Tests;

public class DealTests
{
    [Fact]
    public void Create_ValidData_CreatesDeal()
    {
        // Arrange
        string title = "New website";
        string customer = "Test company";
        string description = "Develop a website";
        DateOnly deadline = DateOnly.FromDateTime(DateTime.Today.AddDays(30));

        // Act
        Deal deal = Deal.Create(title, customer, description, deadline);

        // Assert
        Assert.Equal(title, deal.Title);
        Assert.Equal(customer, deal.Customer);
        Assert.Equal(description, deal.Description);
        Assert.Equal(deadline, deal.EstimatedDeadline);
        Assert.Equal(EDealStatus.TalkingStage, deal.Status);
        Assert.NotEqual(Guid.Empty, deal.Id);
    }
}

public class DealValidationTests
{
    [Fact]
    public void Create_EmptyTitle_ThrowsArgumentException()
    {
        // Arrange
        string title = "";
        string customer = "Test company";
        string description = "Develop a website";
        DateOnly deadline = DateOnly.FromDateTime(DateTime.Today.AddDays(30));

        // Act
        Action act = () => Deal.Create(title, customer, description, deadline);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }
}

public class DealDeadlineTests
{
    [Fact]
    public void Create_PastDeadline_ThrowsArgumentException()
    {
        // Arrange
        string title = "New website";
        string customer = "Test company";
        string description = "Develop a website";
        DateOnly deadline = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));

        // Act
        Action act = () => Deal.Create(title, customer, description, deadline);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }
}

public class DealCustomerTests
{
    [Fact]
    public void Create_EmptyCustomer_ThrowsArgumentException()
    {
        // Arrange
        string title = "New website";
        string customer = "";
        string description = "Develop a website";
        DateOnly deadline = DateOnly.FromDateTime(DateTime.Today.AddDays(30));

        // Act
        Action act = () => Deal.Create(title, customer, description, deadline);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }
}


public class DealStatusTests
{
    private static Deal CreateDeal()
    {
        return Deal.Create(
            "New website",
            "Test company",
            "Develop a website",
            DateOnly.FromDateTime(DateTime.Today.AddDays(30))
        );
    }

    [Fact]
    public void ChangeStatus_ToDiscussionStage_ChangesStatus()
    {
        // Arrange
        Deal deal = CreateDeal();

        // Act
        deal.ChangeStatus(EDealStatus.DiscussionStage);

        // Assert
        Assert.Equal(EDealStatus.DiscussionStage, deal.Status);
    }

    [Fact]
    public void ChangeStatus_ToOpenForDevelopment_ChangesStatus()
    {
        // Arrange
        Deal deal = CreateDeal();

        // Act
        deal.ChangeStatus(EDealStatus.OpenForDevelopment);

        // Assert
        Assert.Equal(EDealStatus.OpenForDevelopment, deal.Status);
    }

    [Fact]
    public void ChangeStatus_ToInDevelopment_ChangesStatus()
    {
        // Arrange
        Deal deal = CreateDeal();

        // Act
        deal.ChangeStatus(EDealStatus.InDevelopment);

        // Assert
        Assert.Equal(EDealStatus.InDevelopment, deal.Status);
    }

    [Fact]
    public void ChangeStatus_ToCompleted_ChangesStatus()
    {
        // Arrange
        Deal deal = CreateDeal();

        // Act
        deal.ChangeStatus(EDealStatus.Completed);

        // Assert
        Assert.Equal(EDealStatus.Completed, deal.Status);
    }

    [Fact]
    public void ChangeStatus_ToArchived_ChangesStatus()
    {
        // Arrange
        Deal deal = CreateDeal();

        // Act
        deal.ChangeStatus(EDealStatus.Archived);

        // Assert
        Assert.Equal(EDealStatus.Archived, deal.Status);
    }

    [Fact]
    public void ChangeStatus_InvalidStatus_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        Deal deal = CreateDeal();

        // Act
        Action act = () => deal.ChangeStatus((EDealStatus)999);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }
}
