using LibraryService.WebAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.Features.Libraries.GetById;

public sealed class GetLibraryByIdHandler
{
    private readonly LibraryContext _context;

    public GetLibraryByIdHandler(LibraryContext context) => _context = context;

    public Task<LibraryResponse?> HandleAsync(int libraryId) =>
        _context.Libraries
            .Where(library => library.Id == libraryId)
            .Select(library => new LibraryResponse(library.Id, library.Name, library.Location))
            .SingleOrDefaultAsync();
}