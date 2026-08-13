using Microsoft.AspNetCore.Mvc;

namespace HackerRank1.Features.Libraries.GetById;

[ApiController]
[Route("api/libraries")]
public sealed class GetLibraryByIdController : ControllerBase
{
    private readonly GetLibraryByIdHandler _handler;

    public GetLibraryByIdController(GetLibraryByIdHandler handler) => _handler = handler;

    [HttpGet("{libraryId}")]
    public async Task<IActionResult> Get(int libraryId)
    {
        var library = await _handler.HandleAsync(libraryId);
        return library is null ? NotFound() : Ok(library);
    }
}