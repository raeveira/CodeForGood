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
    public void StartProgress_ValidDeal_ChangesStatus()
    {
        // Arrange
        Deal deal = CreateDeal();

        // Act
        deal.StartProgress();

        // Assert
        Assert.Equal(EDealStatus.DiscussionStage, deal.Status);
    }

    [Fact]
    public void Complete_WithoutStarting_ThrowsInvalidOperationException()
    {
        // Arrange
        Deal deal = CreateDeal();

        // Act
        Action act = () => deal.Complete();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    [Fact]
    public void Complete_ValidDeal_OpensForDevelopment()
    {
        // Arrange
        Deal deal = CreateDeal();
        deal.StartProgress();

        // Act
        deal.Complete();

        // Assert
        Assert.Equal(EDealStatus.OpenForDevelopment, deal.Status);
    }

    [Fact]
    public void StartDevelopment_ValidDeal_ChangesStatus()
    {
        // Arrange
        Deal deal = CreateDeal();
        deal.StartProgress();
        deal.Complete();

        // Act
        deal.StartDevelopment();

        // Assert
        Assert.Equal(EDealStatus.InDevelopment, deal.Status);
    }

    [Fact]
    public void Approve_WithoutDevelopment_ThrowsInvalidOperationException()
    {
        // Arrange
        Deal deal = CreateDeal();

        // Act
        Action act = () => deal.Approve();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    [Fact]
    public void Archive_IncompleteDeal_ThrowsInvalidOperationException()
    {
        // Arrange
        Deal deal = CreateDeal();

        // Act
        Action act = () => deal.Archive();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }
}
