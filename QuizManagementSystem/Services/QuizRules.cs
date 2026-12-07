using System;
using System.Linq;
using QuizMaster.Models;

namespace QuizMaster.Services
{
    public static class QuizRules
    {
        public const int PassPercent = 50;
        public const int MaxAttempts = 1;

        public static bool IsOpen(Quiz q)
        {
            return q.Status == QuizStatus.Published && q.Questions.Count > 0
                && q.AvailableFrom.Date <= DateTime.Today && q.AvailableUntil.Date >= DateTime.Today;
        }

        public static int AttemptCount(int studentId, int quizId)
        {
            return DataStore.Attempts.Count(a => a.StudentId == studentId
                && a.QuizId == quizId && a.SubmittedAt != null);
        }

        public static int TotalMarks(Quiz q) { return q.Questions.Sum(x => x.Marks); }
        public static bool Passed(double percentage) { return percentage >= PassPercent; }

        public static bool MatchesStudentGroup(User student, Quiz quiz)
        {
            if (student == null || quiz == null) return false;
            if (student.Role != Role.Student || student.ApprovalStatus != ApprovalStatus.Approved) return false;
            if (string.IsNullOrWhiteSpace(student.Department) || student.AcademicYear < 1 || student.Semester < 1) return false;
            return string.Equals(student.Department, quiz.Department, StringComparison.OrdinalIgnoreCase)
                && student.AcademicYear == quiz.AcademicYear
                && student.Semester == quiz.Semester;
        }

        public static bool CanAccessQuiz(User student, Quiz quiz, out string reason)
        {
            if (student == null || student.Role != Role.Student)
            {
                reason = "Only approved students can take exams.";
                return false;
            }
            if (student.ApprovalStatus == ApprovalStatus.Pending)
            {
                reason = "Your account is pending Department Head approval.";
                return false;
            }
            if (student.ApprovalStatus == ApprovalStatus.Rejected)
            {
                reason = "Your registration was rejected. Contact the Department Head.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(student.Department) || student.AcademicYear < 1 || student.Semester < 1)
            {
                reason = "Your department, academic year, and semester have not been assigned yet.";
                return false;
            }
            if (quiz == null)
            {
                reason = "Quiz not found.";
                return false;
            }
            if (!MatchesStudentGroup(student, quiz))
            {
                reason = "This exam is restricted to " + quiz.Department
                    + " (Year " + quiz.AcademicYear + ", Sem " + quiz.Semester + ").";
                return false;
            }
            if (!IsOpen(quiz))
            {
                reason = "This quiz is not open.";
                return false;
            }
            if (AttemptCount(student.Id, quiz.Id) >= MaxAttempts)
            {
                reason = "You have already taken this quiz.";
                return false;
            }
            reason = "";
            return true;
        }

        public static void Grade(Attempt a, Quiz q)
        {
            int score = 0;
            foreach (Question qu in q.Questions)
            {
                int chosenId;
                if (a.Answers.TryGetValue(qu.Id, out chosenId))
                {
                    Option o = qu.Options.FirstOrDefault(x => x.Id == chosenId);
                    if (o != null && o.IsCorrect) score += qu.Marks;
                }
            }
            int total = TotalMarks(q);
            a.Score = score;
            a.Percentage = total == 0 ? 0 : Math.Round(score * 100.0 / total, 1);
            a.SubmittedAt = DateTime.Now;
        }
    }
}