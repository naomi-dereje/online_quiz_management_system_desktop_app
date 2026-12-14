using QuizMaster.BusinessApi.DTOs;
using QuizMaster.Data.Entities;

namespace QuizMaster.BusinessApi.Services;

public interface IUserService
{
    Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterDto dto);
    Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto);
    Task<List<UserDto>> GetUsersAsync(Role? role = null);
    Task<ServiceResult<UserDto>> ApproveStudentAsync(int studentId, ApproveStudentDto dto);
    Task<ServiceResult<UserDto>> RejectStudentAsync(int studentId, RejectStudentDto dto);
}
