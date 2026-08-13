using LibraryService.Entities;
namespace LibraryService.BusinessLogic.Interfaces;

public interface IBooksService
{
    Task<IReadOnlyList<Book>?> GetAsync(int libraryId, int[]? ids = null, CancellationToken cancellationToken = default);
    Task<Book?> AddAsync(int libraryId, Book book, CancellationToken cancellationToken = default);
    Task<Book?> UpdateAsync(int libraryId, int id, Book book, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int libraryId, int id, CancellationToken cancellationToken = default);
}