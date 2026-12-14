using Microsoft.AspNetCore.Mvc;
using QuizMaster.BusinessApi.DTOs;
using QuizMaster.BusinessApi.Services;

namespace QuizMaster.BusinessApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivitiesController : ControllerBase
{
    private readonly IActivityService _activityService;

    public ActivitiesController(IActivityService activityService)
    {
        _activityService = activityService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ActivityLogDto>>> GetAll()
    {
        return Ok(await _activityService.GetActivitiesAsync());
    }
}
