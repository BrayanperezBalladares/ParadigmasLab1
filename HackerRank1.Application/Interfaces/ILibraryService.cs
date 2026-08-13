using HackerRank1.Application.Common;
using HackerRank1.Application.DTOs;
namespace HackerRank1.Application.Interfaces;

public interface ILibraryService { Task<IReadOnlyList<LibraryDto>> GetAsync(int[]? ids, CancellationToken cancellationToken = default); Task<ServiceResult<LibraryDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default); Task<ServiceResult<LibraryDto>> AddAsync(LibraryRequest request, CancellationToken cancellationToken = default); Task<ServiceResult<LibraryDto>> UpdateAsync(int id, LibraryRequest request, CancellationToken cancellationToken = default); }