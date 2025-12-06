using Assignment1.Data;
using Assignment1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Linq;
using YourProjectName.Extensions;


namespace Assignment1.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CartController> _logger;
        private const string CartSessionKey = "ShoppingCart";

        public CartController(ApplicationDbContext context, ILogger<CartController> logger)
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

        private void SaveCart(Cart cart)
        {
            var cartJson = JsonConvert.SerializeObject(cart);
            HttpContext.Session.SetString(CartSessionKey, cartJson);
        }

        public IActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        [HttpPost]
        public IActionResult AddToCart(int eventId, int quantity = 1)
        {
            var evt = _context.Events
                .Include(e => e.Category)
                .FirstOrDefault(e => e.Id == eventId);

            if (evt == null || evt.AvailableTickets < quantity)
            {
                TempData["Error"] = "Unable to add tickets to cart.";
                return RedirectToAction("Index", "Events");
            }

            var cart = GetCart();
            
            var cartItem = new CartItem
            {
                EventId = evt.Id,
                EventTitle = evt.Title,
                EventDateTime = evt.DateTime,
                TicketPrice = evt.TicketPrice,
                Quantity = quantity,
                AvailableTickets = evt.AvailableTickets,
                CategoryName = evt.Category?.Name ?? ""
            };

            cart.AddItem(cartItem);
            SaveCart(cart);

            TempData["Success"] = $"{quantity} ticket(s) added to cart!";
            return RedirectToAction("Index", "Events");
        }

        // AJAX Add to Cart 
        [HttpPost]
        public async Task<IActionResult> AddToCartAjax(int eventId, int quantity = 1)
        {
            try
            {
                var evt = await _context.Events
                    .Include(e => e.Category)
                    .FirstOrDefaultAsync(e => e.Id == eventId);
        
                if (evt == null)
                {
                    return Json(new { success = false, message = "Event not found." });
                }
        
                if (evt.AvailableTickets < quantity)
                {
                    return Json(new { 
                        success = false, 
                        message = $"Only {evt.AvailableTickets} tickets available!" 
                    });
                }
        
                var cart = GetCart();
                
                var cartItem = new CartItem
                {
                    EventId = evt.Id,
                    EventTitle = evt.Title,
                    EventDateTime = evt.DateTime,
                    TicketPrice = evt.TicketPrice,
                    Quantity = quantity,
                    AvailableTickets = evt.AvailableTickets,
                    CategoryName = evt.Category?.Name ?? ""
                };
        
                cart.AddItem(cartItem);
                SaveCart(cart);
        
                // Calculate totals
                int totalItems = cart.TotalTickets;
                decimal totalPrice = cart.TotalCost;
                int ticketsLeft = evt.AvailableTickets;
        
                _logger.LogInformation("Item added to cart via AJAX: EventId={EventId}, Quantity={Quantity}", eventId, quantity);
        
                return Json(new { 
                    success = true,
                    cartCount = totalItems,
                    cartTotal = totalPrice,
                    ticketsLeft = ticketsLeft,
                    showWarning = ticketsLeft < 10,
                    message = $"{quantity} ticket(s) added to cart!"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding item to cart via AJAX");
                return Json(new { success = false, message = "An error occurred. Please try again." });
            }
        }
        // [HttpPost]
        // public IActionResult AddToCartAjax(int eventId, int quantity)
        // {
        //     // Load cart from session (same key as your normal AddToCart)
        //     var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
        //
        //     // Find event
        //     var evt = _context.Events
        //         .Include(e => e.Category)
        //         .FirstOrDefault(e => e.Id == eventId);
        //
        //     if (evt == null || evt.AvailableTickets < quantity)
        //     {
        //         return Json(new { success = false, message = "Not enough tickets available." });
        //     }
        //
        //     // Add or update item
        //     var existingItem = cart.FirstOrDefault(c => c.EventId == eventId);
        //     if (existingItem == null)
        //     {
        //         cart.Add(new CartItem
        //         {
        //             EventId = evt.Id,
        //             EventTitle = evt.Title,
        //             CategoryName = evt.Category?.Name ?? "Uncategorized",
        //             TicketPrice = evt.TicketPrice,
        //             Quantity = quantity
        //         });
        //     }
        //     else
        //     {
        //         existingItem.Quantity += quantity;
        //     }
        //
        //     // Save back to session
        //     HttpContext.Session.SetObjectAsJson("Cart", cart);
        //
        //     // Totals for UI
        //     var totalItems = cart.Sum(c => c.Quantity);
        //     var totalPrice = cart.Sum(c => c.Quantity * c.TicketPrice);
        //     var ticketsLeft = evt.AvailableTickets; // or calculate however you want
        //
        //     return Json(new {
        //         success = true,
        //         cartCount = totalItems,
        //         cartTotal = totalPrice,
        //         ticketsLeft = ticketsLeft,
        //         showWarning = ticketsLeft < 10,
        //         message = $"{quantity} ticket(s) added to cart!"
        //     });
        // }

        // NEW: Get cart count for navbar badge (Part 2 Requirement)
        [HttpGet]
        public IActionResult GetCartCount()
        {
            var cart = GetCart();
            int totalItems = cart.TotalTickets;
            return Json(new { count = totalItems });
        }

        public IActionResult RemoveFromCart(int eventId)
        {
            var cart = GetCart();
            cart.RemoveItem(eventId);
            SaveCart(cart);

            TempData["Success"] = "Item removed from cart.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int eventId, int quantity)
        {
            if (quantity < 1)
            {
                return RedirectToAction("RemoveFromCart", new { eventId });
            }

            var cart = GetCart();
            cart.UpdateQuantity(eventId, quantity);
            SaveCart(cart);

            return RedirectToAction("Index");
        }

        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove(CartSessionKey);
            TempData["Success"] = "Cart cleared.";
            return RedirectToAction("Index");
        }
        
    }
}