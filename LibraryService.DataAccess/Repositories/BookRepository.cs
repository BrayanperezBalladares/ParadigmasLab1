using LibraryService.BusinessLogic.Interfaces;
using LibraryService.DataAccess.Data;
using LibraryService.Entities;
using Microsoft.EntityFrameworkCore;
namespace LibraryService.DataAccess.Repositories;

public sealed class BookRepository(LibraryContext db) : IBookRepository
{
    public async Task<IReadOnlyList<Book>> GetAsync(int libraryId, int[]? ids = null, CancellationToken ct = default) { var q = db.Books.AsNoTracking().Where(x => x.LibraryId == libraryId); if (ids is { Length: > 0 }) q = q.Where(x => ids.Contains(x.Id)); return await q.ToListAsync(ct); }
    public Task<Book?> FindAsync(int libraryId, int id, CancellationToken ct = default) => db.Books.SingleOrDefaultAsync(x => x.LibraryId == libraryId && x.Id == id, ct);
    public async Task<Book> AddAsync(Book x, CancellationToken ct = default) { await db.Books.AddAsync(x, ct); await db.SaveChangesAsync(ct); return x; }
    public async Task<Book> UpdateAsync(Book x, CancellationToken ct = default) { db.Books.Update(x); await db.SaveChangesAsync(ct); return x; }
    public async Task<bool> DeleteAsync(Book x, CancellationToken ct = default) { db.Books.Remove(x); return await db.SaveChangesAsync(ct) > 0; }
}