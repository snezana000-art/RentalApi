using System.Diagnostics;

namespace RentalApi.Middleware;

public record ErrorResponse(
    string Title,
    int Status,
    string Detail,
    string? Instance = null,
    IDictionary<string, string[]>? Errors = null,
    string? TraceId = null)
{
    public static ErrorResponse Create(
        HttpContext context,
        int status,
        string title,
        string detail,
        IDictionary<string, string[]>? errors = null)
        => new(title, status, detail,
               context.Request.Path.Value,
               errors,
               Activity.Current?.Id ?? context.TraceIdentifier);
}