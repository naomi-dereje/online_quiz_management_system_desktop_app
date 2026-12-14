using System.ComponentModel.DataAnnotations;

namespace QuizMaster.Data.Entities;

public class Option
{
    [Key]
    public int Id { get; set; }

    public int QuestionId { get; set; }
    public Question? Question { get; set; }

    [Required]
    [MaxLength(500)]
    public string Text { get; set; } = string.Empty;

    public bool IsCorrect { get; set; }
}
