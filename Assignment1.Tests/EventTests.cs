using Assignment1.Models;
using Xunit;

namespace Assignment1.Tests
{
    public class EventTests
    {
        [Fact]
        public void Event_DefaultAvailableTickets_EqualsCapacity()
        {
            var ev = new Event
            {
                Capacity = 100
            };

            Assert.Equal(100, ev.AvailableTickets);
        }

        [Fact]
        public void Event_ReducingTickets_DecreasesAvailableTickets()
        {
            var ev = new Event
            {
                Capacity = 50,
                AvailableTickets = 50
            };

            ev.AvailableTickets -= 5;

            Assert.Equal(45, ev.AvailableTickets);
        }

        [Fact]
        public void Event_Title_ShouldNotBeNull()
        {
            var ev = new Event
            {
                Title = "Concert"
            };

            Assert.NotNull(ev.Title);
        }
    }
}