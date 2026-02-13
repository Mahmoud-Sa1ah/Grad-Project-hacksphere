using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PentestHub.API.Data.Models;

public class LabInstance
{
    [Key]
    public int InstanceId { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public int LabId { get; set; }
    public Lab? Lab { get; set; }

    [MaxLength(100)]
    public string ContainerId { get; set; } = string.Empty;

    public int AssignedPort { get; set; } // External port mapped to user

    public string Status { get; set; } = "Running"; // Running, Stopped

    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
}
