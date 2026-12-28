using LedgerLite.Application.Common;
using LedgerLite.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using static System.Net.WebRequestMethods;  
using Microsoft.AspNetCore.Mvc;

namespace LedgerLite.Api.ErrorHandling
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler 
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception exception, CancellationToken ct)
        {
            var (status, title) = exception switch
            {
                NotFoundException => (StatusCodes.Status404NotFound, "Not Found"),
                DomainException => (StatusCodes.Status400BadRequest, "Bad Request"),
                ConcurrencyException => (StatusCodes.Status409Conflict, "Conflict"),
                _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
            };

            var isUnexpected = status == StatusCodes.Status500InternalServerError;

            if (isUnexpected)
                logger.LogError(exception, "Unhandled exception on {Method} {Path}",
                    http.Request.Method, http.Request.Path);

            var problem= new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = isUnexpected ? "An unexpected error occurred." : exception.Message
            };

            http.Response.StatusCode = status;

            await http.Response.WriteAsJsonAsync(problem, options: null,
           contentType: "application/problem+json", cancellationToken: ct);

            return true;

        }
    }
}
