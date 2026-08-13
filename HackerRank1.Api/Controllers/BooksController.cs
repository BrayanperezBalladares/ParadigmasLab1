using HackerRank1.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace HackerRank1.Api.Controllers; [ApiController][Route("api/libraries/{libraryId}/[controller]")] public class BooksController(IBookService service) : ControllerBase { [HttpGet][Authorize] public async Task<IActionResult> GetAll(int libraryId, CancellationToken ct) { var r = await service.GetAsync(libraryId, null, ct); return r.IsNotFound ? NotFound() : Ok(r.Value); } }