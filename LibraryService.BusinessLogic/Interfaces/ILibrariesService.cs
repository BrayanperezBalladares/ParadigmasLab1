using LibraryService.Entities;
namespace LibraryService.BusinessLogic.Interfaces;

public interface ILibrariesService
{
    Task<IReadOnlyList<Library>> GetAsync(int[]? ids = null, CancellationToken cancellationToken = default);
    Task<Library?> FindAsync(int id, CancellationToken cancellationToken = default);
    Task<Library> AddAsync(Library library, CancellationToken cancellationToken = default);
    Task<Library?> UpdateAsync(int id, Library library, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}