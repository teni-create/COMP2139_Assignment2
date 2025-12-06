using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using Assignment1.Controllers;
using Assignment1.Data;
using Microsoft.EntityFrameworkCore;

namespace Assignment1.Tests
{
    public class HomeControllerTests
    {
        private ApplicationDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "HomeControllerTestsDB")
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public void Index_Returns_View()
        {
            var context = GetDbContext();

            // NEW: Mock logger
            var loggerMock = new Mock<ILogger<HomeController>>();

            var controller = new HomeController(context, loggerMock.Object);

            var result = controller.Index();

            Assert.NotNull(result);
        }

        [Fact]
        public void Privacy_Returns_View()
        {
            var context = GetDbContext();

            // NEW: Mock logger
            var loggerMock = new Mock<ILogger<HomeController>>();

            var controller = new HomeController(context, loggerMock.Object);

            var result = controller.Privacy();

            Assert.NotNull(result);
        }
    }
}