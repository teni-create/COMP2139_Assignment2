using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Assignment1.Data;

namespace Assignment1.Controllers
{
    // [Authorize(Roles = "Organizer,Admin")]
    public class AnalyticsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AnalyticsController> _logger;

        public AnalyticsController(ApplicationDbContext context, ILogger<AnalyticsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult MyAnalytics()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetSalesByCategory()
        {
            try
            {
                var salesData = await _context.Purchases
                    .Include(p => p.Event)
                        .ThenInclude(e => e.Category)
                    .Where(p => p.Event != null && p.Event.Category != null)
                    .GroupBy(p => p.Event.Category.Name)
                    .Select(g => new {
                        category = g.Key,
                        totalSales = g.Sum(p => p.TotalCost),
                        ticketsSold = g.Sum(p => p.Quantity)
                    })
                    .ToListAsync();

                return Json(salesData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sales by category");
                return Json(new { error = "Failed to load data" });
            }
        }

        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> GetMonthlyRevenue()
        {
            try
            {
                var revenueData = await _context.Purchases
                    .Include(p => p.Event)
                    .GroupBy(p => new { p.PurchaseDate.Year, p.PurchaseDate.Month })
                    .Select(g => new {
                        year = g.Key.Year,
                        month = g.Key.Month,
                        revenue = g.Sum(p => p.TotalCost),
                        ticketsSold = g.Sum(p => p.Quantity)
                    })
                    .OrderBy(x => x.year)
                    .ThenBy(x => x.month)
                    .ToListAsync();

                // Format for Chart.js
                var formattedData = revenueData.Select(r => new {
                    month = $"{r.year}-{r.month:D2}",
                    revenue = r.revenue,
                    ticketsSold = r.ticketsSold
                }).ToList();

                return Json(formattedData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching monthly revenue");
                return Json(new List<object>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTopEvents()
        {
            try
            {
                var topEvents = await _context.Purchases
                    .Include(p => p.Event)
                    .Where(p => p.Event != null)
                    .GroupBy(p => new { p.Event.Id, p.Event.Title })
                    .Select(g => new {
                        eventId = g.Key.Id,
                        eventName = g.Key.Title,
                        ticketsSold = g.Sum(p => p.Quantity),
                        totalRevenue = g.Sum(p => p.TotalCost)
                    })
                    .OrderByDescending(x => x.ticketsSold)
                    .Take(5)
                    .ToListAsync();

                return Json(topEvents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching top events");
                return Json(new { error = "Failed to load data" });
            }
        }
    }
}