using LibraryService.BusinessLogic.Interfaces;
using LibraryService.Entities;
namespace LibraryService.BusinessLogic.Services;

public sealed class LibrariesService(ILibraryRepository repository) : ILibrariesService
{
    public Task<IReadOnlyList<Library>> GetAsync(int[]? ids = null, CancellationToken ct = default) => repository.GetAsync(ids, ct);
    public Task<Library?> FindAsync(int id, CancellationToken ct = default) => repository.FindAsync(id, ct);
    public Task<Library> AddAsync(Library library, CancellationToken ct = default) => repository.AddAsync(library, ct);
    public async Task<Library?> UpdateAsync(int id, Library library, CancellationToken ct = default) { var current = await repository.FindAsync(id, ct); if (current is null) return null; current.Name = library.Name; current.Location = library.Location; return await repository.UpdateAsync(current, ct); }
    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default) { var current = await repository.FindAsync(id, ct); return current is not null && await repository.DeleteAsync(current, ct); }
}