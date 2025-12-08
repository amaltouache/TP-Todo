using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Todo.Filters
{
    public class AuthFilter:ActionFilterAttribute
    {   public override void OnActionExecuting(ActionExecutingContext Context)
        {
               base.OnActionExecuting(Context);


            if (Context.HttpContext.Session.GetString("Login") == "null")
            {

                Context.Result= new RedirectResult("/Login/Login");
            }
        }



        public override void OnActionExecuted(ActionExecutedContext Context)
        {
            base.OnActionExecuted(Context);


        }
    }
}
