using Microsoft.AspNetCore.Mvc;
using QuizMaster.BusinessApi.DTOs;
using QuizMaster.BusinessApi.Services;
using QuizMaster.Data.Entities;

namespace QuizMaster.BusinessApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto dto)
    {
        var result = await _userService.RegisterAsync(dto);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new AuthResponseDto
            {
                Success = false,
                Message = result.Message
            });
        }

        return StatusCode(result.StatusCode, result.Data);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
    {
        var result = await _userService.LoginAsync(dto);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new AuthResponseDto
            {
                Success = false,
                Message = result.Message
            });
        }

        return Ok(result.Data);
    }

    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetUsers([FromQuery] Role? role)
    {
        var users = await _userService.GetUsersAsync(role);
        return Ok(users);
    }

    [HttpPost("{id:int}/approve")]
    public async Task<ActionResult<UserDto>> ApproveStudent(int id, [FromBody] ApproveStudentDto dto)
    {
        var result = await _userService.ApproveStudentAsync(id, dto);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.Message });
        }

        return Ok(result.Data);
    }

    [HttpPost("{id:int}/reject")]
    public async Task<ActionResult<UserDto>> RejectStudent(int id, [FromBody] RejectStudentDto dto)
    {
        var result = await _userService.RejectStudentAsync(id, dto);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.Message });
        }

        return Ok(result.Data);
    }
}
