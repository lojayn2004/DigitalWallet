using DigitalWallet.Application.Common.Dtos.Errors;
using DigitalWallet.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;



namespace DigitalWallet.API.Exception
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
       
        public GlobalExceptionHandler(
           ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, System.Exception exception, CancellationToken cancellationToken)
        {
            _logger.LogError(exception,
                     "Exception Ocuured: {Message}",
                     exception.Message);


            var problemDetails = new ProblemDetailsDto();

            if(exception is AppValidationException validationException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                httpContext.Response.ContentType = "application/problem+json";
                problemDetails.Status = 400;
                problemDetails.Code = "Validation Error";
                problemDetails.Errors = validationException.Errors;
                await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
                return true;

            }

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            httpContext.Response.ContentType = "application/problem+json";

            problemDetails.Status = 500;
            problemDetails.Code = "Internal Server Error";
            return true;
        }
    }
}
