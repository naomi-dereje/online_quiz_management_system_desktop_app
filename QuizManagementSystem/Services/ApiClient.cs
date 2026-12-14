using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using QuizMaster.Models;

namespace QuizMaster.Services
{
    public class ApiException : Exception
    {
        public int StatusCode { get; }

        public ApiException(int statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }
    }

    public class ApiClient
    {
        private readonly HttpClient _httpClient;

        public ApiClient()
        {
            string baseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                baseUrl = "https://localhost:7053/";
            }
            if (!baseUrl.EndsWith("/"))
            {
                baseUrl += "/";
            }

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(15)
            };
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            return await SendAsync<AuthResponse>(HttpMethod.Post, "api/users/register", request);
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            return await SendAsync<AuthResponse>(HttpMethod.Post, "api/users/login", request);
        }

        public async Task<List<User>> GetUsersAsync(Role? role = null)
        {
            string url = role.HasValue ? "api/users?role=" + role.Value : "api/users";
            return await SendAsync<List<User>>(HttpMethod.Get, url, null);
        }

        public async Task<User> ApproveStudentAsync(int studentId, ApproveStudentRequest request)
        {
            return await SendAsync<User>(HttpMethod.Post, "api/users/" + studentId + "/approve", request);
        }

        public async Task<User> RejectStudentAsync(int studentId, RejectStudentRequest request)
        {
            return await SendAsync<User>(HttpMethod.Post, "api/users/" + studentId + "/reject", request);
        }

        public async Task<List<Quiz>> GetQuizzesAsync()
        {
            return await SendAsync<List<Quiz>>(HttpMethod.Get, "api/quizzes", null);
        }

        public async Task<List<StudentQuizDto>> GetAvailableQuizzesAsync(int studentId)
        {
            return await SendAsync<List<StudentQuizDto>>(HttpMethod.Get, "api/quizzes/available?studentId=" + studentId, null);
        }

        public async Task<StudentQuizDto> GetQuizForStudentAsync(int quizId, int studentId)
        {
            return await SendAsync<StudentQuizDto>(HttpMethod.Get, "api/quizzes/" + quizId + "/take?studentId=" + studentId, null);
        }

        public async Task<Quiz> CreateQuizAsync(SaveQuizRequest request)
        {
            return await SendAsync<Quiz>(HttpMethod.Post, "api/quizzes", request);
        }

        public async Task<Quiz> UpdateQuizAsync(int quizId, SaveQuizRequest request)
        {
            return await SendAsync<Quiz>(HttpMethod.Put, "api/quizzes/" + quizId, request);
        }

        public async Task DeleteQuizAsync(int quizId, int? actorUserId)
        {
            string url = "api/quizzes/" + quizId + (actorUserId.HasValue ? "?actorUserId=" + actorUserId.Value : "");
            await SendNoContentAsync(HttpMethod.Delete, url);
        }

        public async Task<Question> AddQuestionAsync(int quizId, SaveQuestionRequest request)
        {
            return await SendAsync<Question>(HttpMethod.Post, "api/quizzes/" + quizId + "/questions", request);
        }

        public async Task<Question> UpdateQuestionAsync(int quizId, int questionId, SaveQuestionRequest request)
        {
            return await SendAsync<Question>(HttpMethod.Put, "api/quizzes/" + quizId + "/questions/" + questionId, request);
        }

        public async Task DeleteQuestionAsync(int quizId, int questionId, int? actorUserId)
        {
            string url = "api/quizzes/" + quizId + "/questions/" + questionId
                + (actorUserId.HasValue ? "?actorUserId=" + actorUserId.Value : "");
            await SendNoContentAsync(HttpMethod.Delete, url);
        }

        public async Task<AttemptDto> SubmitAttemptAsync(SubmitAttemptRequest request)
        {
            return await SendAsync<AttemptDto>(HttpMethod.Post, "api/attempts", request);
        }

        public async Task<List<AttemptDto>> GetAttemptsAsync(int? quizId = null, int? studentId = null)
        {
            var query = new List<string>();
            if (quizId.HasValue) query.Add("quizId=" + quizId.Value);
            if (studentId.HasValue) query.Add("studentId=" + studentId.Value);
            string url = query.Count == 0 ? "api/attempts" : "api/attempts?" + string.Join("&", query);
            return await SendAsync<List<AttemptDto>>(HttpMethod.Get, url, null);
        }

        public async Task<AttemptReviewDto> GetAttemptReviewAsync(int attemptId)
        {
            return await SendAsync<AttemptReviewDto>(HttpMethod.Get, "api/attempts/" + attemptId + "/review", null);
        }

        public async Task<List<ActivityLog>> GetActivitiesAsync()
        {
            return await SendAsync<List<ActivityLog>>(HttpMethod.Get, "api/activities", null);
        }

        private async Task<T> SendAsync<T>(HttpMethod method, string relativeUrl, object body)
        {
            using (var request = new HttpRequestMessage(method, relativeUrl))
            {
                if (body != null)
                {
                    string json = JsonConvert.SerializeObject(body);
                    request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                }

                HttpResponseMessage response;
                try
                {
                    response = await _httpClient.SendAsync(request);
                }
                catch (HttpRequestException ex)
                {
                    throw new ApiException(0, "Cannot connect to the API server. Make sure QuizMaster.BusinessApi is running. (" + ex.Message + ")");
                }
                catch (TaskCanceledException)
                {
                    throw new ApiException(0, "The request to the API server timed out.");
                }

                using (response)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new ApiException((int)response.StatusCode, ExtractErrorMessage(content, response.ReasonPhrase));
                    }

                    return JsonConvert.DeserializeObject<T>(content);
                }
            }
        }

        private async Task SendNoContentAsync(HttpMethod method, string relativeUrl)
        {
            using (var request = new HttpRequestMessage(method, relativeUrl))
            {
                HttpResponseMessage response;
                try
                {
                    response = await _httpClient.SendAsync(request);
                }
                catch (HttpRequestException ex)
                {
                    throw new ApiException(0, "Cannot connect to the API server. Make sure QuizMaster.BusinessApi is running. (" + ex.Message + ")");
                }
                catch (TaskCanceledException)
                {
                    throw new ApiException(0, "The request to the API server timed out.");
                }

                using (response)
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        throw new ApiException((int)response.StatusCode, ExtractErrorMessage(content, response.ReasonPhrase));
                    }
                }
            }
        }

        private static string ExtractErrorMessage(string content, string fallback)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return string.IsNullOrWhiteSpace(fallback) ? "Request failed." : fallback;
            }

            try
            {
                var obj = JObject.Parse(content);
                var msg = obj["message"] ?? obj["Message"] ?? obj["title"];
                if (msg != null && !string.IsNullOrWhiteSpace(msg.ToString()))
                {
                    return msg.ToString();
                }

                var errors = obj["errors"] as JObject;
                if (errors != null)
                {
                    foreach (var prop in errors.Properties())
                    {
                        var arr = prop.Value as JArray;
                        if (arr != null && arr.Count > 0)
                        {
                            return arr[0].ToString();
                        }
                    }
                }
            }
            catch
            {
                // Ignore JSON parse errors and fall back to raw text.
            }

            return content;
        }
    }
}
