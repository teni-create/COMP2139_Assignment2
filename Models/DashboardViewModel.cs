namespace Assignment1.Models
{
    public class DashboardViewModel
    {
        public List<Purchase> UpcomingPurchases { get; set; } = new();
        public List<Purchase> PastPurchases { get; set; } = new();
        public ProfileViewModel Profile { get; set; } = new();
        public List<OrganizerEventViewModel> MyEvents { get; set; } = new();
    }

    public class ProfileViewModel
    {
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? ProfileImagePath { get; set; }
    }

    public class OrganizerEventViewModel
    {
        public int EventId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int TicketsSold { get; set; } 
        public decimal TotalRevenue { get; set; }
        
    }
}