using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuizMaster.Data.Context;
using QuizMaster.Data.Entities;

namespace QuizMaster.BusinessApi.Services;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        if (await context.Users.AnyAsync())
        {
            return;
        }

        var lecturer = new User
        {
            SchoolId = "L-0021",
            FullName = "Binyam T.",
            Email = "binyam@example.com",
            Role = Role.Lecturer,
            ApprovalStatus = ApprovalStatus.Approved
        };
        lecturer.PasswordHash = passwordHasher.HashPassword(lecturer, "lecturer123");

        var student1 = new User
        {
            SchoolId = "1601547",
            FullName = "Naomi Dereje",
            Email = "naomi@example.com",
            Role = Role.Student,
            Department = "Software Engineering",
            AcademicYear = 2,
            Semester = 1,
            ApprovalStatus = ApprovalStatus.Approved
        };
        student1.PasswordHash = passwordHasher.HashPassword(student1, "student123");

        var admin = new User
        {
            SchoolId = "ADMIN",
            FullName = "Administrator",
            Email = "admin@example.com",
            Role = Role.Admin,
            ApprovalStatus = ApprovalStatus.Approved
        };
        admin.PasswordHash = passwordHasher.HashPassword(admin, "admin123");

        var student2 = new User
        {
            SchoolId = "1602001",
            FullName = "Dawit Mekonnen",
            Email = "dawit@example.com",
            Role = Role.Student,
            Department = string.Empty,
            AcademicYear = 0,
            Semester = 0,
            ApprovalStatus = ApprovalStatus.Pending
        };
        student2.PasswordHash = passwordHasher.HashPassword(student2, "student123");

        context.Users.AddRange(lecturer, student1, admin, student2);
        await context.SaveChangesAsync();

        var quiz1 = new Quiz
        {
            CreatedByLecturerId = lecturer.Id,
            Title = "Database Fundamentals",
            DurationMinutes = 45,
            AvailableFrom = DateTime.Today.AddDays(-1),
            AvailableUntil = DateTime.Today.AddDays(14),
            Status = QuizStatus.Published,
            Department = "Software Engineering",
            AcademicYear = 2,
            Semester = 1,
            Questions = new List<Question>
            {
                new()
                {
                    Text = "Which keyword creates a database in SQL?",
                    Marks = 2,
                    Options = new List<Option>
                    {
                        new() { Text = "CREATE", IsCorrect = true },
                        new() { Text = "NEW", IsCorrect = false },
                        new() { Text = "MAKE", IsCorrect = false },
                        new() { Text = "BUILD", IsCorrect = false }
                    }
                }
            }
        };

        var quiz2 = new Quiz
        {
            CreatedByLecturerId = lecturer.Id,
            Title = "Web Development",
            DurationMinutes = 60,
            AvailableFrom = DateTime.Today,
            AvailableUntil = DateTime.Today.AddDays(30),
            Status = QuizStatus.Draft,
            Department = "Software Engineering",
            AcademicYear = 2,
            Semester = 1
        };

        var quiz3 = new Quiz
        {
            CreatedByLecturerId = lecturer.Id,
            Title = "Introduction to Programming",
            DurationMinutes = 30,
            AvailableFrom = DateTime.Today.AddDays(-30),
            AvailableUntil = DateTime.Today.AddDays(-5),
            Status = QuizStatus.Published,
            Department = "Computer Science",
            AcademicYear = 1,
            Semester = 1
        };

        context.Quizzes.AddRange(quiz1, quiz2, quiz3);
        await context.SaveChangesAsync();

        context.ActivityLogs.AddRange(
            new ActivityLog
            {
                UserId = lecturer.Id,
                ActorName = lecturer.FullName,
                ActorRole = lecturer.Role.ToString(),
                Action = "Published Quiz",
                Details = "Database Fundamentals"
            },
            new ActivityLog
            {
                UserId = lecturer.Id,
                ActorName = lecturer.FullName,
                ActorRole = lecturer.Role.ToString(),
                Action = "Created Quiz",
                Details = "Web Development (Draft)"
            },
            new ActivityLog
            {
                UserId = lecturer.Id,
                ActorName = lecturer.FullName,
                ActorRole = lecturer.Role.ToString(),
                Action = "Published Quiz",
                Details = "Introduction to Programming"
            }
        );

        await context.SaveChangesAsync();
    }
}
