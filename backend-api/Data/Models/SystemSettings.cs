using System.ComponentModel.DataAnnotations;

namespace PentestHub.API.Data.Models;

public class SystemSettings
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Key { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Value { get; set; } = string.Empty;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Well-known keys
    public static class Keys
    {
        public const string DisableAllScans = "DisableAllScans";
        public const string MaxConcurrentScansPerUser = "MaxConcurrentScansPerUser";
        public const string MaxScansPerHourPerUser = "MaxScansPerHourPerUser";
        public const string ScanTimeoutMinutes = "ScanTimeoutMinutes";
        public const string MaxOutputSizeBytes = "MaxOutputSizeBytes";
        public const string TrustedRegistryPrefix = "TrustedRegistryPrefix";
    }
}
