using System.Net;
using System.Text.Json;
using EFitness.API.Common;
using EFitness.Application.Common.Exceptions;
using FluentValidation;

namespace EFitness.API.Middleware;

public sealed class ExceptionHandlingMiddleware : IMiddleware
{
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger)
    {
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, error, errorsDict) = MapException(exception);

        _logger.LogError(exception, "Unhandled exception caught by middleware.");

        var response = new ApiErrorResponse
        {
            StatusCode = (int)statusCode,
            Error = error,
            Detail = exception.Message,
            Errors = errorsDict,
            TraceId = context.TraceIdentifier
        };

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var json = JsonSerializer.Serialize(response);

        await context.Response.WriteAsync(json);
    }

    private static (HttpStatusCode statusCode, string error, IDictionary<string, string[]>? errors)
        MapException(Exception exception)
    {
        return exception switch
        {

            NotFoundException => (
                HttpStatusCode.NotFound,
                "Not found",
                null
            ),

            ConflictException => (
                HttpStatusCode.Conflict,
                "Conflict",
                null
            ),

            BusinessRuleException => (
                HttpStatusCode.BadRequest,
                "Business rule violation",
                null
            ),

            FluentValidation.ValidationException fluentValidationException => (
                HttpStatusCode.BadRequest,
                "Validation error",
                fluentValidationException.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    )
            ),

            _ => (
                HttpStatusCode.InternalServerError,
                "Internal server error",
                null
            )
        };
    }
}