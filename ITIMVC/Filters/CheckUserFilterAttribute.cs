using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ITIMVC.Filters
{
    public class CheckUserFilterAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var header = context.HttpContext.Request.Headers["Req.header"].ToString();
            if (header != "Student")
            {
                context.Result = new UnauthorizedResult();
            }
        }
    }
}
