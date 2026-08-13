using Microsoft.AspNetCore.Mvc;

namespace HackerRank1.Features.Libraries.Update;

[ApiController]
[Route("api/libraries")]
public sealed class UpdateLibraryController : ControllerBase
{
    private readonly UpdateLibraryHandler _handler;
    public UpdateLibraryController(UpdateLibraryHandler handler) => _handler = handler;
    [HttpPut("{libraryId}")]
    public async Task<IActionResult> Update(int libraryId, UpdateLibraryRequest request) => await _handler.HandleAsync(libraryId, request) ? NoContent() : NotFound();
}