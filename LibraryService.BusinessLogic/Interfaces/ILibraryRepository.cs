using LibraryService.Entities;
namespace LibraryService.BusinessLogic.Interfaces;

public interface ILibraryRepository
{
    Task<IReadOnlyList<Library>> GetAsync(int[]? ids = null, CancellationToken cancellationToken = default);
    Task<Library?> FindAsync(int id, CancellationToken cancellationToken = default);
    Task<Library> AddAsync(Library library, CancellationToken cancellationToken = default);
    Task<Library> UpdateAsync(Library library, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Library library, CancellationToken cancellationToken = default);
}