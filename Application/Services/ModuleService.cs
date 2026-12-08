namespace Application.Modules;
using Application;

public class ModuleService
{
    private readonly IModuleRepository _modulesRepository;
    private readonly IRequirementRepository _requirementRepository;

    public ModuleService(IModuleRepository modulesRepository, IRequirementRepository requirementRepository)
    {
        _modulesRepository = modulesRepository;
        _requirementRepository = requirementRepository;
    }

    public IReadOnlyList<Module> GetAll()
    {
        return _modulesRepository.GetAll();
    }

    public Module GetById(Guid id)
    {
        Module? module = _modulesRepository.GetById(id);

        if (module == null)
        {
            throw new Exception("Module not found");
        }

        return module;
    }

    public Module Add(string name, EIntegrationComplexity complexity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new Exception("Module name cannot be empty");
        }
        if (!Enum.IsDefined(complexity))
        {
            throw new Exception("Module complexity is not valid");
        }
        EnsureUniqueName(name);
        Module module = Module.Create(name, complexity);
        _modulesRepository.Add(module);
        return module;
    }

    public void Update(Guid id, string name, EIntegrationComplexity complexity)
    {
        Module? module = _modulesRepository.GetById(id);
        if (module == null)
        {
            throw new Exception("Module not found");
        }
        EnsureUniqueName(name, id);
        module.Update(name, complexity);
        _modulesRepository.Update(module);
    }

    private void EnsureUniqueName(string name, Guid? exceptId = null)
    {
        string trimmed = name.Trim();
        if (_modulesRepository.GetAll().Any(module => module.Id != exceptId && module.Name == trimmed))
            throw new DuplicateModuleNameException();
    }

    public void Delete(Guid id)
    {
        Module? module = _modulesRepository.GetById(id);
        if (module == null)
        {
            throw new Exception("Module not found");
        }

        if (_requirementRepository.GetAll().Any(requirement => requirement.ModuleIds.Contains(id)))
        {
            throw new Exception("Module is in use by a requirement");
        }

        _modulesRepository.Remove(id);
    }

}