using Microsoft.EntityFrameworkCore;
using QuizMaster.BusinessApi.DTOs;
using QuizMaster.Data.Context;
using QuizMaster.Data.Entities;

namespace QuizMaster.BusinessApi.Services;

public class QuizService : IQuizService
{
    private readonly AppDbContext _context;
    private readonly IActivityService _activityService;

    public QuizService(AppDbContext context, IActivityService activityService)
    {
        _context = context;
        _activityService = activityService;
    }

    public async Task<List<QuizDetailDto>> GetAllQuizzesAsync()
    {
        var quizzes = await _context.Quizzes
            .Include(q => q.Questions)
            .ThenInclude(qu => qu.Options)
            .OrderBy(q => q.Id)
            .ToListAsync();

        return quizzes.Select(MapToDetailDto).ToList();
    }

    public async Task<ServiceResult<QuizDetailDto>> GetQuizByIdAsync(int quizId)
    {
        var quiz = await _context.Quizzes
            .Include(q => q.Questions)
            .ThenInclude(qu => qu.Options)
            .FirstOrDefaultAsync(q => q.Id == quizId);

        if (quiz == null)
        {
            return ServiceResult<QuizDetailDto>.Fail(404, "Quiz not found.");
        }

        return ServiceResult<QuizDetailDto>.Ok(MapToDetailDto(quiz));
    }

    public async Task<ServiceResult<List<StudentQuizDto>>> GetAvailableQuizzesForStudentAsync(int studentId)
    {
        var student = await _context.Users.FirstOrDefaultAsync(u => u.Id == studentId && u.Role == Role.Student);
        if (student == null)
        {
            return ServiceResult<List<StudentQuizDto>>.Fail(404, "Student not found.");
        }

        if (student.ApprovalStatus != ApprovalStatus.Approved ||
            string.IsNullOrWhiteSpace(student.Department) ||
            student.AcademicYear < 1 ||
            student.Semester < 1)
        {
            return ServiceResult<List<StudentQuizDto>>.Ok(new List<StudentQuizDto>());
        }

        var today = DateTime.Today;
        var openQuizzes = await _context.Quizzes
            .Include(q => q.Questions)
            .ThenInclude(qu => qu.Options)
            .Where(q => q.Status == QuizStatus.Published
                && q.Questions.Any()
                && q.AvailableFrom.Date <= today
                && q.AvailableUntil.Date >= today
                && q.Department.ToLower() == student.Department.ToLower()
                && q.AcademicYear == student.AcademicYear
                && q.Semester == student.Semester)
            .OrderBy(q => q.AvailableUntil)
            .ToListAsync();

        var completedQuizIds = await _context.Attempts
            .Where(a => a.StudentId == studentId && a.SubmittedAt != null)
            .Select(a => a.QuizId)
            .ToListAsync();

        var result = openQuizzes.Select(q => MapToStudentDto(q, completedQuizIds.Contains(q.Id))).ToList();
        return ServiceResult<List<StudentQuizDto>>.Ok(result);
    }

    public async Task<ServiceResult<StudentQuizDto>> GetQuizForStudentAsync(int quizId, int studentId)
    {
        var student = await _context.Users.FirstOrDefaultAsync(u => u.Id == studentId && u.Role == Role.Student);
        if (student == null)
        {
            return ServiceResult<StudentQuizDto>.Fail(404, "Student not found.");
        }

        var quiz = await _context.Quizzes
            .Include(q => q.Questions)
            .ThenInclude(qu => qu.Options)
            .FirstOrDefaultAsync(q => q.Id == quizId);

        if (quiz == null)
        {
            return ServiceResult<StudentQuizDto>.Fail(404, "Quiz not found.");
        }

        if (student.ApprovalStatus != ApprovalStatus.Approved)
        {
            return ServiceResult<StudentQuizDto>.Fail(403, "Your account is not approved to take exams.");
        }

        bool matchesGroup = !string.IsNullOrWhiteSpace(student.Department)
            && student.AcademicYear >= 1
            && student.Semester >= 1
            && string.Equals(student.Department, quiz.Department, StringComparison.OrdinalIgnoreCase)
            && student.AcademicYear == quiz.AcademicYear
            && student.Semester == quiz.Semester;

        if (!matchesGroup)
        {
            return ServiceResult<StudentQuizDto>.Fail(403,
                $"This exam is restricted to {quiz.Department} (Year {quiz.AcademicYear}, Sem {quiz.Semester}).");
        }

        var today = DateTime.Today;
        bool isOpen = quiz.Status == QuizStatus.Published
            && quiz.Questions.Count > 0
            && quiz.AvailableFrom.Date <= today
            && quiz.AvailableUntil.Date >= today;

        if (!isOpen)
        {
            return ServiceResult<StudentQuizDto>.Fail(400, "This quiz is not open.");
        }

        bool alreadyCompleted = await _context.Attempts
            .AnyAsync(a => a.StudentId == studentId && a.QuizId == quizId && a.SubmittedAt != null);

        return ServiceResult<StudentQuizDto>.Ok(MapToStudentDto(quiz, alreadyCompleted));
    }

    public async Task<ServiceResult<QuizDetailDto>> CreateQuizAsync(SaveQuizDto dto)
    {
        if (dto.AvailableUntil.Date < dto.AvailableFrom.Date)
        {
            return ServiceResult<QuizDetailDto>.Fail(400, "The end date must not be before the start date.");
        }

        if (dto.Status == QuizStatus.Published)
        {
            return ServiceResult<QuizDetailDto>.Fail(400, "Add at least one question before publishing.");
        }

        var lecturer = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.CreatedByLecturerId);
        if (lecturer == null)
        {
            return ServiceResult<QuizDetailDto>.Fail(400, "Invalid lecturer ID.");
        }

        var quiz = new Quiz
        {
            CreatedByLecturerId = dto.CreatedByLecturerId,
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            DurationMinutes = dto.DurationMinutes,
            AvailableFrom = dto.AvailableFrom.Date,
            AvailableUntil = dto.AvailableUntil.Date,
            Status = dto.Status,
            Department = dto.Department.Trim(),
            AcademicYear = dto.AcademicYear,
            Semester = dto.Semester
        };

        _context.Quizzes.Add(quiz);
        await _context.SaveChangesAsync();

        await _activityService.LogAsync(lecturer, "Created Quiz", quiz.Title);

        return ServiceResult<QuizDetailDto>.Created(MapToDetailDto(quiz), "Quiz created.");
    }

    public async Task<ServiceResult<QuizDetailDto>> UpdateQuizAsync(int quizId, SaveQuizDto dto)
    {
        if (dto.AvailableUntil.Date < dto.AvailableFrom.Date)
        {
            return ServiceResult<QuizDetailDto>.Fail(400, "The end date must not be before the start date.");
        }

        var quiz = await _context.Quizzes
            .Include(q => q.Questions)
            .ThenInclude(qu => qu.Options)
            .FirstOrDefaultAsync(q => q.Id == quizId);

        if (quiz == null)
        {
            return ServiceResult<QuizDetailDto>.Fail(404, "Quiz not found.");
        }

        if (dto.Status == QuizStatus.Published && quiz.Questions.Count == 0)
        {
            return ServiceResult<QuizDetailDto>.Fail(400, "Add at least one question before publishing.");
        }

        quiz.Title = dto.Title.Trim();
        quiz.Description = dto.Description.Trim();
        quiz.DurationMinutes = dto.DurationMinutes;
        quiz.AvailableFrom = dto.AvailableFrom.Date;
        quiz.AvailableUntil = dto.AvailableUntil.Date;
        quiz.Department = dto.Department.Trim();
        quiz.AcademicYear = dto.AcademicYear;
        quiz.Semester = dto.Semester;
        quiz.Status = dto.Status;

        await _context.SaveChangesAsync();

        var actor = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.CreatedByLecturerId);
        string action = dto.Status == QuizStatus.Published ? "Published Quiz" : "Updated Quiz";
        await _activityService.LogAsync(actor, action, quiz.Title);

        return ServiceResult<QuizDetailDto>.Ok(MapToDetailDto(quiz), "Quiz saved.");
    }

    public async Task<ServiceResult<bool>> DeleteQuizAsync(int quizId, int? actorUserId)
    {
        var quiz = await _context.Quizzes.FirstOrDefaultAsync(q => q.Id == quizId);
        if (quiz == null)
        {
            return ServiceResult<bool>.Fail(404, "Quiz not found.");
        }

        bool hasAttempts = await _context.Attempts.AnyAsync(a => a.QuizId == quizId);
        if (hasAttempts)
        {
            return ServiceResult<bool>.Fail(409, "This quiz has attempts and cannot be deleted.");
        }

        string title = quiz.Title;
        _context.Quizzes.Remove(quiz);
        await _context.SaveChangesAsync();

        var actor = actorUserId.HasValue
            ? await _context.Users.FirstOrDefaultAsync(u => u.Id == actorUserId.Value)
            : null;
        await _activityService.LogAsync(actor, "Deleted Quiz", title);

        return ServiceResult<bool>.Ok(true, "Quiz deleted.");
    }

    public async Task<ServiceResult<QuestionDetailDto>> AddQuestionAsync(int quizId, SaveQuestionDto dto)
    {
        var validationError = ValidateQuestionDto(dto);
        if (validationError != null)
        {
            return ServiceResult<QuestionDetailDto>.Fail(400, validationError);
        }

        var quiz = await _context.Quizzes.FirstOrDefaultAsync(q => q.Id == quizId);
        if (quiz == null)
        {
            return ServiceResult<QuestionDetailDto>.Fail(404, "Quiz not found.");
        }

        var question = new Question
        {
            QuizId = quizId,
            Text = dto.Text.Trim(),
            Marks = dto.Marks,
            Options = dto.Options.Select(o => new Option
            {
                Text = o.Text.Trim(),
                IsCorrect = o.IsCorrect
            }).ToList()
        };

        _context.Questions.Add(question);
        await _context.SaveChangesAsync();

        var actor = dto.ActorUserId.HasValue
            ? await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.ActorUserId.Value)
            : null;
        await _activityService.LogAsync(actor, "Added Question", $"{quiz.Title}: {question.Text}");

        return ServiceResult<QuestionDetailDto>.Created(MapQuestionToDto(question), "Question added.");
    }

    public async Task<ServiceResult<QuestionDetailDto>> UpdateQuestionAsync(int quizId, int questionId, SaveQuestionDto dto)
    {
        var validationError = ValidateQuestionDto(dto);
        if (validationError != null)
        {
            return ServiceResult<QuestionDetailDto>.Fail(400, validationError);
        }

        var quiz = await _context.Quizzes.FirstOrDefaultAsync(q => q.Id == quizId);
        if (quiz == null)
        {
            return ServiceResult<QuestionDetailDto>.Fail(404, "Quiz not found.");
        }

        bool hasAttempts = await _context.Attempts.AnyAsync(a => a.QuizId == quizId);
        if (hasAttempts)
        {
            return ServiceResult<QuestionDetailDto>.Fail(409, "Cannot edit questions on a quiz that already has attempts.");
        }

        var question = await _context.Questions
            .Include(qu => qu.Options)
            .FirstOrDefaultAsync(qu => qu.Id == questionId && qu.QuizId == quizId);

        if (question == null)
        {
            return ServiceResult<QuestionDetailDto>.Fail(404, "Question not found.");
        }

        question.Text = dto.Text.Trim();
        question.Marks = dto.Marks;

        _context.Options.RemoveRange(question.Options);
        question.Options = dto.Options.Select(o => new Option
        {
            QuestionId = question.Id,
            Text = o.Text.Trim(),
            IsCorrect = o.IsCorrect
        }).ToList();

        await _context.SaveChangesAsync();

        var actor = dto.ActorUserId.HasValue
            ? await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.ActorUserId.Value)
            : null;
        await _activityService.LogAsync(actor, "Updated Question", $"{quiz.Title}: {question.Text}");

        return ServiceResult<QuestionDetailDto>.Ok(MapQuestionToDto(question), "Question updated.");
    }

    public async Task<ServiceResult<bool>> DeleteQuestionAsync(int quizId, int questionId, int? actorUserId)
    {
        var quiz = await _context.Quizzes
            .Include(q => q.Questions)
            .FirstOrDefaultAsync(q => q.Id == quizId);

        if (quiz == null)
        {
            return ServiceResult<bool>.Fail(404, "Quiz not found.");
        }

        bool hasAttempts = await _context.Attempts.AnyAsync(a => a.QuizId == quizId);
        if (hasAttempts)
        {
            return ServiceResult<bool>.Fail(409, "Cannot delete questions from a quiz that already has attempts.");
        }

        var question = quiz.Questions.FirstOrDefault(qu => qu.Id == questionId);
        if (question == null)
        {
            return ServiceResult<bool>.Fail(404, "Question not found.");
        }

        if (quiz.Status == QuizStatus.Published && quiz.Questions.Count <= 1)
        {
            return ServiceResult<bool>.Fail(400, "A published quiz must keep at least 1 question.");
        }

        string text = question.Text;
        _context.Questions.Remove(question);
        await _context.SaveChangesAsync();

        var actor = actorUserId.HasValue
            ? await _context.Users.FirstOrDefaultAsync(u => u.Id == actorUserId.Value)
            : null;
        await _activityService.LogAsync(actor, "Deleted Question", $"{quiz.Title}: {text}");

        return ServiceResult<bool>.Ok(true, "Question deleted.");
    }

    private static string? ValidateQuestionDto(SaveQuestionDto dto)
    {
        if (dto.Options.Count < 2)
        {
            return "Provide at least 2 non-empty options.";
        }

        int correctCount = dto.Options.Count(o => o.IsCorrect);
        if (correctCount != 1)
        {
            return "Select exactly 1 correct answer.";
        }

        return null;
    }

    private static QuizDetailDto MapToDetailDto(Quiz q) => new()
    {
        Id = q.Id,
        CreatedByLecturerId = q.CreatedByLecturerId,
        Title = q.Title,
        Description = q.Description,
        DurationMinutes = q.DurationMinutes,
        AvailableFrom = q.AvailableFrom,
        AvailableUntil = q.AvailableUntil,
        Status = q.Status,
        Department = q.Department,
        AcademicYear = q.AcademicYear,
        Semester = q.Semester,
        QuestionCount = q.Questions.Count,
        TotalMarks = q.Questions.Sum(qu => qu.Marks),
        Questions = q.Questions.Select(MapQuestionToDto).ToList()
    };

    private static QuestionDetailDto MapQuestionToDto(Question qu) => new()
    {
        Id = qu.Id,
        Text = qu.Text,
        Marks = qu.Marks,
        Options = qu.Options.Select(o => new OptionDetailDto
        {
            Id = o.Id,
            Text = o.Text,
            IsCorrect = o.IsCorrect
        }).ToList()
    };

    private static StudentQuizDto MapToStudentDto(Quiz q, bool alreadyCompleted) => new()
    {
        Id = q.Id,
        Title = q.Title,
        Description = q.Description,
        DurationMinutes = q.DurationMinutes,
        AvailableFrom = q.AvailableFrom,
        AvailableUntil = q.AvailableUntil,
        Department = q.Department,
        AcademicYear = q.AcademicYear,
        Semester = q.Semester,
        QuestionCount = q.Questions.Count,
        TotalMarks = q.Questions.Sum(qu => qu.Marks),
        AlreadyCompleted = alreadyCompleted,
        Questions = q.Questions.Select(qu => new StudentQuestionDto
        {
            Id = qu.Id,
            Text = qu.Text,
            Marks = qu.Marks,
            Options = qu.Options.Select(o => new StudentOptionDto
            {
                Id = o.Id,
                Text = o.Text
            }).ToList()
        }).ToList()
    };
}
