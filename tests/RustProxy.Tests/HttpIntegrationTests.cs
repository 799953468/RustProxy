using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RustProxy.Server.Services;
using RustProxy.Server.Security;

namespace RustProxy.Tests;

[TestClass]
public sealed class HttpIntegrationTests
{
    private const string AdministratorPassword = "admin";

    [TestMethod]
    public async Task AdministrationChallengesAnonymousClientsAndAcceptsConfiguredCredentials()
    {
        using var workspace = new TestWorkspace();
        await using var factory = CreateFactory(workspace.Root);
        using var client = CreateClient(factory);
        using var anonymous = await client.GetAsync("/import");
        anonymous.StatusCode.Should().Be(HttpStatusCode.Redirect);
        anonymous.Headers.Location!.AbsolutePath.Should().Be("/login");
        using var login = await SignInAsync(client, AdministratorPassword, "/import");
        login.Headers.Location!.OriginalString.Should().Be("/import");
        using var authenticated = await client.GetAsync("/import");
        authenticated.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [TestMethod]
    public async Task RemoteHttpLoginPersistsSessionAndAvoidsLoginRedirectLoop()
    {
        using var workspace = new TestWorkspace();
        await using var factory = CreateFactory(workspace.Root);
        using var client = CreateClient(factory, "http://192.168.1.50:5086");

        using var anonymous = await client.GetAsync("/import");
        anonymous.StatusCode.Should().Be(HttpStatusCode.Redirect);
        anonymous.Headers.Location!.AbsolutePath.Should().Be("/login");

        using var login = await SignInAsync(client, AdministratorPassword, "/import");
        login.StatusCode.Should().Be(HttpStatusCode.Redirect);
        login.Headers.Location!.OriginalString.Should().Be("/import");

        using var authenticated = await client.GetAsync("/import");
        authenticated.StatusCode.Should().Be(HttpStatusCode.OK);

        using var loopSafeLogin = await SignInAsync(client, AdministratorPassword, "/login?ReturnUrl=%2F");
        loopSafeLogin.StatusCode.Should().Be(HttpStatusCode.Redirect);
        loopSafeLogin.Headers.Location!.OriginalString.Should().Be("/");
    }

    [TestMethod]
    public async Task WrongCredentialsAreRejectedAndHealthRemainsPublic()
    {
        using var workspace = new TestWorkspace();
        await using var factory = CreateFactory(workspace.Root);
        using var client = CreateClient(factory);
        using var rejected = await SignInAsync(client, "wrong");
        rejected.Headers.Location!.OriginalString.Should().Be("/login?failed=true");
        (await client.GetAsync("/import")).StatusCode.Should().Be(HttpStatusCode.Redirect);
        (await client.GetAsync("/health")).StatusCode.Should().Be(HttpStatusCode.OK);
        await factory.Services.GetRequiredService<PackageCatalog>().AuditAsync(default);
        (await client.GetAsync("/health/ready")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [TestMethod]
    public async Task FileResponsesSupportRevalidationRangesAndPackageIsolation()
    {
        using var workspace = new TestWorkspace();
        await using var factory = CreateFactory(workspace.Root);
        using var client = CreateClient(factory);
        var catalog = factory.Services.GetRequiredService<PackageCatalog>();
        using var package = TestWorkspace.Package("cargo/index/a", "0123456789");
        var imported = await catalog.ImportAsync(package, "fixture.rpk", factory.Services.GetRequiredService<AdministratorAccess>().Authenticate("admin", AdministratorPassword)!);
        using var initial = await client.GetAsync("/cargo/index/a");
        initial.StatusCode.Should().Be(HttpStatusCode.OK);
        initial.Headers.CacheControl!.NoCache.Should().BeTrue();
        var etag = initial.Headers.ETag!;
        using var conditional = new HttpRequestMessage(HttpMethod.Get, "/cargo/index/a");
        conditional.Headers.TryAddWithoutValidation("If-None-Match", "\"other\", W/" + etag);
        using var unchanged = await client.SendAsync(conditional);
        unchanged.StatusCode.Should().Be(HttpStatusCode.NotModified);
        using var range = new HttpRequestMessage(HttpMethod.Get, $"/packages/{imported.Id}/cargo/index/a");
        range.Headers.Range = new RangeHeaderValue(2, 4);
        range.Headers.IfRange = new RangeConditionHeaderValue(etag);
        using var partial = await client.SendAsync(range);
        partial.StatusCode.Should().Be(HttpStatusCode.PartialContent);
        (await partial.Content.ReadAsStringAsync()).Should().Be("234");
        partial.Headers.CacheControl!.Extensions.Should().Contain(x => x.Name == "immutable");
        (await client.GetAsync($"/packages/{imported.Id}/rustproxy.db")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var manifest = await client.GetAsync($"/packages/{imported.Id}/manifest.json");
        manifest.StatusCode.Should().Be(HttpStatusCode.OK);
        using var parsed = JsonDocument.Parse(await manifest.Content.ReadAsStringAsync());
        parsed.RootElement.GetProperty("files").GetArrayLength().Should().Be(1);
    }

    [TestMethod]
    public async Task CorruptObjectsAreUnavailableAndReadinessRecoversAfterReimport()
    {
        using var workspace = new TestWorkspace();
        await using var factory = CreateFactory(workspace.Root);
        using var client = CreateClient(factory);
        var catalog = factory.Services.GetRequiredService<PackageCatalog>();
        var actor = factory.Services.GetRequiredService<AdministratorAccess>().Authenticate("admin", AdministratorPassword)!;
        using var package = TestWorkspace.Package(content: "original");
        var imported = await catalog.ImportAsync(package, "fixture.rpk", actor);
        await catalog.AuditAsync(default);
        var stored = await catalog.FindPackageFileAsync(imported.Id, "cargo/index/example");
        await File.WriteAllTextAsync(stored!.Path, "tampered");
        File.SetLastWriteTimeUtc(stored.Path, DateTime.UtcNow.AddMinutes(1));
        (await client.GetAsync("/cargo/index/example")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await client.GetAsync("/health/ready")).StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
        package.Position = 0;
        await catalog.ImportAsync(package, "repair.rpk", actor);
        (await client.GetStringAsync($"/packages/{imported.Id}/cargo/index/example")).Should().Be("original");
        (await client.GetAsync("/health/ready")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [TestMethod]
    public async Task SparseIndexConfigurationUsesAnAbsoluteDownloadUrl()
    {
        using var workspace = new TestWorkspace();
        await using var factory = CreateFactory(workspace.Root);
        using var client = CreateClient(factory);
        using var package = TestWorkspace.Package("cargo/index/config.json", "{\"dl\":\"/cargo/crates/{crate}/{crate}-{version}.crate\"}");
        var imported = await factory.Services.GetRequiredService<PackageCatalog>().ImportAsync(package, "fixture.rpk", factory.Services.GetRequiredService<AdministratorAccess>().Authenticate("admin", AdministratorPassword)!);
        var source = await client.GetStringAsync("/cargo/index/config.json");
        JsonDocument.Parse(source).RootElement.GetProperty("dl").GetString().Should().StartWith("https://localhost/cargo/crates/");
        var immutable = await client.GetStringAsync($"/packages/{imported.Id}/cargo/index/config.json");
        JsonDocument.Parse(immutable).RootElement.GetProperty("dl").GetString().Should().StartWith($"https://localhost/packages/{imported.Id}/cargo/crates/");
    }

    private static WebApplicationFactory<global::Program> CreateFactory(string root) => new WebApplicationFactory<global::Program>()
        .WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.UseContentRoot(root);
        });

    private static async Task<HttpResponseMessage> SignInAsync(HttpClient client, string password, string? returnUrl = null)
    {
        var html = await client.GetStringAsync("/login");
        var token = System.Text.RegularExpressions.Regex.Match(html, @"name=""__RequestVerificationToken""[^>]*value=""([^""]+)""");
        token.Success.Should().BeTrue();
        var fields = new Dictionary<string, string>
        {
            ["username"] = "admin",
            ["password"] = password,
            ["__RequestVerificationToken"] = WebUtility.HtmlDecode(token.Groups[1].Value)
        };
        if (returnUrl is not null)
        {
            fields["returnUrl"] = returnUrl;
        }

        using var form = new FormUrlEncodedContent(fields);
        return await client.PostAsync("/account/login", form);
    }

    private static HttpClient CreateClient(WebApplicationFactory<global::Program> factory, string baseAddress = "https://localhost")
    {
        return factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri(baseAddress),
            AllowAutoRedirect = false
        });
    }
}
