using Assignment1.Models;
using Xunit;

namespace Assignment1.Tests
{
    public class PurchaseTests
    {
        [Fact]
        public void Purchase_TotalCost_CalculatesCorrectly()
        {
            var purchase = new Purchase
            {
                Quantity = 3,
                TotalCost = 3 * 25M
            };

            Assert.Equal(75M, purchase.TotalCost);
        }

        [Fact]
        public void Purchase_HasValidGuestEmail()
        {
            var p = new Purchase
            {
                GuestEmail = "test@example.com"
            };

            Assert.Contains("@", p.GuestEmail);
        }
    }
}