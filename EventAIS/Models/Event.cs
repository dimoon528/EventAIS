using System.ComponentModel.DataAnnotations;

namespace EventAIS.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название обязательно")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Название должно быть от 3 до 200 символов")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Описание обязательно")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Дата и время обязательны")]
        public DateTime EventDate { get; set; }

        [Required(ErrorMessage = "Место проведения обязательно")]
        public string Location { get; set; }

        [Range(1, 1000, ErrorMessage = "Максимальное количество участников от 1 до 1000")]
        public int? MaxParticipants { get; set; }

        [Required(ErrorMessage = "Категория обязательна")]
        public string Category { get; set; } // соревнование, тимбилдинг, корпоративное

        public int OrganizerId { get; set; }

        public string Status { get; set; } = "Запланировано";

        public string? ImageUrl { get; set; }

        public DateTime CreatedDate { get; set; }

        public virtual User OrganizedBy { get; set; }
        public virtual ICollection<Registration> Registrations { get; set; } = new List<Registration>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
