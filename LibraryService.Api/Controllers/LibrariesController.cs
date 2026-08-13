using LibraryService.Api.DTOs;
using LibraryService.BusinessLogic.Interfaces;
using LibraryService.Entities;
using Microsoft.AspNetCore.Mvc;
namespace LibraryService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LibrariesController(ILibrariesService service) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> GetAll(CancellationToken ct) => Ok((await service.GetAsync(null, ct)).Select(Map));
    [HttpGet("{libraryId:int}")] public async Task<IActionResult> Get(int libraryId, CancellationToken ct) { var x = await service.FindAsync(libraryId, ct); return x is null ? NotFound() : Ok(Map(x)); }
    [HttpPost] public async Task<IActionResult> Add(LibraryDto dto, CancellationToken ct) { var x = await service.AddAsync(new Library { Name = dto.Name, Location = dto.Location }, ct); return Ok(Map(x)); }
    [HttpPut("{libraryId:int}")] public async Task<IActionResult> Update(int libraryId, LibraryDto dto, CancellationToken ct) { var x = await service.UpdateAsync(libraryId, new Library { Name = dto.Name, Location = dto.Location }, ct); return x is null ? NotFound() : NoContent(); }
    [HttpDelete("{libraryId:int}")] public async Task<IActionResult> Delete(int libraryId, CancellationToken ct) => await service.DeleteAsync(libraryId, ct) ? NoContent() : NotFound();
    private static LibraryDto Map(Library x) => new() { Id = x.Id, Name = x.Name, Location = x.Location };
}