using HackerRank1.Application.Common;
using HackerRank1.Application.DTOs;
namespace HackerRank1.Application.Interfaces;

public interface IBookService { Task<ServiceResult<IReadOnlyList<BookDto>>> GetAsync(int libraryId, int[]? ids, CancellationToken cancellationToken = default); }