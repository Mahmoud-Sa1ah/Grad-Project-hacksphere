using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PentestHub.API.Data.Models;

public class AuditLog
{
    [Key]
    public long AuditId { get; set; }

    [Required]
    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public User? User { get; set; }

    public int ToolId { get; set; }

    [Required]
    [MaxLength(255)]
    public string Target { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Mode { get; set; } = "Safe"; // Safe, Verified

    [MaxLength(45)]
    public string? ResolvedIP { get; set; }

    [MaxLength(100)]
    public string? ContainerId { get; set; }

    [MaxLength(255)]
    public string? DockerImageDigest { get; set; }

    [MaxLength(100)]
    public string? ToolVersion { get; set; }

    [MaxLength(500)]
    public string? ArgumentsProfile { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "Initiated"; // Initiated, Validated, Launched, Completed, Failed, Blocked

    [MaxLength(1000)]
    public string? Details { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
