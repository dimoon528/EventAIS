using EventAIS.Helpers;
using EventAIS.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventAIS.Controllers
{
    [AuthFilter]
    public class BaseController : Controller
    {
        protected readonly AuthService _authService;

        public BaseController(AuthService authService)
        {
            _authService = authService;
        }

        protected int GetCurrentUserId()
        {
            return _authService.GetCurrentUserId() ?? 0;
        }

        protected bool IsAdmin()
        {
            return _authService.IsInRole("Admin");
        }

        protected bool IsOrganizer()
        {
            return _authService.IsInRole("Organizer");
        }

        protected bool IsEmployee()
        {
            return _authService.IsInRole("Employee");
        }

        protected void SetViewBagUserInfo()
        {
            ViewBag.UserId = GetCurrentUserId();
            ViewBag.UserRole = _authService.GetCurrentUser()?.Role;
            ViewBag.UserName = _authService.GetCurrentUser()?.FullName;
            ViewBag.IsAuthenticated = _authService.IsAuthenticated();
        }
    }
}
