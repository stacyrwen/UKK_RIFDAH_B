using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using UKK_RIFDAH_B.Helpers;

namespace UKK_RIFDAH_B.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RoleAuthorizeAttribute(params string[] roles) : ActionFilterAttribute
{
    private readonly string[] _roles = roles;

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var role = context.HttpContext.Session.GetString(SessionKeys.Role);

        if (string.IsNullOrWhiteSpace(role))
        {
            context.Result = new RedirectToActionResult("Login", "Account", null);
            return;
        }

        if (_roles.Length > 0 && !_roles.Contains(role))
        {
            context.Result = new RedirectToActionResult("Index", "Dashboard", null);
        }
    }
}
