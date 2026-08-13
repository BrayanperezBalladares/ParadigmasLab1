using HackerRank1.Domain.Entities;
namespace HackerRank1.Application.Interfaces;

public interface IBookRepository { Task<IReadOnlyList<Book>> GetAsync(int libraryId, int[]? ids, CancellationToken cancellationToken = default); }