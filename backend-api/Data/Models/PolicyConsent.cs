using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PentestHub.API.Data.Models;

public class PolicyConsent
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    [Required]
    [MaxLength(50)]
    public string PolicyVersion { get; set; } = string.Empty;

    public DateTime AcceptedAt { get; set; }

    [MaxLength(50)]
    public string? IpAddress { get; set; }

    [MaxLength(500)]
    public string? UserAgent { get; set; }

    // Navigation property
    [ForeignKey("UserId")]
    public User? User { get; set; }
}
