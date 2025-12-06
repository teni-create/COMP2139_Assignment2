using Assignment1.Data;
using Assignment1.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment1.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public DashboardController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment env)
    {
        _context = context;
        _userManager = userManager;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        var userId = user.Id;
        var userEmail = user.Email;  // ← ADD THIS
        var now = DateTime.UtcNow;

        // Show purchases by UserId OR GuestEmail
        var upcoming = await _context.Purchases
            .Include(p => p.Event)
            .Where(p => (p.UserId == userId || p.GuestEmail == userEmail) 
                        && p.Event != null 
                        && p.Event.DateTime >= now)
            .ToListAsync();

        var past = await _context.Purchases
            .Include(p => p.Event)
            .Where(p => (p.UserId == userId || p.GuestEmail == userEmail) 
                        && p.Event != null 
                        && p.Event.DateTime < now)
            .ToListAsync();

        var model = new DashboardViewModel
        {
            UpcomingPurchases = upcoming,
            PastPurchases = past,
            Profile = new ProfileViewModel
            {
                FullName = user.FullName,
                Phone = user.Phone,
                ProfileImagePath = user.ProfilePicturePath
            },
            MyEvents = new List<OrganizerEventViewModel>()
        };

        // Organizer area
        if (await _userManager.IsInRoleAsync(user, "Organizer") || await _userManager.IsInRoleAsync(user, "Admin"))
        {
            var myEvents = await _context.Events
                .Where(e => e.OrganizerId == userId)
                .ToListAsync();

            var eventIds = myEvents.Select(e => e.Id).ToList();

            var purchases = await _context.Purchases
                .Where(p => eventIds.Contains(p.EventId))
                .ToListAsync();

            model.MyEvents = myEvents.Select(e => new OrganizerEventViewModel
            {
                EventId = e.Id,
                Name = e.Title,
                Date = e.DateTime,
                TicketsSold = purchases.Where(p => p.EventId == e.Id).Sum(p => p.Quantity),
                TotalRevenue = purchases.Where(p => p.EventId == e.Id).Sum(p => p.TotalCost)
            }).ToList();
        }

        return View(model);
    }
    
    
    [HttpPost]
    public async Task<IActionResult> UpdateProfile(
        [Bind(Prefix = "Profile")] ProfileViewModel model,
        IFormFile? profileImage)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        user.FullName = model.FullName;
        user.Phone = model.Phone;

        if (profileImage != null && profileImage.Length > 0)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(profileImage.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await profileImage.CopyToAsync(stream);
            }

            user.ProfilePicturePath = "/uploads/" + fileName;
        }

        await _userManager.UpdateAsync(user);

        return RedirectToAction("Index");
    }
    [HttpPost]
    public async Task<IActionResult> RatePurchase(int purchaseId, int rating)
    {
        var userId = _userManager.GetUserId(User);
        var purchase = await _context.Purchases
            .FirstOrDefaultAsync(p => p.Id == purchaseId && p.UserId == userId);

        if (purchase == null) return NotFound();

        purchase.Rating = rating;
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }
}