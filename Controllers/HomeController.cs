using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Assignment1.Data;
using Assignment1.Models;

namespace Assignment1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Get all upcoming events with their categories
                var events = await _context.Events
                    .Include(e => e.Category)
                    .Where(e => e.DateTime >= DateTime.UtcNow)
                    .OrderBy(e => e.DateTime)
                    .ToListAsync();

                return View(events);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading events on homepage");
                return View(new List<Event>());
            }
        }

        // AJAX endpoint for live search (Part 2 Requirement)
        [HttpGet]
        public async Task<IActionResult> SearchEvents(string searchTerm)
        {
            try
            {
                IQueryable<Event> query = _context.Events
                    .Include(e => e.Category)
                    .Where(e => e.DateTime >= DateTime.UtcNow);

                // Apply search filter if search term is provided
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    searchTerm = searchTerm.ToLower();
                    query = query.Where(e => 
                        e.Title.ToLower().Contains(searchTerm) || 
                        e.Category.Name.ToLower().Contains(searchTerm));
                }

                var events = await query
                    .OrderBy(e => e.DateTime)
                    .ToListAsync();

                return PartialView("_EventPartial", events);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching events with term: {SearchTerm}", searchTerm);
                return PartialView("_EventPartial", new List<Event>());
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}