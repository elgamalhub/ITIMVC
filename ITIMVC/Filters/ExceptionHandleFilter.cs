using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ITIMVC.Filters
{
    public class ExceptionHandleFilter : IExceptionFilter
    {
        private readonly ILogger<ExceptionHandleFilter> _logger;
        public ExceptionHandleFilter(ILogger<ExceptionHandleFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            _logger.LogError(context.Exception, "Unhandled exception caught by ExceptionHandleFilter.");

            var payload = new
            {
                error = "An unexpected error occurred.",
                details = context.Exception.Message // remove or hide details in production
            };

            context.Result = new ObjectResult(payload)
            {
                StatusCode = 500
            };

            context.ExceptionHandled = true;
        }
    }
}
