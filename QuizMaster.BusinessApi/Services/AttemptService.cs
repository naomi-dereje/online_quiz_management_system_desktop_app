using Microsoft.EntityFrameworkCore;
using QuizMaster.BusinessApi.DTOs;
using QuizMaster.Data.Context;
using QuizMaster.Data.Entities;

namespace QuizMaster.BusinessApi.Services;

public class AttemptService : IAttemptService
{
    private const int PassPercent = 50;
    private const int MaxAttempts = 1;

    private readonly AppDbContext _context;
    private readonly IActivityService _activityService;

    public AttemptService(AppDbContext context, IActivityService activityService)
    {
        _context = context;
        _activityService = activityService;
    }

    public async Task<ServiceResult<AttemptDto>> SubmitAttemptAsync(SubmitAttemptDto dto)
    {
        var student = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.StudentId && u.Role == Role.Student);
        if (student == null)
        {
            return ServiceResult<AttemptDto>.Fail(404, "Student not found.");
        }

        if (student.ApprovalStatus != ApprovalStatus.Approved)
        {
            return ServiceResult<AttemptDto>.Fail(403, "Only approved students can submit quizzes.");
        }

        var quiz = await _context.Quizzes
            .Include(q => q.Questions)
            .ThenInclude(qu => qu.Options)
            .FirstOrDefaultAsync(q => q.Id == dto.QuizId);

        if (quiz == null)
        {
            return ServiceResult<AttemptDto>.Fail(404, "Quiz not found.");
        }

        bool matchesGroup = !string.IsNullOrWhiteSpace(student.Department)
            && student.AcademicYear >= 1
            && student.Semester >= 1
            && string.Equals(student.Department, quiz.Department, StringComparison.OrdinalIgnoreCase)
            && student.AcademicYear == quiz.AcademicYear
            && student.Semester == quiz.Semester;

        if (!matchesGroup)
        {
            return ServiceResult<AttemptDto>.Fail(403, "You are not assigned to this quiz's group.");
        }

        var today = DateTime.Today;
        bool isOpen = quiz.Status == QuizStatus.Published
            && quiz.Questions.Count > 0
            && quiz.AvailableFrom.Date <= today
            && quiz.AvailableUntil.Date >= today;

        if (!isOpen)
        {
            return ServiceResult<AttemptDto>.Fail(400, "This quiz is not open.");
        }

        int existingAttempts = await _context.Attempts
            .CountAsync(a => a.StudentId == dto.StudentId && a.QuizId == dto.QuizId && a.SubmittedAt != null);

        if (existingAttempts >= MaxAttempts)
        {
            return ServiceResult<AttemptDto>.Fail(409, "You have already taken this quiz.");
        }

        int score = 0;
        var attemptAnswers = new List<AttemptAnswer>();
        var distinctAnswers = dto.Answers
            .GroupBy(a => a.QuestionId)
            .Select(g => g.Last());

        foreach (var ans in distinctAnswers)
        {
            var question = quiz.Questions.FirstOrDefault(q => q.Id == ans.QuestionId);
            if (question == null) continue;

            var chosenOption = question.Options.FirstOrDefault(o => o.Id == ans.SelectedOptionId);
            if (chosenOption == null) continue;

            if (chosenOption.IsCorrect)
            {
                score += question.Marks;
            }

            attemptAnswers.Add(new AttemptAnswer
            {
                QuestionId = question.Id,
                SelectedOptionId = chosenOption.Id
            });
        }

        int totalMarks = quiz.Questions.Sum(q => q.Marks);
        double percentage = totalMarks == 0 ? 0 : Math.Round(score * 100.0 / totalMarks, 1);

        var attempt = new Attempt
        {
            StudentId = student.Id,
            QuizId = quiz.Id,
            StartedAt = dto.StartedAt == default ? DateTime.Now : dto.StartedAt,
            SubmittedAt = DateTime.Now,
            Score = score,
            Percentage = percentage,
            Answers = attemptAnswers
        };

        _context.Attempts.Add(attempt);
        await _context.SaveChangesAsync();

        await _activityService.LogAsync(student, "Submitted Attempt", $"{quiz.Title} ({attempt.Percentage}%)");

        var attemptDto = new AttemptDto
        {
            Id = attempt.Id,
            StudentId = student.Id,
            StudentName = student.FullName,
            StudentSchoolId = student.SchoolId,
            QuizId = quiz.Id,
            QuizTitle = quiz.Title,
            TotalMarks = totalMarks,
            StartedAt = attempt.StartedAt,
            SubmittedAt = attempt.SubmittedAt,
            Score = attempt.Score,
            Percentage = attempt.Percentage,
            Passed = attempt.Percentage >= PassPercent
        };

        return ServiceResult<AttemptDto>.Created(attemptDto, "Attempt submitted.");
    }

    public async Task<List<AttemptDto>> GetAttemptsAsync(int? quizId = null, int? studentId = null)
    {
        var query = _context.Attempts
            .Include(a => a.Student)
            .Include(a => a.Quiz)
            .ThenInclude(q => q!.Questions)
            .Where(a => a.SubmittedAt != null);

        if (quizId.HasValue)
        {
            query = query.Where(a => a.QuizId == quizId.Value);
        }

        if (studentId.HasValue)
        {
            query = query.Where(a => a.StudentId == studentId.Value);
        }

        var attempts = await query
            .OrderByDescending(a => a.SubmittedAt)
            .ToListAsync();

        return attempts.Select(a => new AttemptDto
        {
            Id = a.Id,
            StudentId = a.StudentId,
            StudentName = a.Student != null ? a.Student.FullName : $"Student #{a.StudentId}",
            StudentSchoolId = a.Student != null ? a.Student.SchoolId : string.Empty,
            QuizId = a.QuizId,
            QuizTitle = a.Quiz != null ? a.Quiz.Title : "(deleted quiz)",
            TotalMarks = a.Quiz != null ? a.Quiz.Questions.Sum(q => q.Marks) : 0,
            StartedAt = a.StartedAt,
            SubmittedAt = a.SubmittedAt,
            Score = a.Score,
            Percentage = a.Percentage,
            Passed = a.Percentage >= PassPercent
        }).ToList();
    }

    public async Task<ServiceResult<AttemptReviewDto>> GetAttemptReviewAsync(int attemptId)
    {
        var attempt = await _context.Attempts
            .Include(a => a.Student)
            .Include(a => a.Answers)
            .Include(a => a.Quiz)
            .ThenInclude(q => q!.Questions)
            .ThenInclude(qu => qu.Options)
            .FirstOrDefaultAsync(a => a.Id == attemptId);

        if (attempt == null || attempt.Quiz == null)
        {
            return ServiceResult<AttemptReviewDto>.Fail(404, "Attempt not found.");
        }

        int totalMarks = attempt.Quiz.Questions.Sum(q => q.Marks);
        var review = new AttemptReviewDto
        {
            Attempt = new AttemptDto
            {
                Id = attempt.Id,
                StudentId = attempt.StudentId,
                StudentName = attempt.Student != null ? attempt.Student.FullName : $"Student #{attempt.StudentId}",
                StudentSchoolId = attempt.Student != null ? attempt.Student.SchoolId : string.Empty,
                QuizId = attempt.QuizId,
                QuizTitle = attempt.Quiz.Title,
                TotalMarks = totalMarks,
                StartedAt = attempt.StartedAt,
                SubmittedAt = attempt.SubmittedAt,
                Score = attempt.Score,
                Percentage = attempt.Percentage,
                Passed = attempt.Percentage >= PassPercent
            }
        };

        foreach (var q in attempt.Quiz.Questions)
        {
            var answer = attempt.Answers.FirstOrDefault(a => a.QuestionId == q.Id);
            var chosen = answer != null ? q.Options.FirstOrDefault(o => o.Id == answer.SelectedOptionId) : null;
            var correct = q.Options.FirstOrDefault(o => o.IsCorrect);

            review.Answers.Add(new AnswerReviewItemDto
            {
                QuestionId = q.Id,
                QuestionText = q.Text,
                Marks = q.Marks,
                SelectedOptionText = chosen == null ? "(no answer)" : chosen.Text,
                CorrectOptionText = correct == null ? "-" : correct.Text,
                IsCorrect = chosen != null && chosen.IsCorrect
            });
        }

        return ServiceResult<AttemptReviewDto>.Ok(review);
    }
}
