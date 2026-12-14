using System.ComponentModel.DataAnnotations;
using QuizMaster.Data.Entities;

namespace QuizMaster.BusinessApi.DTOs;

public class SaveQuizDto
{
    public int CreatedByLecturerId { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Range(1, 300)]
    public int DurationMinutes { get; set; }

    public DateTime AvailableFrom { get; set; }

    public DateTime AvailableUntil { get; set; }

    public QuizStatus Status { get; set; } = QuizStatus.Draft;

    [Required, MaxLength(100)]
    public string Department { get; set; } = string.Empty;

    [Range(1, 6)]
    public int AcademicYear { get; set; } = 1;

    [Range(1, 3)]
    public int Semester { get; set; } = 1;
}

public class SaveOptionDto
{
    [Required, MaxLength(500)]
    public string Text { get; set; } = string.Empty;

    public bool IsCorrect { get; set; }
}

public class SaveQuestionDto
{
    [Required, MaxLength(1000)]
    public string Text { get; set; } = string.Empty;

    [Range(1, 100)]
    public int Marks { get; set; } = 1;

    [Required, MinLength(2)]
    public List<SaveOptionDto> Options { get; set; } = new();

    public int? ActorUserId { get; set; }
}

public class OptionDetailDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
}

public class QuestionDetailDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public int Marks { get; set; }
    public List<OptionDetailDto> Options { get; set; } = new();
}

public class QuizDetailDto
{
    public int Id { get; set; }
    public int CreatedByLecturerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public DateTime AvailableFrom { get; set; }
    public DateTime AvailableUntil { get; set; }
    public QuizStatus Status { get; set; }
    public string Department { get; set; } = string.Empty;
    public int AcademicYear { get; set; }
    public int Semester { get; set; }
    public int QuestionCount { get; set; }
    public int TotalMarks { get; set; }
    public List<QuestionDetailDto> Questions { get; set; } = new();
}

// Student-facing DTOs: IsCorrect is intentionally omitted so students cannot see correct answers.
public class StudentOptionDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
}

public class StudentQuestionDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public int Marks { get; set; }
    public List<StudentOptionDto> Options { get; set; } = new();
}

public class StudentQuizDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public DateTime AvailableFrom { get; set; }
    public DateTime AvailableUntil { get; set; }
    public string Department { get; set; } = string.Empty;
    public int AcademicYear { get; set; }
    public int Semester { get; set; }
    public int QuestionCount { get; set; }
    public int TotalMarks { get; set; }
    public bool AlreadyCompleted { get; set; }
    public List<StudentQuestionDto> Questions { get; set; } = new();
}
