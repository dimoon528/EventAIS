using EventAIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EventAIS.Helpers
{
    public class AuthFilter : Attribute, IAuthorizationFilter
    {
        private readonly string[] _allowedRoles;

        public AuthFilter(params string[] allowedRoles)
        {
            _allowedRoles = allowedRoles;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var authService = context.HttpContext.RequestServices.GetService<AuthService>();

            if (authService == null || !authService.IsAuthenticated())
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            if (_allowedRoles.Length > 0)
            {
                var userRole = context.HttpContext.Session.GetString("UserRole");

                if (!_allowedRoles.Contains(userRole))
                {
                    context.Result = new RedirectToActionResult("AccessDenied", "Home", null);
                }
            }
        }
    }
}
