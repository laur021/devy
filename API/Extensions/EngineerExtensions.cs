using API.DTOs;
using API.Entities;

namespace API.Extensions;

public static class EngineerExtensions
{
    public static EngineerDto ToDto(this Engineer engineer)
    {
        return new EngineerDto
        {
            Id = engineer.Id,
            Email = engineer.Email,
            FullName = engineer.FullName,
            CountryCode = engineer.CountryCode,
            MobileNumber = engineer.MobileNumber,
            City = engineer.City,
            Country = engineer.Country,
            WorkPreference = engineer.WorkPreference,
            PersonalIntroVideoUrl = engineer.PersonalIntroVideoUrl,
            CreatedAt = engineer.CreatedAt
        };
    }
}
