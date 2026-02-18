using EventAIS.Data;
using EventAIS.Models;
using EventAIS.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventAIS.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthService _authService;
        private readonly AppDbContext _context;

        public AccountController(AuthService authService, AppDbContext context)
        {
            _authService = authService;
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (_authService.IsAuthenticated())
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = _authService.Authenticate(model.Email, model.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Неверный email или пароль");
                return View(model);
            }

            _authService.Login(user);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (_authService.IsAuthenticated())
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var user = new User
                {
                    Email = model.Email,
                    Password = model.Password,
                    FullName = model.FullName,
                    Role = "Employee",
                    CreatedDate = DateTime.Now
                };

                _authService.Register(user);
                _authService.Login(user);

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        public IActionResult Logout()
        {
            _authService.Logout();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Profile()
        {
            if (!_authService.IsAuthenticated())
            {
                return RedirectToAction("Login");
            }

            var user = _authService.GetCurrentUser();
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            return View(user);
        }
    }
}
