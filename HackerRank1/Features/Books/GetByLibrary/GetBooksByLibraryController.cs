using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerRank1.Features.Books.GetByLibrary;

[ApiController]
[Route("api/libraries/{libraryId}/books")]
public sealed class GetBooksByLibraryController : ControllerBase
{
    private readonly GetBooksByLibraryHandler _handler;
    public GetBooksByLibraryController(GetBooksByLibraryHandler handler) => _handler = handler;
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAll(int libraryId) => Ok(await _handler.HandleAsync(libraryId));
}