using System;
using System.Threading.Tasks;
using BookingMicroservice.API.Controllers;
using BookingMicroservice.Domain.Models;
using BookingMicroservice.EntityFramework;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BookingMicroservice.Tests
{
    public class BookingsControllerTests
    {
        private static BookingDbContextFactory CreateFactory()
        {
            var dbName = Guid.NewGuid().ToString();
            return new BookingDbContextFactory(o => o.UseInMemoryDatabase(dbName));
        }

        [Fact]
        public async Task GetAll_ReturnsSuccessResult()
        {
            var controller = new BookingsController(CreateFactory());
            var result = await controller.GetAll();
            Assert.NotNull(result.Value);
        }

        [Fact]
        public async Task Post_CreatesBooking_ReturnsCreated()
        {
            var controller = new BookingsController(CreateFactory());
            var booking = new Booking
            {
                ParentId = Guid.NewGuid(),
                CaregiverId = Guid.NewGuid(),
                ChildId = Guid.NewGuid(),
                StartTime = DateTime.UtcNow.AddHours(2),
                EndTime = DateTime.UtcNow.AddHours(6),
                ServiceType = BookingServiceType.HomeCare,
                PickupAddress = "123 Rue Test, Montréal"
            };

            var result = await controller.Post(booking);
            Assert.IsType<CreatedAtActionResult>(result.Result);
        }

        [Fact]
        public async Task Get_ReturnsNotFound_WhenBookingMissing()
        {
            var controller = new BookingsController(CreateFactory());
            var result = await controller.Get(Guid.NewGuid());
            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}
