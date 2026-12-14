using System.ComponentModel.DataAnnotations;

namespace QuizMaster.Data.Entities;

public class Attempt
{
    [Key]
    public int Id { get; set; }

    public int StudentId { get; set; }
    public User? Student { get; set; }

    public int QuizId { get; set; }
    public Quiz? Quiz { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? SubmittedAt { get; set; }

    public int Score { get; set; }

    public double Percentage { get; set; }

    public ICollection<AttemptAnswer> Answers { get; set; } = new List<AttemptAnswer>();
}
