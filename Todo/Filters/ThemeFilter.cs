using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Todo.Filters
{
    public class ThemeFilter : ActionFilterAttribute
    { public override void OnActionExecuting(ActionExecutingContext Context)
        {
            base.OnActionExecuting(Context);
            var theme = Context.HttpContext.Session.GetString("Theme");

            if (theme != null) {
                Context.HttpContext.Response.Cookies.Append("Theme",theme);
            }



        } 
    } 
}

