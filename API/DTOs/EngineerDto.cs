namespace API.DTOs;

public class EngineerDto
{
    public int Id { get; set; }
    public required string Email { get; set; }
    public required string FullName { get; set; }
    public required string CountryCode { get; set; }
    public required string MobileNumber { get; set; }
    public required string City { get; set; }
    public required string Country { get; set; }
    public required string WorkPreference { get; set; }
    public string? PersonalIntroVideoUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}
