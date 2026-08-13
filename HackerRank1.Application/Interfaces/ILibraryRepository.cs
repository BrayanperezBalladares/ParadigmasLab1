using HackerRank1.Domain.Entities;
namespace HackerRank1.Application.Interfaces;

public interface ILibraryRepository { Task<IReadOnlyList<Library>> GetAsync(int[]? ids, CancellationToken cancellationToken = default); Task<Library?> GetByIdAsync(int id, CancellationToken cancellationToken = default); Task<Library> AddAsync(Library library, CancellationToken cancellationToken = default); Task<Library> UpdateAsync(Library library, CancellationToken cancellationToken = default); }