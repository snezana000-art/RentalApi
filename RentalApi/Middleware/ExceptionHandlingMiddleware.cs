using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RentalApi.Exceptions;

namespace RentalApi.Middleware;

public class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        int status;
        string title;
        string detail;
        IDictionary<string, string[]>? errors = null;

        switch (ex)
        {
            case NotFoundException:
                status = StatusCodes.Status404NotFound;
                title = "Not Found";
                detail = ex.Message;
                break;

            case RequestValidationException validation:
                status = StatusCodes.Status400BadRequest;
                title = "Bad Request";
                detail = "Ошибки валидации";
                errors = validation.Errors;
                break;

            case ConflictException:
                status = StatusCodes.Status409Conflict;
                title = "Conflict";
                detail = ex.Message;
                break;

            case SqlException:
                status = StatusCodes.Status500InternalServerError;
                title = "Internal Server Error";
                detail = "Ошибка при подключении к базе данных";
                break;

            case DbUpdateException:
                status = StatusCodes.Status500InternalServerError;
                title = "Internal Server Error";
                detail = "Ошибка при сохранении данных в базе данных";
                break;

            default:
                status = StatusCodes.Status500InternalServerError;
                title = "Internal Server Error";
                detail = "Внутренняя ошибка сервера";
                break;
        }

        if (status >= 500)
            _logger.LogError(ex, "Необработанное исключение при запросе {Path}", context.Request.Path);
        else
            _logger.LogWarning("{Title}: {Detail} ({Path})", title, detail, context.Request.Path);

        if (context.Response.HasStarted)
            return;

        context.Response.Clear();
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json; charset=utf-8";

        var body = ErrorResponse.Create(context, status, title, detail, errors);
        await context.Response.WriteAsync(JsonSerializer.Serialize(body, JsonOptions));
    }
}