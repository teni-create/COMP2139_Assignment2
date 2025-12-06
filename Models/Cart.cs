using System.Linq;
namespace Assignment1.Models
{
    public class Cart
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        
        public decimal TotalCost => GetTotalPrice();

        public decimal GetTotalPrice()
        {
            return Items.Sum(i => i.TicketPrice * i.Quantity); 
        }
        
        public int TotalTickets => Items.Sum(item => item.Quantity);
        
        public void AddItem(CartItem item)
        {
            var existingItem = Items.FirstOrDefault(i => i.EventId == item.EventId);
            
            if (existingItem != null)
            {
                existingItem.Quantity += item.Quantity;
            }
            else
            {
                Items.Add(item);
            }
        }
        
        public void RemoveItem(int eventId)
        {
            Items.RemoveAll(i => i.EventId == eventId);
        }
        
        public void UpdateQuantity(int eventId, int quantity)
        {
            var item = Items.FirstOrDefault(i => i.EventId == eventId);
            if (item != null)
            {
                item.Quantity = quantity;
            }
        }
        
        public void Clear()
        {
            Items.Clear();
        }
    }
}