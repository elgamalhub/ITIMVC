using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ITIMVC.Filters
{
    public class AddFooterFilterAttribute : Attribute, IResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext context)
        {
            var footer = new
            {
                Date = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                Time = DateTime.UtcNow.ToString("HH:mm:ss") + " UTC"
            };

            // If it's a view result, put footer into ViewData
            if (context.Result is ViewResult vr)
            {
                vr.ViewData["Footer"] = footer;
            }
            // If it's an object result (API), wrap it
            else if (context.Result is ObjectResult orResult)
            {
                var originalValue = orResult.Value;
                context.Result = new ObjectResult(new
                {
                    data = originalValue,
                    footer
                })
                {
                    StatusCode = orResult.StatusCode
                };
            }
            // For other result types (Redirect, etc.) you can add headers instead:
            else
            {
                context.HttpContext.Response.Headers["X-Result-Footer-Date"] = footer.Date;
                context.HttpContext.Response.Headers["X-Result-Footer-Time"] = footer.Time;
            }
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
            // nothing to do after result
        }
    }
}
