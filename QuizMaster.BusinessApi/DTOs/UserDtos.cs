using System.ComponentModel.DataAnnotations;
using QuizMaster.Data.Entities;

namespace QuizMaster.BusinessApi.DTOs;

public class RegisterDto
{
    [Required, StringLength(50, MinimumLength = 2)]
    public string SchoolId { get; set; } = string.Empty;

    [Required, StringLength(120, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;
}

public class LoginDto
{
    [Required, MaxLength(150)]
    public string Identifier { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    [Required]
    public Role Role { get; set; }
}

public class UserDto
{
    public int Id { get; set; }
    public string SchoolId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Role Role { get; set; }
    public bool IsActive { get; set; }
    public string Department { get; set; } = string.Empty;
    public int AcademicYear { get; set; }
    public int Semester { get; set; }
    public ApprovalStatus ApprovalStatus { get; set; }
}

public class AuthResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public UserDto? User { get; set; }
}

public class ApproveStudentDto
{
    [Required, MaxLength(100)]
    public string Department { get; set; } = string.Empty;

    [Range(1, 6)]
    public int AcademicYear { get; set; }

    [Range(1, 3)]
    public int Semester { get; set; }

    public int? ActorUserId { get; set; }
}

public class RejectStudentDto
{
    public int? ActorUserId { get; set; }
}
