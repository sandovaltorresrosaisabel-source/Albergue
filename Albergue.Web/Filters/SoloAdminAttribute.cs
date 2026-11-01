using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Albergue.Web.Filters;

public class SoloAdminAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var rol = context.HttpContext.Session.GetString("rol");
        if (rol != "Admin")
            context.Result = new RedirectToActionResult("Login", "Account", null);
    }
}