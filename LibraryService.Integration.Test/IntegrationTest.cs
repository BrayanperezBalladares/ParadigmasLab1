
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using LibraryService.Api;
using LibraryService.DataAccess.Data;
using LibraryService.Entities;
using LibraryService.Api.DTOs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Newtonsoft.Json;
using Xunit;

namespace LibraryService.Tests
{
    public class IntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly LibraryContext context;

        public HttpClient Client { get; private set; }

        public IntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            context = new LibraryContext(new DbContextOptionsBuilder<LibraryContext>()
                        .UseSqlite("DataSource=:memory:")
                        .EnableSensitiveDataLogging()
                        .Options);
            Client = _factory.WithWebHostBuilder(builder =>
                builder.ConfigureServices(services =>
                {
                    services.RemoveAll(typeof(LibraryContext));
                    services.AddSingleton(context);

                    context.Database.OpenConnection();
                    context.Database.EnsureCreated();

                    context.SaveChanges();

                    // Clear local context cache
                    foreach (var entity in context.ChangeTracker.Entries().ToList())
                    {
                        entity.State = EntityState.Detached;
                    }
                })
            ).CreateClient();
        }

        private async Task Authenticate()
        {
            var response = await Client.PostAsync("/login",
                new StringContent(JsonConvert.SerializeObject(new UserDto { Email = "admin", Password = "1234" }), Encoding.UTF8, "application/json"));
            response.EnsureSuccessStatusCode();
            var token = JsonConvert.DeserializeObject<TokenResponse>(await response.Content.ReadAsStringAsync());
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token!.Token);
        }
        private async Task SeedLibrary()
        {
            var libraries = new List<Library>
            {
                new Library { Name = "Library Name 1", Location = "Location 1" },
                new Library { Name = "Library Name 2", Location = "Location 2" },
                new Library { Name = "Library Name 3", Location = "Location 3" },
                new Library { Name = "Library Name 4", Location = "Location 4" }
            };

            await context.Libraries.AddRangeAsync(libraries);
            await context.SaveChangesAsync();  // Save to the database
        }

        private async Task SeedBook(string bookName, int libraryId)
        {
            var bookForm = new BookDto
            {
                Name = bookName
            };
            var response1 = await Client.PostAsync($"/api/libraries/{libraryId}/books",
                new StringContent(JsonConvert.SerializeObject(bookForm), Encoding.UTF8, "application/json"));
        }

        // TEST NAME - addBookToLibrary
        // TEST DESCRIPTION - It adds book to a library
        [Fact]
        public async Task TestAddBook_Ok_GetBook_NotFound()
        {
            await SeedLibrary();

            var bookForm = new BookDto
            {
                Name = "Test book 1",
            };

            var response1 = await Client.PostAsync($"/api/libraries/1/books",
                new StringContent(JsonConvert.SerializeObject(bookForm), Encoding.UTF8, "application/json"));

            response1.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);

            bookForm = new BookDto
            {
                Name = "Test book 2",
            };

            var response2 = await Client.PostAsync($"/api/libraries/100/books",
                new StringContent(JsonConvert.SerializeObject(bookForm), Encoding.UTF8, "application/json"));

            response2.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
        }

        // TEST NAME - getBooksInALibrary
        // TEST DESCRIPTION - It finds all books in a library by ID
        [Fact]
        public async Task TestGetBooks_Ok_NotFound()
        {
            await Authenticate();
            await SeedLibrary();

            await SeedBook("test book 1", 1);
            await SeedBook("test book 2", 1);

            var response1 = await Client.GetAsync($"/api/libraries/2/books");
            response1.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
            var books = JsonConvert.DeserializeObject<IEnumerable<BookDto>>(await response1.Content.ReadAsStringAsync())!.ToList();
            books.Count.Should().Be(0);

            var response2 = await Client.GetAsync($"/api/libraries/1/books");
            response2.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
            var books2 = JsonConvert.DeserializeObject<IEnumerable<BookDto>>(await response2.Content.ReadAsStringAsync())!.ToList();
            books2.Count.Should().Be(2);

            var response3 = await Client.GetAsync($"/api/libraries/31232/books");
            response3.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
        }

        // TEST NAME - deleteLibraryById
        // TEST DESCRIPTION - Check delete library web api end point
        [Fact]
        public async Task TestDeleteLibrary()
        {
            await Authenticate();
            await SeedLibrary();

            var bookForm = new BookDto
            {
                Name = "test book 1",
            };

            // add book to library
            var response0 = await Client.PostAsync("/api/libraries/1/books",
                new StringContent(JsonConvert.SerializeObject(bookForm), Encoding.UTF8, "application/json"));
            response0.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);

            // delete library
            var response1 = await Client.DeleteAsync("/api/libraries/1");
            response1.StatusCode.Should().Be(System.Net.HttpStatusCode.NoContent);

            // Verify that delete is successful
            var response2 = await Client.GetAsync("/api/libraries/1/books");
            response2.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);

            var response3 = await Client.DeleteAsync("/api/libraries/1");
            response3.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
        }
    }
}