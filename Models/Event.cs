using System.ComponentModel.DataAnnotations;

namespace Assignment1.Models
{
    public class Event
    {
        public int Id { get; set; }
        
        [Required]
        public string Title { get; set; }
        
        public string? Description { get; set; }
        
        public DateTime DateTime { get; set; }
        
        public decimal TicketPrice { get; set; }
        
        private int _capacity;
        public int Capacity
        {
            get => _capacity;
            set
            {
                _capacity = value;
                // whenever Capacity is set, sync AvailableTickets
                _availableTickets = value;
            }
        }

        private int _availableTickets;
        public int AvailableTickets
        {
            get => _availableTickets;
            set => _availableTickets = value;
        }

        // constructor can now be empty
        public Event()
        {
        }

        public Category? Category { get; set; }
        public int CategoryId { get; set; }
        public string? OrganizerId { get; set; }
        public ApplicationUser? Organizer { get; set; }
        
        
    }
    
}