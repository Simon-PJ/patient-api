using Microsoft.AspNetCore.Diagnostics;

namespace PatientAPI.Exceptions
{
    public class ExceptionHandler : IExceptionHandler
    {
        private ILogger<ExceptionHandler> _logger;

        public ExceptionHandler(ILogger<ExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            string logMessage = $"An unknown error occurred: {exception}";
            string errorMessage = "An unexpected error occured. Please try again later.";

            if (exception is DatabaseException)
            {
                logMessage = "Error connecting with database";
                errorMessage = "The service is currently unable to process the request. Please try again later";
            }

            _logger.LogError(logMessage);

            httpContext.Response.StatusCode = 500;

            await httpContext.Response.WriteAsJsonAsync(new
            {
                error = errorMessage
            }, cancellationToken);

            return true;
        }
    }
}
