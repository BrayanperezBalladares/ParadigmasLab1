using Xunit;
using LibraryService.BusinessLogic.Interfaces;
using LibraryService.BusinessLogic.Services;
using LibraryService.DataAccess.Data;
using LibraryService.DataAccess.Repositories;
using LibraryService.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
namespace LibraryService.Unit.Tests;

public class ServiceAndPersistenceTests
{
    [Fact] public async Task Service_delegates_filtered_reads() { var expected = new Library { Id = 7, Name = "Central", Location = "Downtown" }; var repo = new StubLibraryRepository(expected); var service = new LibrariesService(repo); var result = await service.GetAsync([7]); Assert.Same(expected, Assert.Single(result)); Assert.Equal(new[] { 7 }, repo.LastIds); }
    [Fact] public async Task Service_preserves_not_found() { var service = new LibrariesService(new StubLibraryRepository()); Assert.Null(await service.FindAsync(999)); }
    [Fact] public async Task Repositories_preserve_relationship_and_cascade_delete() { await using var c = new SqliteConnection("Data Source=:memory:"); await c.OpenAsync(); var o = new DbContextOptionsBuilder<LibraryContext>().UseSqlite(c).Options; await using var db = new LibraryContext(o); await db.Database.EnsureCreatedAsync(); var lr = new LibraryRepository(db); var br = new BookRepository(db); var l = await lr.AddAsync(new Library { Name = "A", Location = "B" }); await br.AddAsync(new Book { Name = "Book", Category = "Test", LibraryId = l.Id }); Assert.Single(await br.GetAsync(l.Id)); await lr.DeleteAsync(l); Assert.Empty(await br.GetAsync(l.Id)); }
    [Fact] public void Model_preserves_schema_metadata() { var o = new DbContextOptionsBuilder<LibraryContext>().UseSqlite("Data Source=:memory:").Options; using var db = new LibraryContext(o); var b = db.Model.FindEntityType(typeof(Book))!; var l = db.Model.FindEntityType(typeof(Library))!; Assert.Equal("Books", b.GetTableName()); Assert.Equal("Libraries", l.GetTableName()); Assert.Equal("LibraryId", Assert.Single(b.GetForeignKeys()).Properties.Single().Name); Assert.Equal(DeleteBehavior.Cascade, Assert.Single(b.GetForeignKeys()).DeleteBehavior); }
    private sealed class StubLibraryRepository(params Library[] values) : ILibraryRepository { public int[]? LastIds { get; private set; } public Task<IReadOnlyList<Library>> GetAsync(int[]? ids = null, CancellationToken ct = default) { LastIds = ids; IReadOnlyList<Library> r = ids is null ? values : values.Where(x => ids.Contains(x.Id)).ToList(); return Task.FromResult(r); } public Task<Library?> FindAsync(int id, CancellationToken ct = default) => Task.FromResult(values.SingleOrDefault(x => x.Id == id)); public Task<Library> AddAsync(Library x, CancellationToken ct = default) => Task.FromResult(x); public Task<Library> UpdateAsync(Library x, CancellationToken ct = default) => Task.FromResult(x); public Task<bool> DeleteAsync(Library x, CancellationToken ct = default) => Task.FromResult(true); }
}