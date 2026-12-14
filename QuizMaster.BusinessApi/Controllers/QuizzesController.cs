using Microsoft.AspNetCore.Mvc;
using QuizMaster.BusinessApi.DTOs;
using QuizMaster.BusinessApi.Services;

namespace QuizMaster.BusinessApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuizzesController : ControllerBase
{
    private readonly IQuizService _quizService;

    public QuizzesController(IQuizService quizService)
    {
        _quizService = quizService;
    }

    [HttpGet]
    public async Task<ActionResult<List<QuizDetailDto>>> GetAll()
    {
        return Ok(await _quizService.GetAllQuizzesAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<QuizDetailDto>> GetById(int id)
    {
        var result = await _quizService.GetQuizByIdAsync(id);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.Message });
        }

        return Ok(result.Data);
    }

    [HttpGet("available")]
    public async Task<ActionResult<List<StudentQuizDto>>> GetAvailableForStudent([FromQuery] int studentId)
    {
        var result = await _quizService.GetAvailableQuizzesForStudentAsync(studentId);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.Message });
        }

        return Ok(result.Data);
    }

    [HttpGet("{id:int}/take")]
    public async Task<ActionResult<StudentQuizDto>> GetForStudent(int id, [FromQuery] int studentId)
    {
        var result = await _quizService.GetQuizForStudentAsync(id, studentId);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.Message });
        }

        return Ok(result.Data);
    }

    [HttpPost]
    public async Task<ActionResult<QuizDetailDto>> Create([FromBody] SaveQuizDto dto)
    {
        var result = await _quizService.CreateQuizAsync(dto);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.Message });
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<QuizDetailDto>> Update(int id, [FromBody] SaveQuizDto dto)
    {
        var result = await _quizService.UpdateQuizAsync(id, dto);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.Message });
        }

        return Ok(result.Data);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, [FromQuery] int? actorUserId)
    {
        var result = await _quizService.DeleteQuizAsync(id, actorUserId);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.Message });
        }

        return NoContent();
    }

    [HttpPost("{quizId:int}/questions")]
    public async Task<ActionResult<QuestionDetailDto>> AddQuestion(int quizId, [FromBody] SaveQuestionDto dto)
    {
        var result = await _quizService.AddQuestionAsync(quizId, dto);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.Message });
        }

        return StatusCode(result.StatusCode, result.Data);
    }

    [HttpPut("{quizId:int}/questions/{questionId:int}")]
    public async Task<ActionResult<QuestionDetailDto>> UpdateQuestion(
        int quizId,
        int questionId,
        [FromBody] SaveQuestionDto dto)
    {
        var result = await _quizService.UpdateQuestionAsync(quizId, questionId, dto);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.Message });
        }

        return Ok(result.Data);
    }

    [HttpDelete("{quizId:int}/questions/{questionId:int}")]
    public async Task<IActionResult> DeleteQuestion(int quizId, int questionId, [FromQuery] int? actorUserId)
    {
        var result = await _quizService.DeleteQuestionAsync(quizId, questionId, actorUserId);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.Message });
        }

        return NoContent();
    }
}
