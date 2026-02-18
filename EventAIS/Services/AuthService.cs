using EventAIS.Data;
using EventAIS.Models;

namespace EventAIS.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(AppDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public User? Authenticate(string email, string password)
        {
            return _context.Users
                .FirstOrDefault(u => u.Email == email && u.Password == password);
        }

        public User Register(User user)
        {
            if (_context.Users.Any(u => u.Email == user.Email))
            {
                throw new Exception("Пользователь с таким email уже существует");
            }

            user.CreatedDate = DateTime.Now;
            _context.Users.Add(user);
            _context.SaveChanges();
            return user;
        }

        public void Login(User user)
        {
            var session = _httpContextAccessor.HttpContext.Session;
            session.SetString("UserId", user.Id.ToString());
            session.SetString("UserEmail", user.Email);
            session.SetString("UserName", user.FullName);
            session.SetString("UserRole", user.Role);
        }

        public void Logout()
        {
            var session = _httpContextAccessor.HttpContext.Session;
            session.Clear();
        }

        public User? GetCurrentUser()
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var userIdString = session.GetString("UserId");

            if (int.TryParse(userIdString, out int userId))
            {
                return _context.Users.Find(userId);
            }

            return null;
        }

        public bool IsAuthenticated()
        {
            var session = _httpContextAccessor.HttpContext.Session;
            return !string.IsNullOrEmpty(session.GetString("UserId"));
        }

        public bool IsInRole(string role)
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var userRole = session.GetString("UserRole");
            return userRole == role;
        }

        public int? GetCurrentUserId()
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var userIdString = session.GetString("UserId");

            if (int.TryParse(userIdString, out int userId))
            {
                return userId;
            }

            return null;
        }
    }
}
