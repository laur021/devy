using API.Data;
using API.DTOs;
using API.Entities;
using API.Helpers;
using API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API.Services;

public class EngineerService : IEngineerService
{
    private readonly AppDbContext _context;

    public EngineerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, EngineerDto? Engineer, string? ErrorMessage)> CreateEngineerAsync(CreateEngineerDto createDto)
    {
        // Check if email already exists
        if (await _context.Engineers.AnyAsync(e => e.Email == createDto.Email))
        {
            return (false, null, "An engineer with this email already exists");
        }

        var engineer = new Engineer
        {
            Email = createDto.Email,
            FullName = createDto.FullName,
            CountryCode = createDto.CountryCode,
            MobileNumber = createDto.MobileNumber,
            City = createDto.City,
            Country = createDto.Country,
            WorkPreference = createDto.WorkPreference,
            PersonalIntroVideoUrl = createDto.PersonalIntroVideoUrl
        };

        _context.Engineers.Add(engineer);
        await _context.SaveChangesAsync();

        var engineerDto = MapToDto(engineer);

        return (true, engineerDto, null);
    }

    public async Task<PaginatedResult<EngineerDto>> GetEngineersAsync(PagingParams pagingParams)
    {
        var query = _context.Engineers.AsQueryable();

        var totalCount = await query.CountAsync();

        var engineers = await query
            .OrderByDescending(e => e.CreatedAt)
            .Skip((pagingParams.PageNumber - 1) * pagingParams.PageSize)
            .Take(pagingParams.PageSize)
            .Select(e => new EngineerDto
            {
                Id = e.Id,
                Email = e.Email,
                FullName = e.FullName,
                CountryCode = e.CountryCode,
                MobileNumber = e.MobileNumber,
                City = e.City,
                Country = e.Country,
                WorkPreference = e.WorkPreference,
                PersonalIntroVideoUrl = e.PersonalIntroVideoUrl,
                CreatedAt = e.CreatedAt
            })
            .ToListAsync();

        var result = new PaginatedResult<EngineerDto>
        {
            Items = engineers,
            Metadata = new PaginationMetadata
            {
                TotalCount = totalCount,
                PageSize = pagingParams.PageSize,
                CurrentPage = pagingParams.PageNumber,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pagingParams.PageSize)
            }
        };

        return result;
    }

    public async Task<EngineerDto?> GetEngineerByIdAsync(int id)
    {
        var engineer = await _context.Engineers.FindAsync(id);

        if (engineer == null)
        {
            return null;
        }

        return MapToDto(engineer);
    }

    public async Task<(bool Success, EngineerDto? Engineer, string? ErrorMessage)> UpdateEngineerAsync(int id, CreateEngineerDto updateDto)
    {
        var engineer = await _context.Engineers.FindAsync(id);

        if (engineer == null)
        {
            return (false, null, "Engineer not found");
        }

        // Check if email is being changed and if it's already taken by another engineer
        if (engineer.Email != updateDto.Email &&
            await _context.Engineers.AnyAsync(e => e.Email == updateDto.Email))
        {
            return (false, null, "An engineer with this email already exists");
        }

        engineer.Email = updateDto.Email;
        engineer.FullName = updateDto.FullName;
        engineer.CountryCode = updateDto.CountryCode;
        engineer.MobileNumber = updateDto.MobileNumber;
        engineer.City = updateDto.City;
        engineer.Country = updateDto.Country;
        engineer.WorkPreference = updateDto.WorkPreference;
        engineer.PersonalIntroVideoUrl = updateDto.PersonalIntroVideoUrl;

        await _context.SaveChangesAsync();

        var engineerDto = MapToDto(engineer);

        return (true, engineerDto, null);
    }

    public async Task<bool> DeleteEngineerAsync(int id)
    {
        var engineer = await _context.Engineers.FindAsync(id);

        if (engineer == null)
        {
            return false;
        }

        _context.Engineers.Remove(engineer);
        await _context.SaveChangesAsync();

        return true;
    }

    private static EngineerDto MapToDto(Engineer engineer)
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
