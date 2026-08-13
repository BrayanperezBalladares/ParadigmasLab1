using HackerRank1.Application.Interfaces;
using HackerRank1.Domain.Entities;
using HackerRank1.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace HackerRank1.Infrastructure.Repositories;

public sealed class LibraryRepository(LibraryContext context) : ILibraryRepository { public async Task<IReadOnlyList<Library>> GetAsync(int[]? ids, CancellationToken ct = default) { IQueryable<Library> q = context.Libraries; if (ids is { Length: > 0 }) q = q.Where(x => ids.Contains(x.Id)); return await q.AsNoTracking().ToListAsync(ct); } public Task<Library?> GetByIdAsync(int id, CancellationToken ct = default) => context.Libraries.SingleOrDefaultAsync(x => x.Id == id, ct); public async Task<Library> AddAsync(Library x, CancellationToken ct = default) { await context.Libraries.AddAsync(x, ct); await context.SaveChangesAsync(ct); return x; } public async Task<Library> UpdateAsync(Library x, CancellationToken ct = default) { context.Libraries.Update(x); await context.SaveChangesAsync(ct); return x; } }