using Microsoft.AspNetCore.Mvc;
using QuizMaster.BusinessApi.DTOs;
using QuizMaster.BusinessApi.Services;

namespace QuizMaster.BusinessApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttemptsController : ControllerBase
{
    private readonly IAttemptService _attemptService;

    public AttemptsController(IAttemptService attemptService)
    {
        _attemptService = attemptService;
    }

    [HttpPost]
    public async Task<ActionResult<AttemptDto>> Submit([FromBody] SubmitAttemptDto dto)
    {
        var result = await _attemptService.SubmitAttemptAsync(dto);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.Message });
        }

        return StatusCode(result.StatusCode, result.Data);
    }

    [HttpGet]
    public async Task<ActionResult<List<AttemptDto>>> GetAttempts(
        [FromQuery] int? quizId,
        [FromQuery] int? studentId)
    {
        return Ok(await _attemptService.GetAttemptsAsync(quizId, studentId));
    }

    [HttpGet("{id:int}/review")]
    public async Task<ActionResult<AttemptReviewDto>> GetReview(int id)
    {
        var result = await _attemptService.GetAttemptReviewAsync(id);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.Message });
        }

        return Ok(result.Data);
    }
}
