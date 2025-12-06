using Assignment1.Models;
using Xunit;

namespace Assignment1.Tests
{
    public class CartTests
    {
        [Fact]
        public void Cart_StartsWithZeroItems()
        {
            var cart = new Cart();

            Assert.Empty(cart.Items);
        }

        [Fact]
        public void Cart_AddItem_IncreasesCount()
        {
            var cart = new Cart();

            cart.AddItem(new CartItem
            {
                EventId = 1,
                Quantity = 1,
                TicketPrice = 20  // ← CHANGED from Price to TicketPrice
            });

            Assert.Single(cart.Items);
        }

        [Fact]
        public void Cart_TotalPrice_CalculatesCorrectly()
        {
            var cart = new Cart();

            cart.Items.Add(new CartItem
            {
                TicketPrice = 10,  // ← CHANGED from Price to TicketPrice
                Quantity = 2
            });

            cart.Items.Add(new CartItem
            {
                TicketPrice = 5,  // ← CHANGED from Price to TicketPrice
                Quantity = 2
            });

            var total = cart.GetTotalPrice();

            Assert.Equal(30, total);  
        }
    }
}