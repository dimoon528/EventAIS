namespace EventAIS.Models
{
    public class Registration
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public int UserId { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string Status { get; set; } = "Зарегистрирован";

        public virtual Event Event { get; set; }
        public virtual User User { get; set; }
    }
}
