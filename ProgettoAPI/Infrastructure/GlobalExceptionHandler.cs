using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ProgettoAPI.Infrastructure
{
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var (statusCode, title) = exception switch
            {
                KeyNotFoundException => (StatusCodes.Status404NotFound, "Risorsa non trovata"),
                InvalidOperationException => (StatusCodes.Status409Conflict, "Operazione non consentita"),
                ArgumentException => (StatusCodes.Status400BadRequest, "Richiesta non valida"),
                UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Accesso non autorizzato"),
                _ => (StatusCodes.Status500InternalServerError, "Errore interno del server")
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "Errore non gestito durante l'elaborazione della richiesta.");
            }
            else
            {
                _logger.LogWarning(exception, "Eccezione applicativa gestita: {StatusCode}", statusCode);
            }

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = statusCode == StatusCodes.Status500InternalServerError
                    ? "Si è verificato un errore imprevisto."
                    : exception.Message,
                Instance = httpContext.Request.Path
            };

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
            return true;
        }
    }
}
