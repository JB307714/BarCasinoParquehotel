using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Libreria.WebApp.Filtros;

public class LogueadoAuthorize:ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {

        string roles = context.HttpContext.Session.GetString("LogueadoRoles");

        if (roles == null)
        {

            context.Result = new RedirectToActionResult("Login", "Auth", null);

        }



        base.OnActionExecuting(context);
    }
}