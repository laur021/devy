using API.DTOs;
using API.Helpers;

namespace API.Interfaces;

public interface IEngineerService
{
    Task<(bool Success, EngineerDto? Engineer, string? ErrorMessage)> CreateEngineerAsync(CreateEngineerDto createDto);
    Task<PaginatedResult<EngineerDto>> GetEngineersAsync(PagingParams pagingParams);
    Task<EngineerDto?> GetEngineerByIdAsync(int id);
    Task<(bool Success, EngineerDto? Engineer, string? ErrorMessage)> UpdateEngineerAsync(int id, CreateEngineerDto updateDto);
    Task<bool> DeleteEngineerAsync(int id);
}
