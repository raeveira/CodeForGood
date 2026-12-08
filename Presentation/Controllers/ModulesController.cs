using Application;
using Application.Modules;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Models;

namespace Presentation.Controllers;

[Authorize(Roles = "Developer")]
[Route("modules")]
public class ModulesController(ModuleService moduleService) : Controller
{
    private const int ModulesPerPage = 12;

    [HttpGet("")]
    public IActionResult Index(int page = 1, string? search = null, string? sort = null, string? complexity = null)
    {
        string activeSort = sort ?? Request.Cookies["moduleSort"] ?? "name-asc";
        if (activeSort != "name-asc" && activeSort != "name-desc" && activeSort != "complexity")
            activeSort = "name-asc";
        string activeComplexity = complexity ?? (Request.Query.ContainsKey("complexity") ? "" : Request.Cookies["moduleComplexity"]) ?? "";
        if (!Enum.TryParse(activeComplexity, out EIntegrationComplexity parsed) || !Enum.IsDefined(parsed)
            || activeComplexity != parsed.ToString())
            activeComplexity = "";
        Response.Cookies.Append("moduleSort", activeSort, new CookieOptions { MaxAge = TimeSpan.FromDays(365), IsEssential = true, SameSite = SameSiteMode.Lax, Secure = Request.IsHttps });
        Response.Cookies.Append("moduleComplexity", activeComplexity, new CookieOptions { MaxAge = TimeSpan.FromDays(365), IsEssential = true, SameSite = SameSiteMode.Lax, Secure = Request.IsHttps });
        Guid? createdId = TempData["CreatedModuleId"] is Guid id ? id : null;
        return View(Page(page: page, search: search, sort: activeSort, complexity: activeComplexity, createdId: createdId));
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind(Prefix = "Form")] ModuleInput input)
    {
        if (!ModelState.IsValid)
            return View("Index", Page(input));

        try
        {
            Module module = moduleService.Add(input.Name!.Trim(), input.Complexity!.Value);
            TempData["CreatedModuleId"] = module.Id;
        }
        catch (DuplicateModuleNameException ex)
        {
            ModelState.AddModelError("Form.Name", ex.Message);
            return View("Index", Page(input));
        }
        TempData["ModuleMessage"] = "Module created. It is shown first until you refresh or change the view.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id:guid}/edit")]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Guid id, [Bind(Prefix = "Form")] ModuleInput input)
    {
        if (moduleService.GetById(id) is null)
            return NotFound();

        if (!ModelState.IsValid)
            return View("Index", Page(input, id));

        try
        {
            moduleService.Update(id, input.Name!.Trim(), input.Complexity!.Value);
        }
        catch (DuplicateModuleNameException ex)
        {
            ModelState.AddModelError("Form.Name", ex.Message);
            return View("Index", Page(input, id));
        }

        TempData["ModuleMessage"] = "Module updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id:guid}/delete")]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(Guid id)
    {
        if (moduleService.GetById(id) is null)
            return NotFound();
        try
        {
            moduleService.Delete(id);
        }
        catch (Exception ex)
        {
            TempData["ModuleError"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }

        TempData["ModuleMessage"] = "Module deleted.";
        return RedirectToAction(nameof(Index));
    }

    private ModulesViewModel Page(ModuleInput? input = null, Guid? id = null, int page = 1, string? search = null, string? sort = null, string? complexity = null, Guid? createdId = null)
    {
        IReadOnlyList<Module> allModules = moduleService.GetAll();
        sort ??= Request.Cookies["moduleSort"] ?? "name-asc";
        complexity ??= Request.Cookies["moduleComplexity"] ?? "";
        search = search?.Trim() ?? "";
        IEnumerable<Module> filtered = allModules.Where(module =>
            module.Id == createdId || (module.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                && (complexity.Length == 0 || module.Complexity.ToString() == complexity)));
        filtered = sort switch
        {
            "name-desc" => filtered.OrderByDescending(module => module.Name, StringComparer.OrdinalIgnoreCase),
            "complexity" => filtered.OrderBy(module => module.Complexity).ThenBy(module => module.Name, StringComparer.OrdinalIgnoreCase),
            _ => filtered.OrderBy(module => module.Name, StringComparer.OrdinalIgnoreCase)
        };
        List<Module> sorted = filtered.OrderByDescending(module => module.Id == createdId).ToList();
        int totalPages = Math.Max(1, (int)Math.Ceiling(sorted.Count / (double)ModulesPerPage));
        int currentPage = Math.Clamp(page, 1, totalPages);

        return new ModulesViewModel
        {
            Modules = sorted.Skip((currentPage - 1) * ModulesPerPage).Take(ModulesPerPage).ToList(),
            CurrentPage = currentPage,
            TotalPages = totalPages,
            Form = input ?? new ModuleInput(),
            EditingId = id,
            ShowModal = input is not null,
            Search = search,
            Sort = sort,
            ComplexityFilter = complexity,
            HasModules = allModules.Count > 0
        };
    }
}
