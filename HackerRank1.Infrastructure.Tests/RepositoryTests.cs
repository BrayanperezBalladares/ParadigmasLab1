using HackerRank1.Domain.Entities;
using HackerRank1.Infrastructure.Data;
using HackerRank1.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;
namespace HackerRank1.Infrastructure.Tests;

public class RepositoryTests
{
    [Fact] public async Task Repositories_persist_and_filter_asynchronously() { await using var connection = new SqliteConnection("DataSource=:memory:"); await connection.OpenAsync(); await using var context = CreateContext(connection); await context.Database.EnsureCreatedAsync(); var libraries = new LibraryRepository(context); var books = new BookRepository(context); await libraries.AddAsync(new Library { Id = 1, Name = "Central", Location = "Town" }); await context.Books.AddRangeAsync(new Book { Id = 1, Name = "Dune", Category = "Sci-Fi", LibraryId = 1 }, new Book { Id = 2, Name = "1984", Category = "Fiction", LibraryId = 1 }); await context.SaveChangesAsync(); Assert.Equal(2, (await books.GetAsync(1, null)).Count); Assert.Equal("1984", Assert.Single(await books.GetAsync(1, new[] { 2 })).Name); }
    [Fact] public void Model_preserves_schema_metadata() { using var connection = new SqliteConnection("DataSource=:memory:"); using var context = CreateContext(connection); var library = context.Model.FindEntityType(typeof(Library))!; var book = context.Model.FindEntityType(typeof(Book))!; Assert.Equal("Libraries", library.GetTableName()); Assert.Equal("Books", book.GetTableName()); Assert.Equal("FK_Books_Libraries_LibraryId", Assert.Single(book.GetForeignKeys()).GetConstraintName()); Assert.Equal(DeleteBehavior.Cascade, Assert.Single(book.GetForeignKeys()).DeleteBehavior); Assert.Equal("IX_Books_LibraryId", Assert.Single(book.GetIndexes()).GetDatabaseName()); }
    private static LibraryContext CreateContext(SqliteConnection connection) => new(new DbContextOptionsBuilder<LibraryContext>().UseSqlite(connection).Options);
}