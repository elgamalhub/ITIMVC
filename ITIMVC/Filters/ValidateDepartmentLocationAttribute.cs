using ITIMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ITIMVC.Filters
{
    public class ValidateDepartmentLocationAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var department = context.ActionArguments["department"] as Department;
            if (department != null && department.Location != "EG" && department.Location != "USA")
            {
                context.Result = new BadRequestObjectResult("Location must be EG or USA");
            }
        }

        public override void OnActionExecuted(ActionExecutedContext context) { }
    }
}
