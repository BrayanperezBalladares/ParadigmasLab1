using LibraryService.WebAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.Features.Libraries.GetAll;

public sealed class GetAllLibrariesHandler
{
    private readonly LibraryContext _context;

    public GetAllLibrariesHandler(LibraryContext context) => _context = context;

    public Task<List<LibraryResponse>> HandleAsync() =>
        _context.Libraries
            .Select(library => new LibraryResponse(library.Id, library.Name, library.Location))
            .ToListAsync();
}