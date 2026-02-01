using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

public class CreateEngineerDto
{
    [Required]
    [EmailAddress]
    public required string Email { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public required string FullName { get; set; }

    [Required]
    public required string CountryCode { get; set; }

    [Required]
    [Phone]
    public required string MobileNumber { get; set; }

    [Required]
    public required string City { get; set; }

    [Required]
    public required string Country { get; set; }

    [Required]
    public required string WorkPreference { get; set; }

    public string? PersonalIntroVideoUrl { get; set; }
}
