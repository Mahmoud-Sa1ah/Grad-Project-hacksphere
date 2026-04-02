using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PentestHub.API.Data.Models;

public class ActiveLabInstance
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public User? User { get; set; }

    public int LabId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ContainerId { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? DockerNetworkName { get; set; }

    [MaxLength(100)]
    public string? ContainerAlias { get; set; }

    [Required]
    [MaxLength(255)]
    public string Domain { get; set; } = string.Empty;

    [Required]
    public int Port { get; set; }

    [Required]
    public int ExternalPort { get; set; }

    public DateTime Expiration { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
