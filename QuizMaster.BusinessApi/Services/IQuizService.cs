using QuizMaster.BusinessApi.DTOs;

namespace QuizMaster.BusinessApi.Services;

public interface IQuizService
{
    Task<List<QuizDetailDto>> GetAllQuizzesAsync();
    Task<ServiceResult<QuizDetailDto>> GetQuizByIdAsync(int quizId);
    Task<ServiceResult<List<StudentQuizDto>>> GetAvailableQuizzesForStudentAsync(int studentId);
    Task<ServiceResult<StudentQuizDto>> GetQuizForStudentAsync(int quizId, int studentId);
    Task<ServiceResult<QuizDetailDto>> CreateQuizAsync(SaveQuizDto dto);
    Task<ServiceResult<QuizDetailDto>> UpdateQuizAsync(int quizId, SaveQuizDto dto);
    Task<ServiceResult<bool>> DeleteQuizAsync(int quizId, int? actorUserId);
    Task<ServiceResult<QuestionDetailDto>> AddQuestionAsync(int quizId, SaveQuestionDto dto);
    Task<ServiceResult<QuestionDetailDto>> UpdateQuestionAsync(int quizId, int questionId, SaveQuestionDto dto);
    Task<ServiceResult<bool>> DeleteQuestionAsync(int quizId, int questionId, int? actorUserId);
}
