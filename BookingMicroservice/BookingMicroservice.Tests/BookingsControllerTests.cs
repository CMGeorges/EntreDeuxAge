using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bogus;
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
        private readonly Faker<Booking> _faker;

        public BookingsControllerTests()
        {
            _faker = new Faker<Booking>()
                .RuleFor(b => b.Id, f => f.Random.Guid())
                .RuleFor(b => b.ParentId, f => f.Random.Guid())
                .RuleFor(b => b.CaregiverId, f => f.Random.Guid())
                .RuleFor(b => b.ChildId, f => f.Random.Guid())
                .RuleFor(b => b.StartTime, f => f.Date.Future())
                .RuleFor(b => b.EndTime, (f, b) => b.StartTime.AddHours(f.Random.Int(2, 8)))
                .RuleFor(b => b.ServiceType, f => f.PickRandom<BookingServiceType>())
                .RuleFor(b => b.Status, f => f.PickRandom<BookingStatus>())
                .RuleFor(b => b.PickupAddress, f => f.Address.FullAddress())
                .RuleFor(b => b.ParentNotes, f => f.Lorem.Sentence())
                .RuleFor(b => b.TotalAmount, f => f.Random.Decimal(20, 200))
                .RuleFor(b => b.IsEmergencyBooking, f => f.Random.Bool())
                .RuleFor(b => b.CreatedAt, f => f.Date.Recent());
        }

        private (BookingsController controller, BookingDbContextFactory factory) Create()
        {
            var dbName = Guid.NewGuid().ToString();
            Action<DbContextOptionsBuilder> config = o => o.UseInMemoryDatabase(dbName);
            var factory = new BookingDbContextFactory(config);
            return (new BookingsController(factory), factory);
        }

        // ── GetAll ────────────────────────────────────────────────────────────

        [Fact]
        public async Task GetAll_ReturnsEmptyList_WhenNoBookings()
        {
            var (controller, _) = Create();
            var result = await controller.GetAll();
            Assert.NotNull(result.Value);
            Assert.Empty(result.Value);
        }

        [Fact]
        public async Task GetAll_ReturnsAllBookings()
        {
            var (controller, factory) = Create();
            var bookings = Enumerable.Range(0, 6).Select(_ => _faker.Generate()).ToList();
            var ctx = factory.CreateDbContext();
            ctx.Bookings.AddRange(bookings);
            await ctx.SaveChangesAsync();

            var result = await controller.GetAll();
            Assert.Equal(6, result.Value.Count());
        }

        // ── Get by ID ─────────────────────────────────────────────────────────

        [Fact]
        public async Task Get_ReturnsBooking_WhenFound()
        {
            var (controller, factory) = Create();
            var booking = _faker.Generate();
            var ctx = factory.CreateDbContext();
            ctx.Bookings.Add(booking);
            await ctx.SaveChangesAsync();

            var result = await controller.Get(booking.Id);
            Assert.Equal(booking.ServiceType, result.Value.ServiceType);
            Assert.Equal(booking.PickupAddress, result.Value.PickupAddress);
        }

        [Fact]
        public async Task Get_Returns404_WhenNotFound()
        {
            var (controller, _) = Create();
            var result = await controller.Get(Guid.NewGuid());
            Assert.IsType<NotFoundResult>(result.Result);
        }

        // ── Get by Parent ─────────────────────────────────────────────────────

        [Fact]
        public async Task GetByParent_ReturnsOnlyParentsBookings()
        {
            var (controller, factory) = Create();
            var parentId = Guid.NewGuid();
            var mine = Enumerable.Range(0, 4)
                .Select(_ => _faker.RuleFor(b => b.ParentId, parentId).Generate()).ToList();
            var others = Enumerable.Range(0, 3).Select(_ => _faker.Generate()).ToList();

            var ctx = factory.CreateDbContext();
            ctx.Bookings.AddRange(mine);
            ctx.Bookings.AddRange(others);
            await ctx.SaveChangesAsync();

            var result = await controller.GetByParent(parentId);
            Assert.Equal(4, result.Value.Count());
            Assert.All(result.Value, b => Assert.Equal(parentId, b.ParentId));
        }

        [Fact]
        public async Task GetByParent_ReturnsEmpty_WhenNoBookingsForParent()
        {
            var (controller, _) = Create();
            var result = await controller.GetByParent(Guid.NewGuid());
            Assert.Empty(result.Value);
        }

        // ── Get by Caregiver ──────────────────────────────────────────────────

        [Fact]
        public async Task GetByCaregiver_ReturnsOnlyCaregiverBookings()
        {
            var (controller, factory) = Create();
            var caregiverId = Guid.NewGuid();
            var mine = Enumerable.Range(0, 3)
                .Select(_ => _faker.RuleFor(b => b.CaregiverId, caregiverId).Generate()).ToList();
            var others = Enumerable.Range(0, 2).Select(_ => _faker.Generate()).ToList();

            var ctx = factory.CreateDbContext();
            ctx.Bookings.AddRange(mine);
            ctx.Bookings.AddRange(others);
            await ctx.SaveChangesAsync();

            var result = await controller.GetByCaregiver(caregiverId);
            Assert.Equal(3, result.Value.Count());
            Assert.All(result.Value, b => Assert.Equal(caregiverId, b.CaregiverId));
        }

        [Fact]
        public async Task GetByCaregiver_ReturnsEmpty_WhenNone()
        {
            var (controller, _) = Create();
            var result = await controller.GetByCaregiver(Guid.NewGuid());
            Assert.Empty(result.Value);
        }

        // ── Post ──────────────────────────────────────────────────────────────

        [Fact]
        public async Task Post_CreatesBooking_Returns201()
        {
            var (controller, _) = Create();
            var booking = _faker.Ignore(b => b.Id).Generate();

            var result = await controller.Post(booking);
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(201, created.StatusCode);
            var value = Assert.IsType<Booking>(created.Value);
            Assert.NotEqual(Guid.Empty, value.Id);
            Assert.Equal(BookingStatus.Pending, value.Status);
        }

        [Fact]
        public async Task Post_ForcesStatusToPending()
        {
            var (controller, factory) = Create();
            var booking = _faker.Ignore(b => b.Id)
                .RuleFor(b => b.Status, BookingStatus.Completed)
                .Generate();

            await controller.Post(booking);

            var saved = await factory.CreateDbContext().Bookings
                .FirstOrDefaultAsync(b => b.ParentId == booking.ParentId);
            Assert.Equal(BookingStatus.Pending, saved.Status);
        }

        [Theory]
        [InlineData(BookingServiceType.HomeCare)]
        [InlineData(BookingServiceType.TransportToSchool)]
        [InlineData(BookingServiceType.BridgeCare)]
        [InlineData(BookingServiceType.NightCare)]
        [InlineData(BookingServiceType.FullDay)]
        public async Task Post_AcceptsAllServiceTypes(BookingServiceType serviceType)
        {
            var (controller, _) = Create();
            var booking = _faker.Ignore(b => b.Id)
                .RuleFor(b => b.ServiceType, serviceType)
                .Generate();

            var result = await controller.Post(booking);
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var value = Assert.IsType<Booking>(created.Value);
            Assert.Equal(serviceType, value.ServiceType);
        }

        [Fact]
        public async Task Post_SetsCreatedAt()
        {
            var (controller, factory) = Create();
            var booking = _faker.Ignore(b => b.Id).Generate();
            var before = DateTime.UtcNow;
            await controller.Post(booking);
            var after = DateTime.UtcNow;

            var saved = await factory.CreateDbContext().Bookings
                .FirstOrDefaultAsync(b => b.ParentId == booking.ParentId);
            Assert.InRange(saved.CreatedAt, before.AddSeconds(-1), after.AddSeconds(1));
        }

        // ── Update ────────────────────────────────────────────────────────────

        [Fact]
        public async Task Update_Returns204_WhenSuccessful()
        {
            var (controller, factory) = Create();
            var booking = _faker.Generate();
            var ctx = factory.CreateDbContext();
            ctx.Bookings.Add(booking);
            await ctx.SaveChangesAsync();

            booking.ParentNotes = "Enfant allergique aux arachides.";
            booking.PickupAddress = "456 Nouvelle Rue, Laval";
            var result = await controller.Update(booking.Id, booking);
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Update_Returns400_WhenIdMismatch()
        {
            var (controller, _) = Create();
            var booking = _faker.Generate();
            var result = await controller.Update(Guid.NewGuid(), booking);
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task Update_Returns404_WhenBookingNotFound()
        {
            var (controller, _) = Create();
            var booking = _faker.Generate();
            var result = await controller.Update(booking.Id, booking);
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Update_PersistsChanges()
        {
            var (controller, factory) = Create();
            var booking = _faker.Generate();
            var ctx = factory.CreateDbContext();
            ctx.Bookings.Add(booking);
            await ctx.SaveChangesAsync();

            booking.ParentNotes = "Note modifiée";
            booking.IsEmergencyBooking = true;
            booking.TotalAmount = 150.00m;
            await controller.Update(booking.Id, booking);

            var updated = await factory.CreateDbContext().Bookings.FindAsync(booking.Id);
            Assert.Equal("Note modifiée", updated.ParentNotes);
            Assert.True(updated.IsEmergencyBooking);
            Assert.Equal(150.00m, updated.TotalAmount);
        }

        // ── UpdateStatus ──────────────────────────────────────────────────────

        [Fact]
        public async Task UpdateStatus_Returns204_WhenSuccessful()
        {
            var (controller, factory) = Create();
            var booking = _faker
                .RuleFor(b => b.Status, BookingStatus.Pending)
                .Generate();
            var ctx = factory.CreateDbContext();
            ctx.Bookings.Add(booking);
            await ctx.SaveChangesAsync();

            var result = await controller.UpdateStatus(booking.Id, BookingStatus.Confirmed);
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task UpdateStatus_Returns404_WhenBookingNotFound()
        {
            var (controller, _) = Create();
            var result = await controller.UpdateStatus(Guid.NewGuid(), BookingStatus.Confirmed);
            Assert.IsType<NotFoundResult>(result);
        }

        [Theory]
        [InlineData(BookingStatus.Confirmed)]
        [InlineData(BookingStatus.InProgress)]
        [InlineData(BookingStatus.Completed)]
        [InlineData(BookingStatus.Cancelled)]
        public async Task UpdateStatus_SetsCorrectStatus(BookingStatus targetStatus)
        {
            var (controller, factory) = Create();
            var booking = _faker
                .RuleFor(b => b.Status, BookingStatus.Pending)
                .Generate();
            var ctx = factory.CreateDbContext();
            ctx.Bookings.Add(booking);
            await ctx.SaveChangesAsync();

            await controller.UpdateStatus(booking.Id, targetStatus);

            var updated = await factory.CreateDbContext().Bookings.FindAsync(booking.Id);
            Assert.Equal(targetStatus, updated.Status);
        }

        // ── Delete ────────────────────────────────────────────────────────────

        [Fact]
        public async Task Delete_Returns204_WhenSuccessful()
        {
            var (controller, factory) = Create();
            var booking = _faker.Generate();
            var ctx = factory.CreateDbContext();
            ctx.Bookings.Add(booking);
            await ctx.SaveChangesAsync();

            var result = await controller.Delete(booking.Id);
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_Returns404_WhenNotFound()
        {
            var (controller, _) = Create();
            var result = await controller.Delete(Guid.NewGuid());
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_RemovesBookingFromDb()
        {
            var (controller, factory) = Create();
            var booking = _faker.Generate();
            var ctx = factory.CreateDbContext();
            ctx.Bookings.Add(booking);
            await ctx.SaveChangesAsync();

            await controller.Delete(booking.Id);

            var deleted = await factory.CreateDbContext().Bookings.FindAsync(booking.Id);
            Assert.Null(deleted);
        }
    }
}
