using Assignment1.Data;
using Assignment1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Assignment1.Services;


namespace Assignment1.Controllers
{
    public class PurchasesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PurchasesController> _logger;
        private const string CartSessionKey = "ShoppingCart";

        public PurchasesController(ApplicationDbContext context, ILogger<PurchasesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private Cart GetCart()
        {
            var cartJson = HttpContext.Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(cartJson))
            {
                return new Cart();
            }
            return JsonConvert.DeserializeObject<Cart>(cartJson) ?? new Cart();
        }
        //Download Ticket
        [Authorize]
        public async Task<IActionResult> DownloadTicket(int id)
        {
            try
            {
                var purchase = await _context.Purchases
                    .Include(p => p.Event)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (purchase == null)
                {
                    return NotFound();
                }

                var pdfService = new PdfTicketService();
                var pdfBytes = pdfService.GenerateTicketPdf(purchase);

                var fileName = $"EventTix-Ticket-{purchase.TicketCode}.pdf";
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating PDF ticket for purchase: {PurchaseId}", id);
                return BadRequest("Could not generate ticket PDF.");
            }
        }

        // View all purchases
        [Authorize]
        public async Task<IActionResult> Index()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var userEmail = User.FindFirstValue(ClaimTypes.Email);

                var purchases = await _context.Purchases
                    .Include(p => p.Event)
                    .Where(p => p.UserId == userId || p.GuestEmail == userEmail)
                    .OrderByDescending(p => p.PurchaseDate)
                    .ToListAsync();
        
                return View(purchases);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading purchases");
                return View(new List<Purchase>());
            }
        }

        // Quick Buy - Single event purchase (GET)
        
        public async Task<IActionResult> QuickBuy(int eventId)
        {
            try
            {
                var evt = await _context.Events
                    .Include(e => e.Category)
                    .FirstOrDefaultAsync(e => e.Id == eventId);
                
                if (evt == null) return NotFound();
                
                ViewBag.Event = evt;
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading event for quick buy: {EventId}", eventId);
                return NotFound();
            }
        }

        // Quick Buy - Processes a single purchase
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickBuy(int eventId, string guestName, string guestEmail, int quantity)
        {
            try
            {
                var evt = await _context.Events
                    .Include(e => e.Category)
                    .FirstOrDefaultAsync(e => e.Id == eventId);
                
                if (evt == null) return NotFound("Event not found.");

                if (string.IsNullOrWhiteSpace(guestName) || string.IsNullOrWhiteSpace(guestEmail))
                {
                    ModelState.AddModelError("", "Please provide your name and email.");
                    ViewBag.Event = evt;
                    return View();
                }

                if (evt.AvailableTickets < quantity)
                {
                    ModelState.AddModelError("", "Not enough tickets available.");
                    ViewBag.Event = evt;
                    return View();
                }

                evt.AvailableTickets -= quantity;

                var userId = User.Identity?.IsAuthenticated == true 
                    ? User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty 
                    : string.Empty;

                var purchase = new Purchase
                {
                    GuestName = guestName,
                    GuestEmail = guestEmail,
                    EventId = eventId,
                    Quantity = quantity,
                    TotalCost = quantity * evt.TicketPrice,
                    PurchaseDate = DateTime.UtcNow,
                    UserId = userId,
                    TicketCode = GenerateTicketCode()
                };

                _context.Purchases.Add(purchase);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Quick purchase completed: PurchaseId={PurchaseId}, Event={EventTitle}", 
                    purchase.Id, evt.Title);

                return RedirectToAction("Confirmation", new { ids = purchase.Id.ToString() });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing quick buy");
                TempData["Error"] = "An error occurred while processing your purchase.";
                return RedirectToAction("QuickBuy", new { eventId });
            }
        }

        // Checkout from cart (GET)
        [HttpGet]
        [Authorize]
        public IActionResult Checkout()
        {
            var cart = GetCart();
            
            if (cart.Items.Count == 0)
            {
                TempData["Error"] = "Your cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            ViewBag.Cart = cart;
            return View();
        }

        // AJAX Checkout for Confirmation Modal
        [HttpPost]
[Authorize]
public async Task<IActionResult> CheckoutAjax(string guestName, string guestEmail)
{
    try
    {
        var cart = GetCart();
        
        // Get logged-in user info
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var userEmail = User.FindFirstValue(ClaimTypes.Email);
        var userName = User.Identity?.Name;

        // Use logged-in user's email if not provided
        if (string.IsNullOrWhiteSpace(guestEmail) && !string.IsNullOrWhiteSpace(userEmail))
        {
            guestEmail = userEmail;
        }
        
        if (string.IsNullOrWhiteSpace(guestName) && !string.IsNullOrWhiteSpace(userName))
        {
            guestName = userName;
        }

        if (string.IsNullOrWhiteSpace(guestName) || string.IsNullOrWhiteSpace(guestEmail))
        {
            return Json(new { success = false, message = "Please provide your name and email." });
        }
        
        if (cart.Items.Count == 0)
        {
            return Json(new { success = false, message = "Your cart is empty." });
        }

        var purchaseIds = new List<int>();

        foreach (var item in cart.Items)
        {
            var evt = await _context.Events.FindAsync(item.EventId);
            
            if (evt == null || evt.AvailableTickets < item.Quantity)
            {
                return Json(new { success = false, message = $"Not enough tickets for {item.EventTitle}." });
            }

            evt.AvailableTickets -= item.Quantity;

            var purchase = new Purchase
            {
                GuestName = guestName,
                GuestEmail = guestEmail,
                EventId = item.EventId,
                Quantity = item.Quantity,
                TotalCost = item.Subtotal,
                PurchaseDate = DateTime.UtcNow,
                UserId = userId,
                TicketCode = GenerateTicketCode()
            };

            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();
            
            purchaseIds.Add(purchase.Id);
            
            _logger.LogInformation("Purchase completed: PurchaseId={PurchaseId}, Event={EventTitle}", 
                purchase.Id, item.EventTitle);
        }

        HttpContext.Session.Remove(CartSessionKey);

        return Json(new { 
            success = true, 
            orderIds = string.Join(",", purchaseIds),
            totalAmount = cart.TotalCost,
            ticketCount = cart.TotalTickets
        });
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error during AJAX checkout");
        return Json(new { success = false, message = "An error occurred during checkout. Please try again." });
    }
}

        // Original Checkout (POST) - Keep for backward compatibility
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(string guestName, string guestEmail)
        {
            try
            {
                var cart = GetCart();
                
                if (string.IsNullOrWhiteSpace(guestName) || string.IsNullOrWhiteSpace(guestEmail))
                {
                    ModelState.AddModelError("", "Please provide your name and email.");
                    ViewBag.Cart = cart;
                    return View();
                }
                
                if (cart.Items.Count == 0)
                {
                    TempData["Error"] = "Your cart is empty.";
                    return RedirectToAction("Index", "Cart");
                }

                var purchaseIds = new List<int>();
                var userId = User.Identity?.IsAuthenticated == true 
                    ? User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty 
                    : string.Empty;

                foreach (var item in cart.Items)
                {
                    var evt = await _context.Events.FindAsync(item.EventId);
                    
                    if (evt == null || evt.AvailableTickets < item.Quantity)
                    {
                        TempData["Error"] = $"Not enough tickets for {item.EventTitle}.";
                        ViewBag.Cart = cart;
                        return View();
                    }

                    evt.AvailableTickets -= item.Quantity;

                    var purchase = new Purchase
                    {
                        GuestName = guestName,
                        GuestEmail = guestEmail,
                        EventId = item.EventId,
                        Quantity = item.Quantity,
                        TotalCost = item.Subtotal,
                        PurchaseDate = DateTime.UtcNow,
                        UserId = userId,
                        TicketCode = GenerateTicketCode()
                    };

                    _context.Purchases.Add(purchase);
                    await _context.SaveChangesAsync();
                    
                    purchaseIds.Add(purchase.Id);
                }

                HttpContext.Session.Remove(CartSessionKey);

                return RedirectToAction("Confirmation", new { ids = string.Join(",", purchaseIds) });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during checkout");
                TempData["Error"] = "An error occurred during checkout.";
                ViewBag.Cart = GetCart();
                return View();
            }
        }

        // Confirmation page (supports single or multiple purchases)
        public async Task<IActionResult> Confirmation(string ids)
        {
            try
            {
                if (string.IsNullOrEmpty(ids))
                {
                    return RedirectToAction("Index", "Events");
                }

                var idList = ids.Split(',').Select(int.Parse).ToList();
                
                var purchases = await _context.Purchases
                    .Include(p => p.Event)
                        .ThenInclude(e => e.Category)
                    .Where(p => idList.Contains(p.Id))
                    .ToListAsync();

                if (!purchases.Any())
                {
                    return NotFound();
                }

                return View(purchases);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading confirmation");
                return RedirectToAction("Index", "Events");
            }
        }

        // Helper method to generate unique ticket codes
        private string GenerateTicketCode()
        {
            return $"TKT-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()}";
        }
    }
}