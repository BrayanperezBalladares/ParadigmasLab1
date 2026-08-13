using LibraryService.BusinessLogic.Interfaces;
using LibraryService.DataAccess.Data;
using LibraryService.Entities;
using Microsoft.EntityFrameworkCore;
namespace LibraryService.DataAccess.Repositories;

public sealed class LibraryRepository(LibraryContext db) : ILibraryRepository
{
    public async Task<IReadOnlyList<Library>> GetAsync(int[]? ids = null, CancellationToken ct = default) { var q = db.Libraries.AsNoTracking().AsQueryable(); if (ids is { Length: > 0 }) q = q.Where(x => ids.Contains(x.Id)); return await q.ToListAsync(ct); }
    public Task<Library?> FindAsync(int id, CancellationToken ct = default) => db.Libraries.SingleOrDefaultAsync(x => x.Id == id, ct);
    public async Task<Library> AddAsync(Library x, CancellationToken ct = default) { await db.Libraries.AddAsync(x, ct); await db.SaveChangesAsync(ct); return x; }
    public async Task<Library> UpdateAsync(Library x, CancellationToken ct = default) { db.Libraries.Update(x); await db.SaveChangesAsync(ct); return x; }
    public async Task<bool> DeleteAsync(Library x, CancellationToken ct = default) { db.Libraries.Remove(x); return await db.SaveChangesAsync(ct) > 0; }
}