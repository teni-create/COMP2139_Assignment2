using Assignment1.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment1.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            // Check if we already have events
            if (context.Events.Any())
            {
                return; // DB has been seeded
            }

            context.Events.AddRange(
                new Event
                {
                    Title = "Tech Conference 2024",
                    DateTime = DateTime.UtcNow.AddDays(30),
                    TicketPrice = 99.99m,
                    AvailableTickets = 100,
                    CategoryId = 4
                },
                new Event
                {
                    Title = "Rock Concert",
                    DateTime = DateTime.UtcNow.AddDays(15),
                    TicketPrice = 75.00m,
                    AvailableTickets = 8, // Low stock to test warning
                    CategoryId = 2
                },
                new Event
                {
                    Title = "Coding Workshop",
                    DateTime = DateTime.UtcNow.AddDays(7),
                    TicketPrice = 49.99m,
                    AvailableTickets = 50,
                    CategoryId = 3
                },
                new Event
                {
                    Title = "Business Webinar",
                    DateTime = DateTime.UtcNow.AddDays(5),
                    TicketPrice = 25.00m,
                    AvailableTickets = 200,
                    CategoryId = 1
                }
            );

            context.SaveChanges();
        }
    }
}