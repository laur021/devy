using API.DTOs;
using API.Interfaces;

namespace API.Services;

public class LocationService : ILocationService
{
    public Task<IEnumerable<LocationDto>> GetLocationsAsync()
    {
        var locations = new List<LocationDto>
        {
            new LocationDto { Id = 1, City = "New York", Country = "United States" },
            new LocationDto { Id = 2, City = "Los Angeles", Country = "United States" },
            new LocationDto { Id = 3, City = "Chicago", Country = "United States" },
            new LocationDto { Id = 4, City = "London", Country = "United Kingdom" },
            new LocationDto { Id = 5, City = "Manchester", Country = "United Kingdom" },
            new LocationDto { Id = 6, City = "Paris", Country = "France" },
            new LocationDto { Id = 7, City = "Lyon", Country = "France" },
            new LocationDto { Id = 8, City = "Berlin", Country = "Germany" },
            new LocationDto { Id = 9, City = "Munich", Country = "Germany" },
            new LocationDto { Id = 10, City = "Tokyo", Country = "Japan" },
            new LocationDto { Id = 11, City = "Osaka", Country = "Japan" },
            new LocationDto { Id = 12, City = "Sydney", Country = "Australia" },
            new LocationDto { Id = 13, City = "Melbourne", Country = "Australia" },
            new LocationDto { Id = 14, City = "Toronto", Country = "Canada" },
            new LocationDto { Id = 15, City = "Vancouver", Country = "Canada" },
            new LocationDto { Id = 16, City = "Dubai", Country = "United Arab Emirates" },
            new LocationDto { Id = 17, City = "Singapore", Country = "Singapore" },
            new LocationDto { Id = 18, City = "Hong Kong", Country = "Hong Kong" },
            new LocationDto { Id = 19, City = "Amsterdam", Country = "Netherlands" },
            new LocationDto { Id = 20, City = "Barcelona", Country = "Spain" },
            new LocationDto { Id = 21, City = "Madrid", Country = "Spain" },
            new LocationDto { Id = 22, City = "Rome", Country = "Italy" },
            new LocationDto { Id = 23, City = "Milan", Country = "Italy" },
            new LocationDto { Id = 24, City = "Stockholm", Country = "Sweden" },
            new LocationDto { Id = 25, City = "Copenhagen", Country = "Denmark" }
        };

        return Task.FromResult<IEnumerable<LocationDto>>(locations);
    }
}
