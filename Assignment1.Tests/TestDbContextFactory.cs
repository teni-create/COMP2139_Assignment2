using System;
using Assignment1.Data;
using Assignment1.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Assignment1.Tests.Helpers
{
    public static class TestDbContextFactory
    {
        public static ApplicationDbContext Create()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new ApplicationDbContext(options);

            // Seed test data
            context.Categories.AddRange(
                new Category { Id = 1, Name = "Webinar", Description = "Online sessions" },
                new Category { Id = 2, Name = "Concert", Description = "Music events" }
            );

            context.Events.AddRange(
                new Event
                {
                    Id = 1,
                    Title = "Test Event 1",
                    DateTime = DateTime.UtcNow.AddDays(10),
                    TicketPrice = 50.00m,
                    AvailableTickets = 100,
                    CategoryId = 1
                },
                new Event
                {
                    Id = 2,
                    Title = "Test Event 2",
                    DateTime = DateTime.UtcNow.AddDays(20),
                    TicketPrice = 75.00m,
                    AvailableTickets = 50,
                    CategoryId = 2
                }
            );

            context.SaveChanges();
            return context;
        }
    }
}