using LibraryService.WebAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.Features.Books.GetByLibrary;

public sealed class GetBooksByLibraryHandler
{
    private readonly LibraryContext _context;
    public GetBooksByLibraryHandler(LibraryContext context) => _context = context;
    public Task<List<BookResponse>> HandleAsync(int libraryId) => _context.Books.Where(book => book.LibraryId == libraryId).Select(book => new BookResponse(book.Id, book.Name, book.Category, book.LibraryId, null)).ToListAsync();
}