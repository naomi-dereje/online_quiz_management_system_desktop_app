using System.ComponentModel.DataAnnotations;

namespace QuizMaster.BusinessApi.DTOs;

public class SubmitAnswerDto
{
    [Required]
    public int QuestionId { get; set; }

    [Required]
    public int SelectedOptionId { get; set; }
}

public class SubmitAttemptDto
{
    [Required]
    public int StudentId { get; set; }

    [Required]
    public int QuizId { get; set; }

    public DateTime StartedAt { get; set; }

    public List<SubmitAnswerDto> Answers { get; set; } = new();
}

public class AttemptDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentSchoolId { get; set; } = string.Empty;
    public int QuizId { get; set; }
    public string QuizTitle { get; set; } = string.Empty;
    public int TotalMarks { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public int Score { get; set; }
    public double Percentage { get; set; }
    public bool Passed { get; set; }
}

public class AnswerReviewItemDto
{
    public int QuestionId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public int Marks { get; set; }
    public string SelectedOptionText { get; set; } = string.Empty;
    public string CorrectOptionText { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
}

public class AttemptReviewDto
{
    public AttemptDto Attempt { get; set; } = new();
    public List<AnswerReviewItemDto> Answers { get; set; } = new();
}
