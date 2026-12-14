using System;
using System.Collections.Generic;

namespace QuizMaster.Models
{
    public class RegisterRequest
    {
        public string SchoolId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class LoginRequest
    {
        public string Identifier { get; set; }
        public string Password { get; set; }
        public Role Role { get; set; }
    }

    public class AuthResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public User User { get; set; }
    }

    public class ApproveStudentRequest
    {
        public string Department { get; set; }
        public int AcademicYear { get; set; }
        public int Semester { get; set; }
        public int? ActorUserId { get; set; }
    }

    public class RejectStudentRequest
    {
        public int? ActorUserId { get; set; }
    }

    public class SaveQuizRequest
    {
        public int CreatedByLecturerId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int DurationMinutes { get; set; }
        public DateTime AvailableFrom { get; set; }
        public DateTime AvailableUntil { get; set; }
        public QuizStatus Status { get; set; }
        public string Department { get; set; }
        public int AcademicYear { get; set; }
        public int Semester { get; set; }
    }

    public class SaveOptionRequest
    {
        public string Text { get; set; }
        public bool IsCorrect { get; set; }
    }

    public class SaveQuestionRequest
    {
        public string Text { get; set; }
        public int Marks { get; set; }
        public List<SaveOptionRequest> Options { get; set; } = new List<SaveOptionRequest>();
        public int? ActorUserId { get; set; }
    }

    public class StudentOptionDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
    }

    public class StudentQuestionDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public int Marks { get; set; }
        public List<StudentOptionDto> Options { get; set; } = new List<StudentOptionDto>();
    }

    public class StudentQuizDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int DurationMinutes { get; set; }
        public DateTime AvailableFrom { get; set; }
        public DateTime AvailableUntil { get; set; }
        public string Department { get; set; }
        public int AcademicYear { get; set; }
        public int Semester { get; set; }
        public int QuestionCount { get; set; }
        public int TotalMarks { get; set; }
        public bool AlreadyCompleted { get; set; }
        public List<StudentQuestionDto> Questions { get; set; } = new List<StudentQuestionDto>();
    }

    public class SubmitAnswerRequest
    {
        public int QuestionId { get; set; }
        public int SelectedOptionId { get; set; }
    }

    public class SubmitAttemptRequest
    {
        public int StudentId { get; set; }
        public int QuizId { get; set; }
        public DateTime StartedAt { get; set; }
        public List<SubmitAnswerRequest> Answers { get; set; } = new List<SubmitAnswerRequest>();
    }

    public class AttemptDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentSchoolId { get; set; }
        public int QuizId { get; set; }
        public string QuizTitle { get; set; }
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
        public string QuestionText { get; set; }
        public int Marks { get; set; }
        public string SelectedOptionText { get; set; }
        public string CorrectOptionText { get; set; }
        public bool IsCorrect { get; set; }
    }

    public class AttemptReviewDto
    {
        public AttemptDto Attempt { get; set; }
        public List<AnswerReviewItemDto> Answers { get; set; } = new List<AnswerReviewItemDto>();
    }
}
