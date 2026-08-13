using LibraryService.Entities;
namespace LibraryService.BusinessLogic.Interfaces;

public interface IBookRepository
{
    Task<IReadOnlyList<Book>> GetAsync(int libraryId, int[]? ids = null, CancellationToken cancellationToken = default);
    Task<Book?> FindAsync(int libraryId, int id, CancellationToken cancellationToken = default);
    Task<Book> AddAsync(Book book, CancellationToken cancellationToken = default);
    Task<Book> UpdateAsync(Book book, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Book book, CancellationToken cancellationToken = default);
}