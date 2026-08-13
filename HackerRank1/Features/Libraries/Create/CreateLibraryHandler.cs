using LibraryService.WebAPI.Data;

namespace HackerRank1.Features.Libraries.Create;

public sealed class CreateLibraryHandler
{
    private readonly LibraryContext _context;
    public CreateLibraryHandler(LibraryContext context) => _context = context;
    public async Task<CreateLibraryResponse> HandleAsync(CreateLibraryRequest request)
    {
        var library = new Library { Id = request.Id, Name = request.Name, Location = request.Location };
        await _context.Libraries.AddAsync(library);
        await _context.SaveChangesAsync();
        return new CreateLibraryResponse(library.Id, library.Name, library.Location);
    }
}