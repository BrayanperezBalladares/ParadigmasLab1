using Microsoft.AspNetCore.Mvc;

namespace HackerRank1.Features.Libraries.GetAll;

[ApiController]
[Route("api/libraries")]
public sealed class GetAllLibrariesController : ControllerBase
{
    private readonly GetAllLibrariesHandler _handler;

    public GetAllLibrariesController(GetAllLibrariesHandler handler) => _handler = handler;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _handler.HandleAsync());
}