using HackerRank1.Application.Interfaces;
using HackerRank1.Domain.Entities;
using HackerRank1.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace HackerRank1.Infrastructure.Repositories;

public sealed class BookRepository(LibraryContext context) : IBookRepository { public async Task<IReadOnlyList<Book>> GetAsync(int libraryId, int[]? ids, CancellationToken ct = default) { IQueryable<Book> q = context.Books.Where(x => x.LibraryId == libraryId); if (ids is { Length: > 0 }) q = q.Where(x => ids.Contains(x.Id)); return await q.AsNoTracking().ToListAsync(ct); } }