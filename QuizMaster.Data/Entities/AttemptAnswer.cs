using System.ComponentModel.DataAnnotations;

namespace QuizMaster.Data.Entities;

public class AttemptAnswer
{
    [Key]
    public int Id { get; set; }

    public int AttemptId { get; set; }
    public Attempt? Attempt { get; set; }

    public int QuestionId { get; set; }
    public Question? Question { get; set; }

    public int SelectedOptionId { get; set; }
    public Option? SelectedOption { get; set; }
}
