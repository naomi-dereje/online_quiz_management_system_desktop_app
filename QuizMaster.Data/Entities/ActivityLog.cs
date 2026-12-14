using System.ComponentModel.DataAnnotations;

namespace QuizMaster.Data.Entities;

public class ActivityLog
{
    [Key]
    public int Id { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public int? UserId { get; set; }
    public User? User { get; set; }

    [Required]
    [MaxLength(120)]
    public string ActorName { get; set; } = string.Empty;

    [Required]
    [MaxLength(40)]
    public string ActorRole { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Action { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Details { get; set; } = string.Empty;
}
