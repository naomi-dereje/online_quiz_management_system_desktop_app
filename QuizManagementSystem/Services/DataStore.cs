using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using QuizMaster.Models;

namespace QuizMaster.Services
{
    public static class DataStore
    {
        public static readonly string[] Departments =
        {
            "Software Engineering",
            "Computer Science",
            "Information Systems"
        };

        public static List<User> Users { get; } = new List<User>();
        public static List<Quiz> Quizzes { get; } = new List<Quiz>();
        public static List<Attempt> Attempts { get; } = new List<Attempt>();
        public static List<ActivityLog> Activities { get; } = new List<ActivityLog>();

        public static void LogActivity(User actor, string action, string details)
        {
            int nextId = Activities.Count == 0 ? 1 : Activities[Activities.Count - 1].Id + 1;
            Activities.Add(new ActivityLog
            {
                Id = nextId,
                Timestamp = DateTime.Now,
                UserId = actor == null ? 0 : actor.Id,
                ActorName = actor == null ? "System" : actor.FullName,
                ActorRole = actor == null ? "System" : actor.Role.ToString(),
                Action = action,
                Details = details
            });
        }

        public static string Hash(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(bytes).Replace("-", "");
            }
        }

        public static void Seed()
        {
            if (Users.Count > 0) return;

            Users.Add(new User
            {
                Id = 1,
                SchoolId = "L-0021",
                FullName = "Binyam T.",
                Email = "binyam@example.com",
                PasswordHash = Hash("lecturer123"),
                Role = Role.Lecturer
            });
            Users.Add(new User
            {
                Id = 2,
                SchoolId = "1601547",
                FullName = "Naomi Dereje",
                Email = "naomi@example.com",
                PasswordHash = Hash("student123"),
                Role = Role.Student,
                Department = "Software Engineering",
                AcademicYear = 2,
                Semester = 1,
                ApprovalStatus = ApprovalStatus.Approved
            });
            Users.Add(new User
            {
                Id = 3,
                SchoolId = "ADMIN",
                FullName = "Administrator",
                Email = "admin@example.com",
                PasswordHash = Hash("admin123"),
                Role = Role.Admin
            });
            Users.Add(new User
            {
                Id = 4,
                SchoolId = "1602001",
                FullName = "Dawit Mekonnen",
                Email = "dawit@example.com",
                PasswordHash = Hash("student123"),
                Role = Role.Student,
                Department = "",
                AcademicYear = 0,
                Semester = 0,
                ApprovalStatus = ApprovalStatus.Pending
            });

            var q = new Quiz
            {
                Id = 1,
                CreatedByLecturerId = 1,
                Title = "Database Fundamentals",
                DurationMinutes = 45,
                AvailableFrom = DateTime.Today.AddDays(-1),
                AvailableUntil = DateTime.Today.AddDays(14),
                Status = QuizStatus.Published,
                Department = "Software Engineering",
                AcademicYear = 2,
                Semester = 1
            };
            q.Questions.Add(new Question
            {
                Id = 1,
                Text = "Which keyword creates a database in SQL?",
                Marks = 2,
                Options =
                {
                    new Option { Id = 1, Text = "CREATE", IsCorrect = true },
                    new Option { Id = 2, Text = "NEW" },
                    new Option { Id = 3, Text = "MAKE" },
                    new Option { Id = 4, Text = "BUILD" }
                }
            });
            Quizzes.Add(q);
            Quizzes.Add(new Quiz
            {
                Id = 2,
                CreatedByLecturerId = 1,
                Title = "Web Development",
                DurationMinutes = 60,
                AvailableFrom = DateTime.Today,
                AvailableUntil = DateTime.Today.AddDays(30),
                Status = QuizStatus.Draft,
                Department = "Software Engineering",
                AcademicYear = 2,
                Semester = 1
            });
            Quizzes.Add(new Quiz
            {
                Id = 3,
                CreatedByLecturerId = 1,
                Title = "Introduction to Programming",
                DurationMinutes = 30,
                AvailableFrom = DateTime.Today.AddDays(-30),
                AvailableUntil = DateTime.Today.AddDays(-5),
                Status = QuizStatus.Published,
                Department = "Computer Science",
                AcademicYear = 1,
                Semester = 1
            });

            var lecturer = Users[0];
            LogActivity(lecturer, "Published Quiz", "Database Fundamentals");
            LogActivity(lecturer, "Created Quiz", "Web Development (Draft)");
            LogActivity(lecturer, "Published Quiz", "Introduction to Programming");
        }
    }
}