namespace DailySpeak.Application.DTOs.Response;

public sealed record ApiErrorDetail(string Field, string Message);

public class BaseResponse<T>
{
    public int code { get; set; }
    public T? Data { get; set; }
    public string? Error { get; set; }
    public object? Details { get; set; }
}
