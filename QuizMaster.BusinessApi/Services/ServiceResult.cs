namespace QuizMaster.BusinessApi.Services;

public class ServiceResult<T>
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    public static ServiceResult<T> Ok(T data, string message = "") =>
        new() { Success = true, StatusCode = 200, Message = message, Data = data };

    public static ServiceResult<T> Created(T data, string message = "") =>
        new() { Success = true, StatusCode = 201, Message = message, Data = data };

    public static ServiceResult<T> Fail(int statusCode, string message) =>
        new() { Success = false, StatusCode = statusCode, Message = message };
}
