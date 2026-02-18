using EventAIS.Data;
using EventAIS.Models;
using EventAIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventAIS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;
        private readonly AuthService _authService;

        public HomeController(ILogger<HomeController> logger, AppDbContext context, AuthService authService)
        {
            _logger = logger;
            _context = context;
            _authService = authService;
        }

        public IActionResult Index()
        {
            try
            {
                var events = _context.Events
                    .Include(e => e.Registrations)
                    .Where(e => e.Status == "Запланировано")
                    .OrderBy(e => e.EventDate)
                    .Take(6)
                    .ToList();

                ViewBag.IsAuthenticated = _authService.IsAuthenticated();
                ViewBag.UserRole = _authService.GetCurrentUser()?.Role;

                return View(events);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке мероприятий");
                ViewBag.IsAuthenticated = false;
                return View(new List<Event>());
            }
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}