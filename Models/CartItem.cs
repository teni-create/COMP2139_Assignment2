namespace Assignment1.Models
{
    public class CartItem
    {
        public int EventId { get; set; }
        public string EventTitle { get; set; }
        public DateTime EventDateTime { get; set; }
        public decimal TicketPrice { get; set; }
        public int Quantity { get; set; }
        
        // REMOVED: public decimal Price { get; set; }  ← Delete this line

        public int AvailableTickets { get; set; }
        public string CategoryName { get; set; }
        
        public decimal Subtotal => TicketPrice * Quantity;
    }
}