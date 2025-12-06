using Assignment1.Data;
using Assignment1.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment1.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EventsController> _logger;

        public EventsController(ApplicationDbContext context, ILogger<EventsController> logger)
        {
            _context = context;
            _logger = logger;
        }
        
        // Public - anyone can view events
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            try
            {
                var events = await _context.Events
                    .Include(e => e.Category)
                    .OrderBy(e => e.DateTime)
                    .ToListAsync();
                
                ViewBag.Categories = await _context.Categories.ToListAsync();
                return View(events);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading events");
                return View(new List<Event>());
            }
        }

        // Public - anyone can search
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Search(string? title, int? categoryId, string? sortBy)
        {
            try
            {
                var query = _context.Events.Include(e => e.Category).AsQueryable();
                bool searchPerformed = !string.IsNullOrWhiteSpace(title);
        
                // Filter by title
                if (searchPerformed)
                {
                    title = title.ToLower();
                    query = query.Where(e => e.Title.ToLower().Contains(title));
                }
      
                // Filter by category
                if (categoryId.HasValue)
                {
                    query = query.Where(e => e.CategoryId == categoryId.Value);
                }
        
                // Sort
                query = sortBy switch
                {
                    "title" => query.OrderBy(e => e.Title),
                    "price" => query.OrderBy(e => e.TicketPrice),
                    "date" => query.OrderBy(e => e.DateTime),
                    _ => query.OrderBy(e => e.DateTime) 
                };
        
                var results = await query.ToListAsync();
                ViewBag.SearchTitle = title;
                ViewBag.SelectedCategoryId = categoryId;
                ViewBag.SelectedSortBy = sortBy; 
                ViewBag.Categories = await _context.Categories.ToListAsync();
                ViewData["SearchPerformed"] = searchPerformed;

                return View("Index", results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching events");
                return View("Index", new List<Event>());
            }
        }

        // Only Admins and Organizers can create/edit/delete
        [Authorize(Roles = "Admin,Organizer")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Organizer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event newEvent)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    newEvent.DateTime = DateTime.SpecifyKind(newEvent.DateTime, DateTimeKind.Utc);
                    
                    _context.Events.Add(newEvent);
                    await _context.SaveChangesAsync();
                    
                    _logger.LogInformation("Event created: {EventTitle}", newEvent.Title);
                    return RedirectToAction("Index");
                }
                
                ViewBag.Categories = await _context.Categories.ToListAsync();
                return View(newEvent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating event");
                ModelState.AddModelError("", "An error occurred while creating the event.");
                ViewBag.Categories = await _context.Categories.ToListAsync();
                return View(newEvent);
            }
        }

        [Authorize(Roles = "Admin,Organizer")]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var evt = await _context.Events.FindAsync(id);
                if (evt == null) return NotFound();
                
                ViewBag.Categories = await _context.Categories.ToListAsync();
                return View(evt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading event for edit: {EventId}", id);
                return NotFound();
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Organizer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Event updatedEvent)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    updatedEvent.DateTime = DateTime.SpecifyKind(updatedEvent.DateTime, DateTimeKind.Utc);

                    _context.Events.Update(updatedEvent);
                    await _context.SaveChangesAsync();
                    
                    _logger.LogInformation("Event updated: {EventId}", updatedEvent.Id);
                    return RedirectToAction("Index");
                }
                
                ViewBag.Categories = await _context.Categories.ToListAsync();
                return View(updatedEvent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating event: {EventId}", updatedEvent.Id);
                ModelState.AddModelError("", "An error occurred while updating the event.");
                ViewBag.Categories = await _context.Categories.ToListAsync();
                return View(updatedEvent);
            }
        }
        
        [Authorize(Roles = "Admin,Organizer")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var evt = await _context.Events
                    .Include(e => e.Category)
                    .FirstOrDefaultAsync(e => e.Id == id);
            
                if (evt == null) return NotFound();
            
                return View(evt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading event for delete: {EventId}", id);
                return NotFound();
            }
        }

        [HttpPost]
        [ActionName("Delete")]
        [Authorize(Roles = "Admin,Organizer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var evt = await _context.Events.FindAsync(id);
                if (evt == null) return NotFound();
            
                _context.Events.Remove(evt);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Event deleted: {EventId}", id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting event: {EventId}", id);
                TempData["Error"] = "An error occurred while deleting the event.";
                return RedirectToAction("Index");
            }
        }
    }
}