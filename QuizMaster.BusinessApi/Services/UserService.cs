using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuizMaster.BusinessApi.DTOs;
using QuizMaster.Data.Context;
using QuizMaster.Data.Entities;

namespace QuizMaster.BusinessApi.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IActivityService _activityService;

    public UserService(
        AppDbContext context,
        IPasswordHasher<User> passwordHasher,
        IActivityService activityService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _activityService = activityService;
    }

    public async Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterDto dto)
    {
        string schoolId = dto.SchoolId.Trim();
        string email = dto.Email.Trim();
        string fullName = dto.FullName.Trim();

        bool idTaken = await _context.Users.AnyAsync(u => u.SchoolId.ToLower() == schoolId.ToLower());
        if (idTaken)
        {
            return ServiceResult<AuthResponseDto>.Fail(409, "Student ID already registered.");
        }

        bool emailTaken = await _context.Users.AnyAsync(u => u.Email.ToLower() == email.ToLower());
        if (emailTaken)
        {
            return ServiceResult<AuthResponseDto>.Fail(409, "Email already registered.");
        }

        var student = new User
        {
            SchoolId = schoolId,
            FullName = fullName,
            Email = email,
            Role = Role.Student,
            IsActive = true,
            Department = string.Empty,
            AcademicYear = 0,
            Semester = 0,
            ApprovalStatus = ApprovalStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
        student.PasswordHash = _passwordHasher.HashPassword(student, dto.Password);

        _context.Users.Add(student);
        await _context.SaveChangesAsync();

        await _activityService.LogAsync(student, "Registered Student", $"{schoolId} (Pending approval)");

        var response = new AuthResponseDto
        {
            Success = true,
            Message = "Account created. Your registration is pending Department Head approval before you can take exams.",
            User = MapToDto(student)
        };
        return ServiceResult<AuthResponseDto>.Created(response, response.Message);
    }

    public async Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto)
    {
        string identifier = dto.Identifier.Trim().ToLower();

        User? user = await _context.Users.FirstOrDefaultAsync(u =>
            (u.SchoolId.ToLower() == identifier || u.Email.ToLower() == identifier)
            && u.IsActive
            && u.Role == dto.Role);

        if (user == null)
        {
            return ServiceResult<AuthResponseDto>.Fail(401, "Wrong ID or password. Please try again.");
        }

        var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (verifyResult == PasswordVerificationResult.Failed)
        {
            return ServiceResult<AuthResponseDto>.Fail(401, "Wrong ID or password. Please try again.");
        }

        var response = new AuthResponseDto
        {
            Success = true,
            Message = "Authenticated",
            User = MapToDto(user)
        };
        return ServiceResult<AuthResponseDto>.Ok(response);
    }

    public async Task<List<UserDto>> GetUsersAsync(Role? role = null)
    {
        var query = _context.Users.AsQueryable();
        if (role.HasValue)
        {
            query = query.Where(u => u.Role == role.Value);
        }

        return await query
            .OrderBy(u => u.FullName)
            .Select(u => MapToDto(u))
            .ToListAsync();
    }

    public async Task<ServiceResult<UserDto>> ApproveStudentAsync(int studentId, ApproveStudentDto dto)
    {
        User? student = await _context.Users.FirstOrDefaultAsync(u => u.Id == studentId && u.Role == Role.Student);
        if (student == null)
        {
            return ServiceResult<UserDto>.Fail(404, "Student not found.");
        }

        student.Department = dto.Department.Trim();
        student.AcademicYear = dto.AcademicYear;
        student.Semester = dto.Semester;
        student.ApprovalStatus = ApprovalStatus.Approved;

        await _context.SaveChangesAsync();

        User? actor = dto.ActorUserId.HasValue
            ? await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.ActorUserId.Value)
            : null;
        await _activityService.LogAsync(actor, "Approved Student",
            $"{student.FullName} -> {student.Department} (Y{student.AcademicYear} S{student.Semester})");

        return ServiceResult<UserDto>.Ok(MapToDto(student), "Student approved and group assigned.");
    }

    public async Task<ServiceResult<UserDto>> RejectStudentAsync(int studentId, RejectStudentDto dto)
    {
        User? student = await _context.Users.FirstOrDefaultAsync(u => u.Id == studentId && u.Role == Role.Student);
        if (student == null)
        {
            return ServiceResult<UserDto>.Fail(404, "Student not found.");
        }

        student.ApprovalStatus = ApprovalStatus.Rejected;
        await _context.SaveChangesAsync();

        User? actor = dto.ActorUserId.HasValue
            ? await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.ActorUserId.Value)
            : null;
        await _activityService.LogAsync(actor, "Rejected Student", $"{student.FullName} ({student.SchoolId})");

        return ServiceResult<UserDto>.Ok(MapToDto(student), "Student rejected.");
    }

    private static UserDto MapToDto(User u) => new()
    {
        Id = u.Id,
        SchoolId = u.SchoolId,
        FullName = u.FullName,
        Email = u.Email,
        Role = u.Role,
        IsActive = u.IsActive,
        Department = u.Department,
        AcademicYear = u.AcademicYear,
        Semester = u.Semester,
        ApprovalStatus = u.ApprovalStatus
    };
}
