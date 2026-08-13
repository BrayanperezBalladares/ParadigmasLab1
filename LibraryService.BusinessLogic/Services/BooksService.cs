using LibraryService.BusinessLogic.Interfaces;
using LibraryService.Entities;
namespace LibraryService.BusinessLogic.Services;

public sealed class BooksService(IBookRepository books, ILibraryRepository libraries) : IBooksService
{
    public async Task<IReadOnlyList<Book>?> GetAsync(int libraryId, int[]? ids = null, CancellationToken ct = default) => await libraries.FindAsync(libraryId, ct) is null ? null : await books.GetAsync(libraryId, ids, ct);
    public async Task<Book?> AddAsync(int libraryId, Book book, CancellationToken ct = default) { if (await libraries.FindAsync(libraryId, ct) is null) return null; book.LibraryId = libraryId; return await books.AddAsync(book, ct); }
    public async Task<Book?> UpdateAsync(int libraryId, int id, Book book, CancellationToken ct = default) { var current = await books.FindAsync(libraryId, id, ct); if (current is null) return null; current.Name = book.Name; current.Category = book.Category; return await books.UpdateAsync(current, ct); }
    public async Task<bool> DeleteAsync(int libraryId, int id, CancellationToken ct = default) { var current = await books.FindAsync(libraryId, id, ct); return current is not null && await books.DeleteAsync(current, ct); }
}