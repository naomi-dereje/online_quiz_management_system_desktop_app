using Microsoft.EntityFrameworkCore;
using QuizMaster.BusinessApi.DTOs;
using QuizMaster.Data.Context;
using QuizMaster.Data.Entities;

namespace QuizMaster.BusinessApi.Services;

public class ActivityService : IActivityService
{
    private readonly AppDbContext _context;

    public ActivityService(AppDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(User? actor, string action, string details)
    {
        var log = new ActivityLog
        {
            Timestamp = DateTime.UtcNow,
            UserId = actor?.Id,
            ActorName = actor == null ? "System" : actor.FullName,
            ActorRole = actor == null ? "System" : actor.Role.ToString(),
            Action = action,
            Details = details
        };

        _context.ActivityLogs.Add(log);
        await _context.SaveChangesAsync();
    }

    public async Task<List<ActivityLogDto>> GetActivitiesAsync()
    {
        return await _context.ActivityLogs
            .OrderByDescending(x => x.Timestamp)
            .ThenByDescending(x => x.Id)
            .Select(x => new ActivityLogDto
            {
                Id = x.Id,
                Timestamp = x.Timestamp,
                UserId = x.UserId,
                ActorName = x.ActorName,
                ActorRole = x.ActorRole,
                Action = x.Action,
                Details = x.Details
            })
            .ToListAsync();
    }
}
