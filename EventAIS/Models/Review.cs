using System.ComponentModel.DataAnnotations;

namespace EventAIS.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public int UserId { get; set; }

        [Required(ErrorMessage = "Оценка обязательна")]
        [Range(1, 5, ErrorMessage = "Оценка должна быть от 1 до 5")]
        public int Rating { get; set; }

        [StringLength(1000, ErrorMessage = "Комментарий не должен превышать 1000 символов")]
        public string? Comment { get; set; }

        public DateTime CreatedDate { get; set; }

        public virtual Event Event { get; set; }
        public virtual User User { get; set; }
    }
}
