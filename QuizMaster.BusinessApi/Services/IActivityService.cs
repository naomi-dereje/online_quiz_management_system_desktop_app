using QuizMaster.BusinessApi.DTOs;
using QuizMaster.Data.Entities;

namespace QuizMaster.BusinessApi.Services;

public interface IActivityService
{
    Task LogAsync(User? actor, string action, string details);
    Task<List<ActivityLogDto>> GetActivitiesAsync();
}
