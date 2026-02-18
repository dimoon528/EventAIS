using EventAIS.Models;

namespace EventAIS.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Users.Any())
            {
                return; 
            }

            var admin = new User
            {
                Email = "admin@company.com",
                Password = "admin123",
                FullName = "Администратор Системы",
                Role = "Admin",
                CreatedDate = DateTime.Now
            };

            var organizers = new[]
            {
                new User
                {
                    Email = "organizer1@company.com",
                    Password = "org123",
                    FullName = "Анна Организаторова",
                    Role = "Organizer",
                    CreatedDate = DateTime.Now.AddDays(-10)
                },
                new User
                {
                    Email = "organizer2@company.com",
                    Password = "org123",
                    FullName = "Сергей Организаторов",
                    Role = "Organizer",
                    CreatedDate = DateTime.Now.AddDays(-8)
                }
            };

            var employees = new[]
            {
                new User
                {
                    Email = "employee1@company.com",
                    Password = "emp123",
                    FullName = "Иван Иванов",
                    Role = "Employee",
                    CreatedDate = DateTime.Now.AddDays(-5)
                },
                new User
                {
                    Email = "employee2@company.com",
                    Password = "emp123",
                    FullName = "Мария Петрова",
                    Role = "Employee",
                    CreatedDate = DateTime.Now.AddDays(-4)
                },
                new User
                {
                    Email = "employee3@company.com",
                    Password = "emp123",
                    FullName = "Алексей Сидоров",
                    Role = "Employee",
                    CreatedDate = DateTime.Now.AddDays(-3)
                }
            };

            context.Users.Add(admin);
            context.Users.AddRange(organizers);
            context.Users.AddRange(employees);
            context.SaveChanges();

            var events = new[]
            {
                new Event
                {
                    Title = "Футбольный турнир среди отделов",
                    Description = "Ежегодный футбольный турнир для всех сотрудников компании. Призы для победителей! Формат: 5x5. Приносите свою форму.",
                    EventDate = DateTime.Now.AddDays(7),
                    Location = "Стадион 'Олимпийский'",
                    MaxParticipants = 40,
                    Category = "Соревнование",
                    OrganizerId = organizers[0].Id,
                    Status = "Запланировано",
                    CreatedDate = DateTime.Now.AddDays(-7)
                },
                new Event
                {
                    Title = "Тимбилдинг в веревочном парке",
                    Description = "Командные испытания на высоте! Развиваем доверие и сплоченность коллектива. Все необходимое оборудование предоставляется.",
                    EventDate = DateTime.Now.AddDays(14),
                    Location = "Веревочный парк 'Экстрим'",
                    MaxParticipants = 25,
                    Category = "Тимбилдинг",
                    OrganizerId = organizers[1].Id,
                    Status = "Запланировано",
                    CreatedDate = DateTime.Now.AddDays(-5)
                },
                new Event
                {
                    Title = "Новогодний корпоратив",
                    Description = "Торжественное мероприятие, посвященное встрече Нового 2024 года. Ужин, развлекательная программа, конкурсы, дискотека.",
                    EventDate = new DateTime(2023, 12, 25, 19, 0, 0),
                    Location = "Ресторан 'Гранд Палас'",
                    MaxParticipants = 100,
                    Category = "Корпоративное",
                    OrganizerId = organizers[0].Id,
                    Status = "Завершено",
                    CreatedDate = DateTime.Now.AddDays(-10)
                },
                new Event
                {
                    Title = "Шахматный чемпионат",
                    Description = "Интеллектуальные соревнования по шахматам. Формат: швейцарская система, 7 туров. Призы за 1-3 места.",
                    EventDate = DateTime.Now.AddDays(3),
                    Location = "Конференц-зал 3 этаж",
                    MaxParticipants = 20,
                    Category = "Соревнование",
                    OrganizerId = organizers[1].Id,
                    Status = "Запланировано",
                    CreatedDate = DateTime.Now.AddDays(-2)
                }
            };

            context.Events.AddRange(events);
            context.SaveChanges();

            var registrations = new[]
            {
                new Registration
                {
                    EventId = events[0].Id,
                    UserId = employees[0].Id,
                    RegistrationDate = DateTime.Now.AddDays(-1),
                    Status = "Зарегистрирован"
                },
                new Registration
                {
                    EventId = events[0].Id,
                    UserId = employees[1].Id,
                    RegistrationDate = DateTime.Now.AddDays(-2),
                    Status = "Зарегистрирован"
                },
                new Registration
                {
                    EventId = events[1].Id,
                    UserId = employees[0].Id,
                    RegistrationDate = DateTime.Now.AddDays(-3),
                    Status = "Зарегистрирован"
                },
                new Registration
                {
                    EventId = events[1].Id,
                    UserId = employees[2].Id,
                    RegistrationDate = DateTime.Now.AddDays(-1),
                    Status = "Зарегистрирован"
                },
                new Registration
                {
                    EventId = events[2].Id,
                    UserId = employees[0].Id,
                    RegistrationDate = DateTime.Now.AddDays(-4),
                    Status = "Зарегистрирован"
                },
                new Registration
                {
                    EventId = events[2].Id,
                    UserId = employees[1].Id,
                    RegistrationDate = DateTime.Now.AddDays(-3),
                    Status = "Зарегистрирован"
                },
                new Registration
                {
                    EventId = events[2].Id,
                    UserId = employees[2].Id,
                    RegistrationDate = DateTime.Now.AddDays(-2),
                    Status = "Зарегистрирован"
                }
            };

            context.Registrations.AddRange(registrations);
            context.SaveChanges();

        }
    }
}
