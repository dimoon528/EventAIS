using System.ComponentModel.DataAnnotations;

namespace EventAIS.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Неверный формат email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Пароль обязателен")]
        [MinLength(3, ErrorMessage = "Пароль должен быть не менее 3 символов")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Имя обязательно")]
        public string FullName { get; set; }

        [Required]
        public string Role { get; set; } // Admin, Organizer, Employee

        public DateTime CreatedDate { get; set; }

        public virtual ICollection<Registration> Registrations { get; set; } = new List<Registration>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual ICollection<Event> OrganizedEvents { get; set; } = new List<Event>();
    }
}
