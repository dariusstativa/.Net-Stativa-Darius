using System.Net;
using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lab04.Middleware
{
    public class CorrelationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CorrelationMiddleware> _logger;

        public CorrelationMiddleware(RequestDelegate next, ILogger<CorrelationMiddleware> logger)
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
                _logger.LogError(ex,
                    "Unhandled exception occurred. CorrelationId: {CorrelationId}",
                    context.TraceIdentifier);

                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            int statusCode;
            ErrorResponse error;

            switch (ex)
            {
                case ValidationException vex:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    error = new ErrorResponse(
                        "VALIDATION_ERROR",
                        string.Join(" | ", vex.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}"))
                    );
                    break;

                case InvalidOperationException vex:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    error = new ErrorResponse("VALIDATION_ERROR", vex.Message);
                    break;

                case DbUpdateException dbEx:
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    error = new ErrorResponse(
                        "DATABASE_ERROR",
                        dbEx.InnerException?.Message ?? dbEx.Message
                    );
                    break;

                default:
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    error = new ErrorResponse("SERVER_ERROR", "An unexpected error occurred.");
                    break;
            }

            error.TraceId = context.TraceIdentifier;
            context.Response.StatusCode = statusCode;

            var json = JsonSerializer.Serialize(error, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            });

            await context.Response.WriteAsync(json);
        }

        public class ErrorResponse
        {
            public ErrorResponse(string code, string message)
            {
                ErrorCode = code;
                ErrorMessage = message;
            }

            public string TraceId { get; set; } = string.Empty;
            public string ErrorCode { get; set; }
            public string ErrorMessage { get; set; }
        }
    }
}
