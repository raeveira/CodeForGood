using Application.Modules;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Presentation.Controllers;
using Presentation.Models;

namespace CodeForGood.Tests;

public class ModulesControllerTests
{
    private static ModulesController CreateController(ModuleService service)
    {
        DefaultHttpContext context = new();
        return new ModulesController(service)
        {
            ControllerContext = new ControllerContext { HttpContext = context },
            TempData = new TempDataDictionary(context, new TestTempDataProvider())
        };
    }

    [Fact]
    public void Index_SearchesAndFiltersBeforePaginating()
    {
        using ServiceTestRepositories test = new();
        for (int i = 0; i < 15; i++)
            test.Modules.Add(Module.Create($"Match {i:D2}", EIntegrationComplexity.PlugAndPlay));
        test.Modules.Add(Module.Create("Match other", EIntegrationComplexity.CustomIntegration));
        test.Modules.Add(Module.Create("Unrelated", EIntegrationComplexity.PlugAndPlay));
        ModulesController controller = CreateController(test.ModuleService);

        ViewResult result = Assert.IsType<ViewResult>(controller.Index(2, "match", "name-desc", "PlugAndPlay"));
        ModulesViewModel model = Assert.IsType<ModulesViewModel>(result.Model);

        Assert.Equal(2, model.TotalPages);
        Assert.Equal(["Match 02", "Match 01", "Match 00"], model.Modules.Select(m => m.Name));
    }

    [Fact]
    public void Create_ShowsNewModuleFirstOnceEvenWhenFiltered()
    {
        using ServiceTestRepositories test = new();
        test.Modules.Add(Module.Create("Alpha", EIntegrationComplexity.PlugAndPlay));
        ModulesController controller = CreateController(test.ModuleService);
        controller.HttpContext.Request.Headers.Cookie = "moduleSort=name-asc; moduleComplexity=PlugAndPlay";

        Assert.IsType<RedirectToActionResult>(controller.Create(new ModuleInput { Name = "Zulu", Complexity = EIntegrationComplexity.CustomIntegration }));
        ModulesViewModel first = Assert.IsType<ModulesViewModel>(Assert.IsType<ViewResult>(controller.Index()).Model);
        controller.TempData.Save();
        ModulesViewModel refresh = Assert.IsType<ModulesViewModel>(Assert.IsType<ViewResult>(controller.Index()).Model);

        Assert.Equal(["Zulu", "Alpha"], first.Modules.Select(m => m.Name));
        Assert.Equal(["Alpha"], refresh.Modules.Select(m => m.Name));
        Assert.Equal("name-asc", refresh.Sort);
        Assert.Equal("PlugAndPlay", refresh.ComplexityFilter);
    }

    [Fact]
    public async Task Create_RedirectShowsNewModuleFirst_ThenRefreshRestoresSort()
    {
        using ServiceTestRepositories test = new();
        test.Modules.Add(Module.Create("Alpha", EIntegrationComplexity.PlugAndPlay));
        test.Modules.Add(Module.Create("Beta", EIntegrationComplexity.PlugAndPlay));
        WebApplicationBuilder builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(ModulesController).Assembly.FullName,
            ContentRootPath = AppContext.BaseDirectory,
            EnvironmentName = "Development"
        });
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddSingleton(test.ModuleService);
        builder.Services.AddControllersWithViews();
        builder.Services.AddAuthentication("test").AddScheme<AuthenticationSchemeOptions, DeveloperAuthHandler>("test", _ => { });
        builder.Services.AddAuthorization();
        await using WebApplication app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        await app.StartAsync();
        string address = Assert.Single(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses);
        using HttpClient client = new(new HttpClientHandler { AllowAutoRedirect = false }) { BaseAddress = new Uri(address) };

        string initial = await client.GetStringAsync("/modules?sort=name-desc&complexity=PlugAndPlay");
        Match tokenInput = Regex.Match(initial, """<input[^>]*name="__RequestVerificationToken"[^>]*>""");
        Assert.True(tokenInput.Success);
        Match token = Regex.Match(tokenInput.Value, "value=\"([^\"]+)\"");
        Assert.True(token.Success);
        using FormUrlEncodedContent form = new(new Dictionary<string, string>
        {
            ["Form.Name"] = "Zulu",
            ["Form.Complexity"] = "3",
            ["__RequestVerificationToken"] = token.Groups[1].Value
        });
        using HttpResponseMessage response = await client.PostAsync("/modules/create", form);
        Assert.Equal(System.Net.HttpStatusCode.Redirect, response.StatusCode);

        string first = await client.GetStringAsync(response.Headers.Location);
        string refreshed = await client.GetStringAsync("/modules");
        Assert.Equal("Zulu", Regex.Match(first, """<article class="ModuleCard">[\s\S]*?<h3>([^<]+)</h3>""").Groups[1].Value);
        Assert.Equal("Beta", Regex.Match(refreshed, """<article class="ModuleCard">[\s\S]*?<h3>([^<]+)</h3>""").Groups[1].Value);
        Assert.DoesNotContain(">Zulu</h3>", refreshed);
    }

    [Fact]
    public void Create_DuplicateName_ReturnsValidationError()
    {
        using ServiceTestRepositories test = new();
        test.Modules.Add(Module.Create("Login", EIntegrationComplexity.PlugAndPlay));
        ModulesController controller = CreateController(test.ModuleService);

        ViewResult result = Assert.IsType<ViewResult>(controller.Create(new ModuleInput { Name = "Login", Complexity = EIntegrationComplexity.PlugAndPlay }));

        Assert.True(Assert.IsType<ModulesViewModel>(result.Model).ShowModal);
        Assert.Contains(controller.ModelState["Form.Name"]!.Errors, error => error.ErrorMessage == "A module with this name already exists.");
        Assert.Single(test.Modules.Items);
    }

    [Fact]
    public void Index_EmptyComplexityQueryClearsSavedFilter()
    {
        using ServiceTestRepositories test = new();
        test.Modules.Add(Module.Create("Alpha", EIntegrationComplexity.PlugAndPlay));
        test.Modules.Add(Module.Create("Beta", EIntegrationComplexity.CustomIntegration));
        ModulesController controller = CreateController(test.ModuleService);
        controller.HttpContext.Request.Headers.Cookie = "moduleComplexity=PlugAndPlay";
        controller.HttpContext.Request.QueryString = new QueryString("?complexity=");

        ModulesViewModel model = Assert.IsType<ModulesViewModel>(Assert.IsType<ViewResult>(controller.Index()).Model);

        Assert.Equal("", model.ComplexityFilter);
        Assert.Equal(2, model.Modules.Count);
    }

    private sealed class TestTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }

    private sealed class DeveloperAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            ClaimsIdentity identity = new([new Claim(ClaimTypes.Name, "developer"), new Claim(ClaimTypes.Role, "Developer")], Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
        }
    }
}
