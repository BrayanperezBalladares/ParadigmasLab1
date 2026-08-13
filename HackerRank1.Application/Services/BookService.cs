using HackerRank1.Application.Common;
using HackerRank1.Application.DTOs;
using HackerRank1.Application.Interfaces;
namespace HackerRank1.Application.Services;

public sealed class BookService(IBookRepository books, ILibraryRepository libraries) : IBookService { public async Task<ServiceResult<IReadOnlyList<BookDto>>> GetAsync(int libraryId, int[]? ids, CancellationToken ct = default) { if (await libraries.GetByIdAsync(libraryId, ct) is null) return ServiceResult<IReadOnlyList<BookDto>>.NotFound(); var result = (await books.GetAsync(libraryId, ids, ct)).Select(x => new BookDto { Id = x.Id, Name = x.Name, Category = x.Category, LibraryId = x.LibraryId }).ToList(); return ServiceResult<IReadOnlyList<BookDto>>.Success(result); } }