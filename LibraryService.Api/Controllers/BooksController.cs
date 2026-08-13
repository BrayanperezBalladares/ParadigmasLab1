using LibraryService.Api.DTOs;
using LibraryService.BusinessLogic.Interfaces;
using LibraryService.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace LibraryService.Api.Controllers;

[ApiController]
[Route("api/libraries/{libraryId:int}/[controller]")]
public class BooksController(IBooksService service) : ControllerBase
{
    [HttpGet][Authorize] public async Task<IActionResult> GetAll(int libraryId, CancellationToken ct) { var xs = await service.GetAsync(libraryId, null, ct); return xs is null ? NotFound() : Ok(xs.Select(Map)); }
    [HttpPost] public async Task<IActionResult> Add(int libraryId, BookDto dto, CancellationToken ct) { var x = await service.AddAsync(libraryId, new Book { Name = dto.Name, Category = dto.Category }, ct); return x is null ? NotFound() : StatusCode(StatusCodes.Status201Created, Map(x)); }
    private static BookDto Map(Book x) => new() { Id = x.Id, Name = x.Name, Category = x.Category, LibraryId = x.LibraryId };
}