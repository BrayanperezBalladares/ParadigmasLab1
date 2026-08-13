using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using LibraryService.WebAPI;
using LibraryService.WebAPI.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace LibraryService.Tests;

public sealed class IntegrationTests
{
    [Fact]
    public async Task Login_preserves_success_and_failure_contracts()
    {
        using var app = new TestApplication();

        var success = await app.Client.PostAsJsonAsync("/login", new
        {
            id = 42,
            email = "admin",
            password = "1234",
            role = "ignored"
        });
        var successJson = await success.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, success.StatusCode);
        Assert.True(successJson.TryGetProperty("token", out var token));
        Assert.False(string.IsNullOrWhiteSpace(token.GetString()));

        var failure = await app.Client.PostAsJsonAsync("/login", new
        {
            id = 0,
            email = "admin",
            password = "wrong",
            role = "admin"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, failure.StatusCode);
    }

    [Fact]
    public async Task Library_reads_preserve_routes_statuses_and_camel_case_contracts()
    {
        using var app = new TestApplication();
        var ids = await app.SeedLibrariesAsync(
            ("Central", "San Jose"),
            ("West", "Escazu"));

        var all = await app.Client.GetAsync("/api/libraries");
        var allJson = await all.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(2, allJson.GetArrayLength());
        Assert.Equal("Central", allJson[0].GetProperty("name").GetString());
        Assert.Equal("San Jose", allJson[0].GetProperty("location").GetString());

        var one = await app.Client.GetAsync($"/api/libraries/{ids[1]}");
        var oneJson = await one.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, one.StatusCode);
        Assert.Equal(ids[1], oneJson.GetProperty("id").GetInt32());
        Assert.Equal("West", oneJson.GetProperty("name").GetString());
        Assert.Equal("Escazu", oneJson.GetProperty("location").GetString());

        var missing = await app.Client.GetAsync("/api/libraries/999999");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Library_create_and_update_preserve_existing_behavior()
    {
        using var app = new TestApplication();
        var ids = await app.SeedLibrariesAsync(
            ("Route target", "One"),
            ("Body target", "Two"));

        var create = await app.Client.PostAsJsonAsync("/api/libraries", new
        {
            id = 0,
            name = "Created",
            location = "Heredia"
        });
        var created = await create.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, create.StatusCode);
        Assert.Equal("Created", created.GetProperty("name").GetString());
        Assert.Equal("Heredia", created.GetProperty("location").GetString());
        Assert.True(await app.LibraryExistsAsync("Created", "Heredia"));

        var update = await app.Client.PutAsJsonAsync($"/api/libraries/{ids[0]}", new
        {
            id = ids[1],
            name = "Updated through body id",
            location = "Cartago"
        });

        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);
        Assert.Equal(
            ("Updated through body id", "Cartago"),
            await app.GetLibraryValuesAsync(ids[1]));

        var missing = await app.Client.PutAsJsonAsync("/api/libraries/999999", new
        {
            id = ids[1],
            name = "Must not apply",
            location = "Nowhere"
        });

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(
            ("Updated through body id", "Cartago"),
            await app.GetLibraryValuesAsync(ids[1]));
    }

    [Fact]
    public async Task Books_route_preserves_authorization_and_projection_behavior()
    {
        using var app = new TestApplication();
        var ids = await app.SeedLibrariesAsync(("Central", "San Jose"));
        await app.SeedBookAsync(ids[0], "Domain-Driven Design", "Software");

        var unauthorized = await app.Client.GetAsync($"/api/libraries/{ids[0]}/books");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);

        app.Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", await app.GetTokenAsync());

        var found = await app.Client.GetAsync($"/api/libraries/{ids[0]}/books");
        var foundJson = await found.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, found.StatusCode);
        Assert.Equal(1, foundJson.GetArrayLength());
        Assert.Equal("Domain-Driven Design", foundJson[0].GetProperty("name").GetString());
        Assert.Equal("Software", foundJson[0].GetProperty("category").GetString());
        Assert.Equal(ids[0], foundJson[0].GetProperty("libraryId").GetInt32());
        Assert.Equal(JsonValueKind.Null, foundJson[0].GetProperty("library").ValueKind);

        var missingLibrary = await app.Client.GetAsync("/api/libraries/999999/books");
        var missingJson = await missingLibrary.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, missingLibrary.StatusCode);
        Assert.Equal(0, missingJson.GetArrayLength());
    }

    [Fact]
    public async Task Unsupported_mutations_remain_unhandled()
    {
        using var app = new TestApplication();
        var ids = await app.SeedLibrariesAsync(("Central", "San Jose"));
        app.Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", await app.GetTokenAsync());

        var deleteLibrary = await app.Client.DeleteAsync($"/api/libraries/{ids[0]}");
        var createBook = await app.Client.PostAsJsonAsync(
            $"/api/libraries/{ids[0]}/books",
            new { id = 0, name = "Unsupported", category = "None", libraryId = ids[0] });
        var updateBook = await app.Client.PutAsJsonAsync(
            $"/api/libraries/{ids[0]}/books/1",
            new { id = 1, name = "Unsupported", category = "None", libraryId = ids[0] });
        var deleteBook = await app.Client.DeleteAsync($"/api/libraries/{ids[0]}/books/1");

        Assert.Equal(HttpStatusCode.MethodNotAllowed, deleteLibrary.StatusCode);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, createBook.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, updateBook.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deleteBook.StatusCode);
    }

    [Fact]
    public async Task Swagger_remains_available_in_development()
    {
        using var app = new TestApplication();

        var response = await app.Client.GetAsync("/swagger/v1/swagger.json");
        var document = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("LibraryService API", document.GetProperty("info").GetProperty("title").GetString());
        Assert.True(document.GetProperty("paths").TryGetProperty("/api/libraries", out _));
        Assert.True(document.GetProperty("paths").TryGetProperty("/login", out _));
    }

    private sealed class TestApplication : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly WebApplicationFactory<Program> _factory;

        public TestApplication()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");
                builder.ConfigureServices(services =>
                {
                    var efRegistrations = services
                        .Where(descriptor => descriptor.ServiceType == typeof(LibraryContext)
                            || descriptor.ServiceType == typeof(DbContextOptions<LibraryContext>)
                            || descriptor.ServiceType.GenericTypeArguments.Contains(typeof(LibraryContext)))
                        .ToArray();
                    foreach (var registration in efRegistrations)
                    {
                        services.Remove(registration);
                    }

                    services.AddDbContext<LibraryContext>(options => options.UseSqlite(_connection));
                });
            });

            Client = _factory.CreateClient();
        }

        public HttpClient Client { get; }

        public async Task<int[]> SeedLibrariesAsync(params (string Name, string Location)[] values)
        {
            await using var scope = _factory.Services.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<LibraryContext>();
            var libraries = values
                .Select(value => new Library { Name = value.Name, Location = value.Location })
                .ToArray();
            context.Libraries.AddRange(libraries);
            await context.SaveChangesAsync();
            return libraries.Select(library => library.Id).ToArray();
        }

        public async Task SeedBookAsync(int libraryId, string name, string category)
        {
            await using var scope = _factory.Services.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<LibraryContext>();
            context.Books.Add(new Book
            {
                LibraryId = libraryId,
                Name = name,
                Category = category
            });
            await context.SaveChangesAsync();
        }

        public async Task<bool> LibraryExistsAsync(string name, string location)
        {
            await using var scope = _factory.Services.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<LibraryContext>();
            return await context.Libraries.AnyAsync(library =>
                library.Name == name && library.Location == location);
        }

        public async Task<(string Name, string Location)> GetLibraryValuesAsync(int id)
        {
            await using var scope = _factory.Services.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<LibraryContext>();
            return await context.Libraries
                .Where(library => library.Id == id)
                .Select(library => ValueTuple.Create(library.Name, library.Location))
                .SingleAsync();
        }

        public async Task<string> GetTokenAsync()
        {
            var response = await Client.PostAsJsonAsync("/login", new
            {
                id = 0,
                email = "admin",
                password = "1234",
                role = "admin"
            });
            var payload = await response.Content.ReadFromJsonAsync<JsonElement>();
            return payload.GetProperty("token").GetString()!;
        }

        public void Dispose()
        {
            Client.Dispose();
            _factory.Dispose();
            _connection.Dispose();
        }
    }
}