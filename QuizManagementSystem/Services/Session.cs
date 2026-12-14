using QuizMaster.Models;

namespace QuizMaster.Services
{
    public static class Session
    {
        public static User CurrentUser { get; set; }
        public static ApiClient Api { get; } = new ApiClient();
    }
}