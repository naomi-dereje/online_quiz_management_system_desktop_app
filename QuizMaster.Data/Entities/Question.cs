using System.ComponentModel.DataAnnotations;

namespace QuizMaster.Data.Entities;

public class Question
{
    [Key]
    public int Id { get; set; }

    public int QuizId { get; set; }
    public Quiz? Quiz { get; set; }

    [Required]
    [MaxLength(1000)]
    public string Text { get; set; } = string.Empty;

    [Range(1, 100)]
    public int Marks { get; set; } = 1;

    public ICollection<Option> Options { get; set; } = new List<Option>();
    public ICollection<AttemptAnswer> AttemptAnswers { get; set; } = new List<AttemptAnswer>();
}
