using Application.Modules;
using Application.Requirements;

namespace CodeForGood.Tests;

public class ModuleServiceTests
{
    [Fact]
    public void GetAll_ReturnsModules()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Module module = Module.Create("Login", EIntegrationComplexity.PlugAndPlay);
        test.Modules.Add(module);

        // Act
        IReadOnlyList<Module> result = test.ModuleService.GetAll();

        // Assert
        Assert.Same(module, Assert.Single(result));
    }

    [Fact]
    public void GetById_WhenFound_ReturnsModule()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Module module = Module.Create("Login", EIntegrationComplexity.PlugAndPlay);
        test.Modules.Add(module);

        // Act
        Module result = test.ModuleService.GetById(module.Id);

        // Assert
        Assert.Same(module, result);
    }

    [Fact]
    public void Add_SavesTrimmedModule()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();

        // Act
        test.ModuleService.Add(" Login ", EIntegrationComplexity.PlugAndPlay);

        // Assert
        Module module = Assert.Single(test.Modules.Items);
        Assert.Equal("Login", module.Name);
        Assert.Equal(EIntegrationComplexity.PlugAndPlay, module.Complexity);
    }

    [Theory]
    [InlineData("", EIntegrationComplexity.PlugAndPlay, "Module name cannot be empty")]
    [InlineData("Login", (EIntegrationComplexity)99, "Module complexity is not valid")]
    public void Add_InvalidInput_ThrowsWithoutSaving(string name, EIntegrationComplexity complexity, string message)
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();

        // Act
        Action act = () => test.ModuleService.Add(name, complexity);

        // Assert
        Assert.Equal(message, Assert.Throws<Exception>(act).Message);
        Assert.Empty(test.Modules.Items);
    }

    [Fact]
    public void Update_SavesChangedModule()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Module module = Module.Create("Login", EIntegrationComplexity.PlugAndPlay);
        test.Modules.Add(module);

        // Act
        test.ModuleService.Update(module.Id, " Reporting ", EIntegrationComplexity.CustomIntegration);

        // Assert
        Assert.Same(module, test.Modules.Updated);
        Assert.Equal("Reporting", module.Name);
        Assert.Equal(EIntegrationComplexity.CustomIntegration, module.Complexity);
    }

    [Fact]
    public void Delete_WhenUnused_RemovesModule()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Module module = Module.Create("Login", EIntegrationComplexity.PlugAndPlay);
        test.Modules.Add(module);

        // Act
        test.ModuleService.Delete(module.Id);

        // Assert
        Assert.Empty(test.Modules.Items);
    }

    [Fact]
    public void Delete_WhenInUse_ThrowsWithoutRemovingModule()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Module module = Module.Create("Login", EIntegrationComplexity.PlugAndPlay);
        test.Modules.Add(module);
        Requirement requirement = ServiceTestRepositories.CreateRequirement(Guid.NewGuid(), module.Id);
        test.Requirements.Add(requirement);

        // Act
        Action act = () => test.ModuleService.Delete(module.Id);

        // Assert
        Assert.Equal("Module is in use by a requirement", Assert.Throws<Exception>(act).Message);
        Assert.Same(module, Assert.Single(test.Modules.Items));
    }

    [Theory]
    [InlineData("get")]
    [InlineData("update")]
    [InlineData("delete")]
    public void Operations_WhenModuleMissing_Throw(string operation)
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Guid id = Guid.NewGuid();
        Action operationOnModule = operation switch
        {
            "get" => () => test.ModuleService.GetById(id),
            "update" => () => test.ModuleService.Update(id, "Login", EIntegrationComplexity.PlugAndPlay),
            _ => () => test.ModuleService.Delete(id)
        };

        // Act
        Action act = () => operationOnModule();

        // Assert
        Assert.Equal("Module not found", Assert.Throws<Exception>(act).Message);
    }
}
