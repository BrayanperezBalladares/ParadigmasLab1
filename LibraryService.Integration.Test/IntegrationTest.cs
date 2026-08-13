using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using HackerRank1.Api;
using HackerRank1.Application.DTOs;
using HackerRank1.Domain.Entities;
using HackerRank1.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace LibraryService.Tests;

public sealed class LibraryApiFactory : WebApplicationFactory<Program>
{
    private readonly LibraryContext context;

    public LibraryApiFactory()
    {
        context = new LibraryContext(new DbContextOptionsBuilder<LibraryContext>()
            .UseSqlite("DataSource=:memory:")
            .Options);
        context.Database.OpenConnection();
        context.Database.EnsureCreated();
    }

    public LibraryContext Context => context;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["JwtSettings:SecretKey"] = new string('x', 32) }));
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<LibraryContext>();
            services.AddSingleton(context);
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            context.Dispose();
        }
        base.Dispose(disposing);
    }
}

public class IntegrationTests : IClassFixture<LibraryApiFactory>
{
    private readonly LibraryApiFactory factory;
    private readonly HttpClient client;

    public IntegrationTests(LibraryApiFactory factory)
    {
        this.factory = factory;
        client = factory.CreateClient();
        factory.Context.Books.RemoveRange(factory.Context.Books);
        factory.Context.Libraries.RemoveRange(factory.Context.Libraries);
        factory.Context.SaveChanges();
        factory.Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task Libraries_routes_preserve_success_and_not_found_responses()
    {
        await SeedLibrariesAsync();

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/libraries")).StatusCode);
        var existing = await client.GetFromJsonAsync<LibraryDto>("/api/libraries/1");
        Assert.Equal((1, "Library 1", "Location 1"), (existing!.Id, existing.Name, existing.Location));
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/libraries/999")).StatusCode);

        var createdResponse = await client.PostAsJsonAsync("/api/libraries", new LibraryRequest { Name = "New", Location = "North" });
        Assert.Equal(HttpStatusCode.OK, createdResponse.StatusCode);
        var created = await createdResponse.Content.ReadFromJsonAsync<LibraryDto>();
        Assert.Equal(("New", "North"), (created!.Name, created.Location));

        Assert.Equal(HttpStatusCode.NoContent, (await client.PutAsJsonAsync("/api/libraries/1", new LibraryRequest { Name = "Updated", Location = "South" })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.PutAsJsonAsync("/api/libraries/999", new LibraryRequest { Name = "Missing", Location = "Nowhere" })).StatusCode);
    }

    [Fact]
    public async Task Login_preserves_unauthorized_and_token_success_responses()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/login", new { email = "invalid", password = "wrong" })).StatusCode);
        var response = await client.PostAsJsonAsync("/login", new { email = "admin", password = "1234" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<TokenPayload>();
        Assert.False(string.IsNullOrWhiteSpace(payload!.Token));
    }

    [Fact]
    public async Task Books_route_requires_authentication_and_distinguishes_existing_library()
    {
        await SeedLibrariesAsync();
        factory.Context.Books.Add(new Book { Name = "Dune", Category = "Science Fiction", LibraryId = 1 });
        await factory.Context.SaveChangesAsync();
        factory.Context.ChangeTracker.Clear();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/libraries/1/books")).StatusCode);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await LoginAsync());

        var existingResponse = await client.GetAsync("/api/libraries/1/books");
        Assert.Equal(HttpStatusCode.OK, existingResponse.StatusCode);
        var books = await existingResponse.Content.ReadFromJsonAsync<List<BookDto>>();
        Assert.Equal("Dune", Assert.Single(books!).Name);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/libraries/999/books")).StatusCode);
    }

    private async Task SeedLibrariesAsync()
    {
        factory.Context.Libraries.AddRange(
            new Library { Id = 1, Name = "Library 1", Location = "Location 1" },
            new Library { Id = 2, Name = "Library 2", Location = "Location 2" });
        await factory.Context.SaveChangesAsync();
        factory.Context.ChangeTracker.Clear();
    }

    private async Task<string> LoginAsync()
    {
        var response = await client.PostAsJsonAsync("/login", new { email = "admin", password = "1234" });
        var payload = await response.Content.ReadFromJsonAsync<TokenPayload>();
        return payload!.Token;
    }

    private sealed record TokenPayload(string Token);
}