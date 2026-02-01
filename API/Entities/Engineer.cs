namespace API.Entities;

public class Engineer
{
    public int Id { get; set; }
    public required string Email { get; set; }
    public required string FullName { get; set; }
    public required string CountryCode { get; set; }
    public required string MobileNumber { get; set; }
    public required string City { get; set; }
    public required string Country { get; set; }
    public required string WorkPreference { get; set; } // "Fulltime" or "Part time"
    public string? PersonalIntroVideoUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
