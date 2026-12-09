using DotNetBase.Application.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace DotNetBase.WebAPI
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            logger.LogError(
                exception, "Exception occurred: {Message}", exception.Message
            );

            var (statusCode, title, extensions) = MapException(exception);

            await Results
                .Problem(title: title, statusCode: statusCode, extensions: extensions)
                .ExecuteAsync(httpContext);

            return true;
        }

        private static (int StatusCode, string title, Dictionary<string, object?> extensions) MapException(Exception exception)
        {
            return exception switch
            {
                ValidationException ex => (
                    StatusCodes.Status400BadRequest,
                    "Validation failed",
                    new Dictionary<string, object?>
                    {
                        {
                            "errors", ex.Errors.Select(failure => new
                            {
                                property = failure.PropertyName,
                                message = failure.ErrorMessage,
                                severity = failure.Severity.ToString()
                            }).ToList()
                        }
                    }
                ),
                NotFoundException ex => (StatusCodes.Status404NotFound, ex.Message, new Dictionary<string, object?>()),
                ConflictException ex => (StatusCodes.Status409Conflict, ex.Message, new Dictionary<string, object?>()),
                UnauthorizedAccessException ex => (StatusCodes.Status401Unauthorized, ex.Message, new Dictionary<string, object?>()),
                _ => (StatusCodes.Status500InternalServerError, exception.Message, new Dictionary<string, object?>())
            };
        }
    }
}
