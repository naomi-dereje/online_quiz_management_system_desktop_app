using System.ComponentModel.DataAnnotations;

namespace QuizMaster.Data.Entities;

public class Quiz
{
    [Key]
    public int Id { get; set; }

    public int CreatedByLecturerId { get; set; }
    public User? CreatedByLecturer { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Range(1, 300)]
    public int DurationMinutes { get; set; }

    public DateTime AvailableFrom { get; set; }

    public DateTime AvailableUntil { get; set; }

    public QuizStatus Status { get; set; } = QuizStatus.Draft;

    [Required]
    [MaxLength(100)]
    public string Department { get; set; } = string.Empty;

    public int AcademicYear { get; set; } = 1;

    public int Semester { get; set; } = 1;

    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<Attempt> Attempts { get; set; } = new List<Attempt>();
}
