using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PentestHub.API.Data.Models;

/// <summary>
/// Database-driven global target whitelist. Replaces the hardcoded HashSet in ScopeValidationService.
/// Targets in this list are allowed for all users without domain verification.
/// </summary>
public class GlobalTargetWhitelist
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(255)]
    public string Domain { get; set; } = string.Empty;

    public int? AddedByUserId { get; set; }

    [ForeignKey("AddedByUserId")]
    public User? AddedByUser { get; set; }

    [MaxLength(500)]
    public string? Reason { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
