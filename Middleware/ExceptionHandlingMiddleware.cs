using Microsoft.EntityFrameworkCore;
using Npgsql;
using VeterinaryClinicManagementSystem.Common;

namespace VeterinaryClinicManagementSystem.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            await _next(context);
            return;
        }

        try
        {
            await _next(context);
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            var (status, title, detail, constraint) = MapException(ex);

            if (status >= StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(ex, "Unhandled exception while processing request.");
            }
            else
            {
                _logger.LogWarning(ex, "Request failed: {Detail}", detail);
            }

            context.Response.Clear();
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/problem+json";

            await context.Response.WriteAsJsonAsync(new
            {
                title,
                status,
                detail,
                constraint
            });
        }
    }

    private static (int Status, string Title, string Detail, string? Constraint) MapException(
        Exception exception)
    {
        return exception switch
        {
            NotFoundException notFound => (
                StatusCodes.Status404NotFound,
                "Not found",
                notFound.Message,
                null),

            BadRequestException badRequest => (
                StatusCodes.Status400BadRequest,
                "Bad request",
                badRequest.Message,
                null),

            ConflictException conflict => (
                StatusCodes.Status409Conflict,
                "Conflict",
                conflict.Message,
                null),

            PostgresException postgres => MapPostgres(postgres),

            DbUpdateException { InnerException: PostgresException postgres } => MapPostgres(postgres),

            _ => (
                StatusCodes.Status500InternalServerError,
                "Internal server error",
                "An unexpected error occurred.",
                null)
        };
    }

    private static (int Status, string Title, string Detail, string? Constraint) MapPostgres(
        PostgresException postgres)
    {
        return postgres.SqlState switch
        {
            PostgresErrorCodes.UniqueViolation => (
                StatusCodes.Status409Conflict,
                "Duplicate value",
                postgres.Detail ?? "A record with the same unique value already exists.",
                postgres.ConstraintName),

            PostgresErrorCodes.ForeignKeyViolation => (
                StatusCodes.Status400BadRequest,
                "Invalid reference",
                postgres.Detail ?? "A referenced record does not exist or is still in use.",
                postgres.ConstraintName),

            PostgresErrorCodes.CheckViolation => (
                StatusCodes.Status400BadRequest,
                "Validation failed",
                postgres.Detail ?? postgres.MessageText,
                postgres.ConstraintName),

            PostgresErrorCodes.NotNullViolation => (
                StatusCodes.Status400BadRequest,
                "Missing value",
                postgres.Detail ?? "A required column cannot be null.",
                postgres.ConstraintName),

            "23P01" => (
                StatusCodes.Status409Conflict,
                "Appointment conflict",
                "This veterinarian already has an appointment overlapping this time range.",
                postgres.ConstraintName),

            "P0001" => (
                StatusCodes.Status409Conflict,
                "Operation not allowed",
                postgres.MessageText,
                postgres.ConstraintName),

            _ => (
                StatusCodes.Status400BadRequest,
                "Database error",
                postgres.MessageText,
                postgres.ConstraintName)
        };
    }
}
