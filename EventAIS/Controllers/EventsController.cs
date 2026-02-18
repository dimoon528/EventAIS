using EventAIS.Data;
using EventAIS.Helpers;
using EventAIS.Models;
using EventAIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventAIS.Controllers
{
    public class EventsController : BaseController
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public EventsController(AppDbContext context,
                               AuthService authService,
                               IWebHostEnvironment environment)
            : base(authService)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Index(string category = null, string status = null)
        {
            SetViewBagUserInfo();

            var query = _context.Events
                .Include(e => e.Registrations)
                .OrderByDescending(e => e.EventDate)
                .AsQueryable();

            if (!string.IsNullOrEmpty(category) && category != "Все")
            {
                query = query.Where(e => e.Category == category);
                ViewBag.SelectedCategory = category;
            }

            if (!string.IsNullOrEmpty(status) && status != "Все")
            {
                query = query.Where(e => e.Status == status);
                ViewBag.SelectedStatus = status;
            }

            var events = query.ToList();

            ViewBag.Categories = new List<string> { "Все", "Соревнование", "Тимбилдинг", "Корпоративное" };
            ViewBag.Statuses = new List<string> { "Все", "Запланировано", "Идет", "Завершено" };

            return View(events);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            SetViewBagUserInfo();

            var eventItem = _context.Events
                .Include(e => e.Registrations)
                .ThenInclude(r => r.User)
                .FirstOrDefault(e => e.Id == id);

            if (eventItem == null)
            {
                return NotFound();
            }

            var currentUserId = GetCurrentUserId();
            var isRegistered = currentUserId > 0 &&
                _context.Registrations.Any(r => r.EventId == id && r.UserId == currentUserId);

            ViewBag.IsRegistered = isRegistered;

            var reviews = _context.Reviews
                .Include(r => r.User)
                .Where(r => r.EventId == id)
                .OrderByDescending(r => r.CreatedDate)
                .ToList();

            ViewBag.Reviews = reviews;
            ViewBag.AverageRating = reviews.Any()
                ? reviews.Average(r => r.Rating).ToString("0.0")
                : "0.0";

            return View(eventItem);
        }

        [HttpGet]
        [AuthFilter("Admin", "Organizer")]
        public IActionResult Create()
        {
            SetViewBagUserInfo();
            ViewBag.Categories = new List<string> { "Соревнование", "Тимбилдинг", "Корпоративное" };
            return View();
        }

        [HttpPost] 
        [ValidateAntiForgeryToken]
        [AuthFilter("Admin", "Organizer")]
        public async Task<IActionResult> Create(Event eventItem, IFormFile? imageFile)
        {
            SetViewBagUserInfo();

            if (!ModelState.IsValid)
            {
                Console.WriteLine("Ошибки валидации:");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"- {error.ErrorMessage}");
                }

                ViewBag.Categories = new List<string> { "Соревнование", "Тимбилдинг", "Корпоративное" };
                return View(eventItem);
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "events");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                eventItem.ImageUrl = $"/uploads/events/{uniqueFileName}";
            }

            eventItem.OrganizerId = GetCurrentUserId();
            eventItem.CreatedDate = DateTime.Now;
            eventItem.Status = "Запланировано";

            _context.Add(eventItem);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Мероприятие успешно создано!";
            return RedirectToAction(nameof(Details), new { id = eventItem.Id });
        }

        [HttpGet]
        [AuthFilter("Admin", "Organizer")]
        public IActionResult Edit(int id)
        {
            SetViewBagUserInfo();

            var eventItem = _context.Events.Find(id);

            if (eventItem == null)
            {
                return NotFound();
            }

            if (!IsAdmin() && eventItem.OrganizerId != GetCurrentUserId())
            {
                TempData["ErrorMessage"] = "Вы можете редактировать только свои мероприятия";
                return RedirectToAction(nameof(Details), new { id });
            }

            ViewBag.Categories = new List<string> { "Соревнование", "Тимбилдинг", "Корпоративное" };
            ViewBag.Statuses = new List<string> { "Запланировано", "Идет", "Завершено" };

            return View(eventItem);
        }

        [HttpPost] 
        [ValidateAntiForgeryToken]
        [AuthFilter("Admin", "Organizer")]
        public async Task<IActionResult> Edit(int id, Event eventItem, IFormFile? imageFile)
        {
            SetViewBagUserInfo();

            if (id != eventItem.Id)
            {
                return NotFound();
            }

            var existingEvent = await _context.Events.FindAsync(id);
            if (existingEvent == null)
            {
                return NotFound();
            }

            if (!IsAdmin() && existingEvent.OrganizerId != GetCurrentUserId())
            {
                TempData["ErrorMessage"] = "Вы можете редактировать только свои мероприятия";
                return RedirectToAction(nameof(Details), new { id });
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        if (!string.IsNullOrEmpty(existingEvent.ImageUrl))
                        {
                            var oldFilePath = Path.Combine(_environment.WebRootPath, existingEvent.ImageUrl.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "events");

                        if (!Directory.Exists(uploadsFolder))
                        {
                            Directory.CreateDirectory(uploadsFolder);
                        }

                        var uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }

                        existingEvent.ImageUrl = $"/uploads/events/{uniqueFileName}";
                    }

                    existingEvent.Title = eventItem.Title;
                    existingEvent.Description = eventItem.Description;
                    existingEvent.EventDate = eventItem.EventDate;
                    existingEvent.Location = eventItem.Location;
                    existingEvent.MaxParticipants = eventItem.MaxParticipants;
                    existingEvent.Category = eventItem.Category;
                    existingEvent.Status = eventItem.Status;

                    _context.Update(existingEvent);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Мероприятие успешно обновлено!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventExists(eventItem.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Details), new { id = eventItem.Id });
            }

            ViewBag.Categories = new List<string> { "Соревнование", "Тимбилдинг", "Корпоративное" };
            ViewBag.Statuses = new List<string> { "Запланировано", "Идет", "Завершено" };

            return View(eventItem);
        }

        [HttpGet]
        [AuthFilter("Admin", "Organizer")]
        public IActionResult Delete(int id)
        {
            SetViewBagUserInfo();

            var eventItem = _context.Events
                .Include(e => e.Registrations)
                .FirstOrDefault(e => e.Id == id);

            if (eventItem == null)
            {
                return NotFound();
            }

            if (!IsAdmin() && eventItem.OrganizerId != GetCurrentUserId())
            {
                TempData["ErrorMessage"] = "Вы можете удалять только свои мероприятия";
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(eventItem);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AuthFilter("Admin", "Organizer")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventItem = await _context.Events.FindAsync(id);

            if (eventItem != null)
            {
                if (!string.IsNullOrEmpty(eventItem.ImageUrl))
                {
                    var filePath = Path.Combine(_environment.WebRootPath, eventItem.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                _context.Events.Remove(eventItem);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Мероприятие успешно удалено!";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [AuthFilter]
        public IActionResult Register(int eventId)
        {
            var currentUserId = GetCurrentUserId();

            var existingRegistration = _context.Registrations
                .FirstOrDefault(r => r.EventId == eventId && r.UserId == currentUserId);

            if (existingRegistration != null)
            {
                TempData["ErrorMessage"] = "Вы уже зарегистрированы на это мероприятие";
                return RedirectToAction(nameof(Details), new { id = eventId });
            }

            var eventItem = _context.Events
                .Include(e => e.Registrations)
                .FirstOrDefault(e => e.Id == eventId);

            if (eventItem == null)
            {
                return NotFound();
            }

            if (eventItem.MaxParticipants.HasValue)
            {
                var registeredCount = eventItem.Registrations.Count(r => r.Status == "Зарегистрирован");
                if (registeredCount >= eventItem.MaxParticipants.Value)
                {
                    TempData["ErrorMessage"] = "На мероприятии нет свободных мест";
                    return RedirectToAction(nameof(Details), new { id = eventId });
                }
            }

            var registration = new Registration
            {
                EventId = eventId,
                UserId = currentUserId,
                RegistrationDate = DateTime.Now,
                Status = "Зарегистрирован"
            };

            _context.Registrations.Add(registration);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Вы успешно зарегистрированы на мероприятие!";
            return RedirectToAction(nameof(Details), new { id = eventId });
        }

        [HttpPost]  
        [AuthFilter]  
        public IActionResult CancelRegistration(int eventId) 
        {
            var currentUserId = GetCurrentUserId(); 
            var registration = _context.Registrations
                .FirstOrDefault(r => r.EventId == eventId && r.UserId == currentUserId);

            if (registration == null)  
            {
                TempData["ErrorMessage"] = "Вы не зарегистрированы на это мероприятие";
                return RedirectToAction(nameof(Details), new { id = eventId }); 
            }

            _context.Registrations.Remove(registration);  
            _context.SaveChanges();  

            TempData["SuccessMessage"] = "Регистрация на мероприятие отменена";  
            return RedirectToAction(nameof(Details), new { id = eventId }); 
        }

        [HttpGet]
        public IActionResult Calendar(int? year, int? month)
        {
            SetViewBagUserInfo();

            var currentDate = DateTime.Now;
            var targetYear = year ?? currentDate.Year;
            var targetMonth = month ?? currentDate.Month;

            var firstDayOfMonth = new DateTime(targetYear, targetMonth, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

            var eventsInMonth = _context.Events
                .Where(e => e.EventDate >= firstDayOfMonth && e.EventDate <= lastDayOfMonth)
                .ToList();

            var eventsByDay = eventsInMonth
                .GroupBy(e => e.EventDate.Date)
                .ToDictionary(g => g.Key, g => g.ToList());

            ViewBag.Year = targetYear;
            ViewBag.Month = targetMonth;
            ViewBag.MonthName = new DateTime(targetYear, targetMonth, 1).ToString("MMMM");
            ViewBag.FirstDayOfMonth = firstDayOfMonth;
            ViewBag.DaysInMonth = DateTime.DaysInMonth(targetYear, targetMonth);
            ViewBag.EventsByDay = eventsByDay;

            return View();
        }

        private bool EventExists(int id)
        {
            return _context.Events.Any(e => e.Id == id);
        }
    }
}