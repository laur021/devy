using API.DTOs;

namespace API.Interfaces;

public interface ILocationService
{
    Task<IEnumerable<LocationDto>> GetLocationsAsync();
}
