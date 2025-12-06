using System.ComponentModel.DataAnnotations;

namespace Assignment1.Models
{
    public class Purchase
    {
        public int Id { get; set; }
        
        [Required]
        public string GuestName { get; set; }
        
        [Required]
        [EmailAddress]
        public string GuestEmail { get; set; }
        
        public int Quantity { get; set; }
        
        public decimal TotalCost { get; set; }
        
        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
        
        public int EventId { get; set; }
        public Event? Event { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
        
        public int? Rating { get; set; }
        
        public string? TicketCode { get; set; }
    }
}