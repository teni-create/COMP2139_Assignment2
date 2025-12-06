using Assignment1.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Assignment1.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
        }

        public DbSet<Event> Events { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Purchase> Purchases { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Event entity
            modelBuilder.Entity<Event>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(200);
                
                entity.Property(e => e.TicketPrice)
                    .HasColumnType("decimal(18,2)");
                
                // Relationship with Category
                entity.HasOne(e => e.Category)
                    .WithMany()
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                // Relationship with Organizer
                entity.HasOne(e => e.Organizer)
                    .WithMany()
                    .HasForeignKey(e => e.OrganizerId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure Purchase entity
            modelBuilder.Entity<Purchase>(entity =>
            {
                entity.HasKey(p => p.Id);
                
                entity.Property(p => p.GuestName)
                    .IsRequired()
                    .HasMaxLength(100);
                
                entity.Property(p => p.GuestEmail)
                    .IsRequired()
                    .HasMaxLength(100);
                
                entity.Property(p => p.TotalCost)
                    .HasColumnType("decimal(18,2)");
                
                // Relationship with Event
                entity.HasOne(p => p.Event)
                    .WithMany()
                    .HasForeignKey(p => p.EventId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                // Relationship with User
                entity.HasOne(p => p.User)
                    .WithMany()
                    .HasForeignKey(p => p.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Category entity
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(c => c.Id);
                
                entity.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Webinar", Description = "Online educational sessions" },
                new Category { Id = 2, Name = "Concert", Description = "Live music performances" },
                new Category { Id = 3, Name = "Workshop", Description = "Hands-on learning experiences" },
                new Category { Id = 4, Name = "Conference", Description = "Professional gatherings" }
            );
        }
    }
}
