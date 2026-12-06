using Application.Modules;
using Application.Requirements;

namespace CodeForGood.Tests;

public class RequirementServiceTests
{
    [Theory]
    [InlineData(ERequirementType.Functional, ERequirementPriority.Low, "Functional", "Low")]
    [InlineData(ERequirementType.Technical, ERequirementPriority.Medium, "Technical", "Medium")]
    [InlineData(ERequirementType.NonFunctional, ERequirementPriority.High, "Non-Functional", "High")]
    [InlineData((ERequirementType)99, (ERequirementPriority)99, "99", "99")]
    public void GetRequirementsForDeal_MapsDetailsAndModules(ERequirementType type, ERequirementPriority priority, string typeLabel, string priorityLabel)
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Guid dealId = Guid.NewGuid();
        Module module = Module.Create("Login", EIntegrationComplexity.PlugAndPlay);
        test.Modules.Add(module);
        DateOnly deadline = new(2030, 1, 1);
        Requirement requirement = Requirement.CreateFromDb(Guid.NewGuid(), dealId, "Title", "Details", type, priority, [module.Id], deadline);
        test.Requirements.Add(requirement);
        test.Requirements.Add(ServiceTestRepositories.CreateRequirement(Guid.NewGuid()));

        // Act
        IReadOnlyList<RequirementResponseDto> result = test.RequirementService.GetRequirementsForDeal(dealId);

        // Assert
        RequirementResponseDto dto = Assert.Single(result);
        Assert.Equal(requirement.Id, dto.Id);
        Assert.Equal(dealId, dto.DealId);
        Assert.Equal("Title", dto.Title);
        Assert.Equal("Details", dto.Description);
        Assert.Equal(typeLabel, dto.Type);
        Assert.Equal(priorityLabel, dto.Priority);
        Assert.Equal(deadline, dto.Deadline);
        Assert.Same(module, Assert.Single(dto.Modules));
    }

    [Fact]
    public void GetRequirementById_WhenFound_ReturnsRequirement()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Requirement requirement = ServiceTestRepositories.CreateRequirement(Guid.NewGuid());
        test.Requirements.Add(requirement);

        // Act
        RequirementResponseDto? result = test.RequirementService.GetRequirementById(requirement.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(requirement.Id, result.Id);
    }

    [Fact]
    public void GetRequirementById_WhenMissing_ReturnsNull()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();

        // Act
        RequirementResponseDto? result = test.RequirementService.GetRequirementById(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GetRequirementById_WhenModuleMissing_Throws()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Guid moduleId = Guid.NewGuid();
        Requirement requirement = ServiceTestRepositories.CreateRequirement(Guid.NewGuid(), moduleId);
        test.Requirements.Add(requirement);

        // Act
        Action act = () => test.RequirementService.GetRequirementById(requirement.Id);

        // Assert
        Assert.Contains(moduleId.ToString(), Assert.Throws<InvalidOperationException>(act).Message);
    }

    [Fact]
    public void CreateRequirement_AddsRequirementWithoutModules()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Guid dealId = Guid.NewGuid();

        // Act
        test.RequirementService.CreateRequirement(dealId, " Login ", " Details ", ERequirementType.Technical, ERequirementPriority.High);

        // Assert
        Requirement requirement = Assert.Single(test.Requirements.Items);
        Assert.Equal(dealId, requirement.DealId);
        Assert.Equal("Login", requirement.Title);
        Assert.Equal("Details", requirement.Description);
        Assert.Equal(ERequirementType.Technical, requirement.Type);
        Assert.Equal(ERequirementPriority.High, requirement.Priority);
        Assert.Empty(requirement.ModuleIds);
    }

    [Fact]
    public void UpdateRequirement_SavesChangedDetails()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Requirement requirement = ServiceTestRepositories.CreateRequirement(Guid.NewGuid());
        test.Requirements.Add(requirement);

        // Act
        test.RequirementService.UpdateRequirement(requirement.Id, "New title", "New details", ERequirementType.Technical, ERequirementPriority.High);

        // Assert
        Assert.Same(requirement, test.Requirements.Updated);
        Assert.Equal("New title", requirement.Title);
        Assert.Equal("New details", requirement.Description);
        Assert.Equal(ERequirementType.Technical, requirement.Type);
        Assert.Equal(ERequirementPriority.High, requirement.Priority);
    }

    [Fact]
    public void UpdateModules_DeduplicatesAndSavesModules()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Module module = Module.Create("Login", EIntegrationComplexity.PlugAndPlay);
        test.Modules.Add(module);
        Requirement requirement = ServiceTestRepositories.CreateRequirement(Guid.NewGuid());
        test.Requirements.Add(requirement);

        // Act
        test.RequirementService.UpdateModules(requirement.Id, [module.Id, module.Id]);

        // Assert
        Assert.Same(requirement, test.Requirements.Updated);
        Assert.Equal(module.Id, Assert.Single(requirement.ModuleIds));
    }

    [Fact]
    public void UpdateModules_WhenModuleMissing_ThrowsWithoutSaving()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Requirement requirement = ServiceTestRepositories.CreateRequirement(Guid.NewGuid());
        test.Requirements.Add(requirement);

        // Act
        Action act = () => test.RequirementService.UpdateModules(requirement.Id, [Guid.NewGuid()]);

        // Assert
        Assert.Throws<ArgumentException>(act);
        Assert.Null(test.Requirements.Updated);
        Assert.Empty(requirement.ModuleIds);
    }

    [Fact]
    public void UpdateDeadline_SavesDeadline()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Requirement requirement = ServiceTestRepositories.CreateRequirement(Guid.NewGuid());
        test.Requirements.Add(requirement);
        DateOnly deadline = new(2030, 1, 1);

        // Act
        test.RequirementService.UpdateDeadline(requirement.Id, deadline);

        // Assert
        Assert.Same(requirement, test.Requirements.Updated);
        Assert.Equal(deadline, requirement.Deadline);
    }

    [Fact]
    public void DeleteRequirement_RemovesRequirement()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Requirement requirement = ServiceTestRepositories.CreateRequirement(Guid.NewGuid());
        test.Requirements.Add(requirement);

        // Act
        test.RequirementService.DeleteRequirement(requirement.Id);

        // Assert
        Assert.Empty(test.Requirements.Items);
    }

    [Theory]
    [InlineData("details")]
    [InlineData("modules")]
    [InlineData("deadline")]
    [InlineData("delete")]
    public void ChangeOrDelete_WhenRequirementMissing_Throws(string operation)
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Guid id = Guid.NewGuid();
        Action change = operation switch
        {
            "details" => () => test.RequirementService.UpdateRequirement(id, "Title", "Details", ERequirementType.Functional, ERequirementPriority.Low),
            "modules" => () => test.RequirementService.UpdateModules(id, []),
            "deadline" => () => test.RequirementService.UpdateDeadline(id, new DateOnly(2030, 1, 1)),
            _ => () => test.RequirementService.DeleteRequirement(id)
        };

        // Act
        Action act = () => change();

        // Assert
        Assert.Contains(id.ToString(), Assert.Throws<InvalidOperationException>(act).Message);
    }
}
