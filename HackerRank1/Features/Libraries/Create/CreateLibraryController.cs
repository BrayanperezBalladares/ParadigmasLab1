using Microsoft.AspNetCore.Mvc;

namespace HackerRank1.Features.Libraries.Create;

[ApiController]
[Route("api/libraries")]
public sealed class CreateLibraryController : ControllerBase
{
    private readonly CreateLibraryHandler _handler;
    public CreateLibraryController(CreateLibraryHandler handler) => _handler = handler;
    [HttpPost]
    public async Task<IActionResult> Create(CreateLibraryRequest request) => Ok(await _handler.HandleAsync(request));
}