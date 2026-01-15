using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace be.Models;

[Table("users")]
public class Engineer
{
    public int Id { get; set; }

    [Required]
    [EmailAddress]
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("full_name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("code")]
    public string CountryCode { get; set; } = string.Empty;

    [Required]
    [Phone]
    [JsonPropertyName("mobile_number")]
    public string MobileNumber { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("location")]
    public string Location { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("employment_type")]
    public string WorkAvailability { get; set; } = string.Empty;
    
    // Authentication fields
    [JsonPropertyName("password_hash")]
    public string? PasswordHash { get; set; }
    
    [JsonPropertyName("role")]
    public string Role { get; set; } = "User"; // User or Admin

    [JsonPropertyName("video_url")]
    public string? VideoUrl { get; set; }
    
    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
