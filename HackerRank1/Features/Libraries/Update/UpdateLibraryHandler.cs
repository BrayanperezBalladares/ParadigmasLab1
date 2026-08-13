using LibraryService.WebAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.Features.Libraries.Update;

public sealed class UpdateLibraryHandler
{
    private readonly LibraryContext _context;
    public UpdateLibraryHandler(LibraryContext context) => _context = context;
    public async Task<bool> HandleAsync(int routeLibraryId, UpdateLibraryRequest request)
    {
        if (!await _context.Libraries.AnyAsync(library => library.Id == routeLibraryId)) return false;
        var library = await _context.Libraries.SingleAsync(item => item.Id == request.Id);
        library.Name = request.Name;
        library.Location = request.Location;
        await _context.SaveChangesAsync();
        return true;
    }
}