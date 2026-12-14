using QuizMaster.BusinessApi.DTOs;

namespace QuizMaster.BusinessApi.Services;

public interface IAttemptService
{
    Task<ServiceResult<AttemptDto>> SubmitAttemptAsync(SubmitAttemptDto dto);
    Task<List<AttemptDto>> GetAttemptsAsync(int? quizId = null, int? studentId = null);
    Task<ServiceResult<AttemptReviewDto>> GetAttemptReviewAsync(int attemptId);
}
