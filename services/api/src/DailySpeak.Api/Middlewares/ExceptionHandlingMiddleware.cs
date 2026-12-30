using DailySpeak.Application.DTOs.Response;
using DailySpeak.Application.Helpers;
using DailySpeak.Domain.Exceptions;

namespace DailySpeak.Api.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain error occurred with status {StatusCode}", ex.ErrorCode);

            BaseResponse<object> errorResponse = ResponseHelper.Fail<object>(ex.Message, ex.ErrorCode, ex.Details);
            context.Response.StatusCode = ex.ErrorCode;

            await context.Response.WriteAsJsonAsync(errorResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled error occurred");

            BaseResponse<object> errorResponse = ResponseHelper.Fail<object>(
                "Internal Server Error",
                StatusCodes.Status500InternalServerError);
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsJsonAsync(errorResponse);
        }
    }
}
