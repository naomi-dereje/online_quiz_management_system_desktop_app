using System.ComponentModel.DataAnnotations;

namespace QuizMaster.Data.Entities;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string SchoolId { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public Role Role { get; set; }

    public bool IsActive { get; set; } = true;

    [MaxLength(100)]
    public string Department { get; set; } = string.Empty;

    public int AcademicYear { get; set; }

    public int Semester { get; set; }

    public ApprovalStatus ApprovalStatus { get; set; } = ApprovalStatus.Approved;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Quiz> CreatedQuizzes { get; set; } = new List<Quiz>();
    public ICollection<Attempt> Attempts { get; set; } = new List<Attempt>();
    public ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();
}
