using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace manufacture_practice.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext, Exception exception, CancellationToken ct)
        {
            var (status, title, detail) = exception switch
            {
                NotFoundException e   => (StatusCodes.Status404NotFound, "Not Found", e.Message),
                ConflictException e   => (StatusCodes.Status409Conflict, "Conflict", e.Message),
                _ => (StatusCodes.Status500InternalServerError, "Server Error", "Ocurrió un error inesperado.")
            };

            httpContext.Response.StatusCode = status;
            await httpContext.Response.WriteAsJsonAsync(
                new ProblemDetails { Status = status, Title = title, Detail = detail }, ct);

            return true;
        }
    }
}