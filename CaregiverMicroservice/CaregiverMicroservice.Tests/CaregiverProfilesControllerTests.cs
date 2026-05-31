using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bogus;
using CaregiverMicroservice.API.Controllers;
using CaregiverMicroservice.Domain.Models;
using CaregiverMicroservice.EntityFramework;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CaregiverMicroservice.Tests
{
    public class CaregiverProfilesControllerTests
    {
        private readonly Faker<CaregiverProfile> _faker;

        public CaregiverProfilesControllerTests()
        {
            _faker = new Faker<CaregiverProfile>()
                .RuleFor(p => p.Id, f => f.Random.Guid())
                .RuleFor(p => p.UserId, f => f.Random.Guid())
                .RuleFor(p => p.BackgroundCheckStatus, f => f.PickRandom<VerificationStatus>())
                .RuleFor(p => p.RcpCertified, f => f.Random.Bool())
                .RuleFor(p => p.RcpExpiryDate, f => f.Date.Future())
                .RuleFor(p => p.FirstAidCertified, f => f.Random.Bool())
                .RuleFor(p => p.FirstAidExpiryDate, f => f.Date.Future())
                .RuleFor(p => p.ChildcareCertified, f => f.Random.Bool())
                .RuleFor(p => p.HourlyRate, f => f.Random.Decimal(12, 45))
                .RuleFor(p => p.OfferedServices, _ => "HomeCare,NightCare")
                .RuleFor(p => p.Availability, _ => "{}")
                .RuleFor(p => p.Bio, f => f.Lorem.Paragraph())
                .RuleFor(p => p.Languages, _ => "Français, Anglais")
                .RuleFor(p => p.Rating, f => Math.Round(f.Random.Double(1, 5), 1))
                .RuleFor(p => p.ReviewCount, f => f.Random.Int(0, 200))
                .RuleFor(p => p.HasVehicle, f => f.Random.Bool())
                .RuleFor(p => p.CoverageArea, _ => "Montréal, H2X")
                .RuleFor(p => p.IsActive, f => f.Random.Bool())
                .RuleFor(p => p.CreatedAt, f => f.Date.Recent());
        }

        private (CaregiverProfilesController controller, CaregiverDbContextFactory factory) Create()
        {
            var dbName = Guid.NewGuid().ToString();
            Action<DbContextOptionsBuilder> config = o => o.UseInMemoryDatabase(dbName);
            var factory = new CaregiverDbContextFactory(config);
            return (new CaregiverProfilesController(factory), factory);
        }

        // ── GetAll ────────────────────────────────────────────────────────────

        [Fact]
        public async Task GetAll_ReturnsEmptyList_WhenNoProfiles()
        {
            var (controller, _) = Create();
            var result = await controller.GetAll();
            Assert.NotNull(result.Value);
            Assert.Empty(result.Value);
        }

        [Fact]
        public async Task GetAll_ReturnsAllProfiles()
        {
            var (controller, factory) = Create();
            var profiles = Enumerable.Range(0, 4).Select(_ => _faker.Generate()).ToList();
            var ctx = factory.CreateDbContext();
            ctx.CaregiverProfiles.AddRange(profiles);
            await ctx.SaveChangesAsync();

            var result = await controller.GetAll();
            Assert.Equal(4, result.Value.Count());
        }

        // ── Get by ID ─────────────────────────────────────────────────────────

        [Fact]
        public async Task Get_ReturnsProfile_WhenFound()
        {
            var (controller, factory) = Create();
            var profile = _faker.Generate();
            var ctx = factory.CreateDbContext();
            ctx.CaregiverProfiles.Add(profile);
            await ctx.SaveChangesAsync();

            var result = await controller.Get(profile.Id);
            Assert.Equal(profile.Bio, result.Value.Bio);
            Assert.Equal(profile.HourlyRate, result.Value.HourlyRate);
        }

        [Fact]
        public async Task Get_Returns404_WhenNotFound()
        {
            var (controller, _) = Create();
            var result = await controller.Get(Guid.NewGuid());
            Assert.IsType<NotFoundResult>(result.Result);
        }

        // ── Get by User ───────────────────────────────────────────────────────

        [Fact]
        public async Task GetByUser_ReturnsProfile_WhenFound()
        {
            var (controller, factory) = Create();
            var userId = Guid.NewGuid();
            var profile = _faker.RuleFor(p => p.UserId, userId).Generate();
            var ctx = factory.CreateDbContext();
            ctx.CaregiverProfiles.Add(profile);
            await ctx.SaveChangesAsync();

            var result = await controller.GetByUser(userId);
            Assert.Equal(userId, result.Value.UserId);
        }

        [Fact]
        public async Task GetByUser_Returns404_WhenNotFound()
        {
            var (controller, _) = Create();
            var result = await controller.GetByUser(Guid.NewGuid());
            Assert.IsType<NotFoundResult>(result.Result);
        }

        // ── GetApproved ───────────────────────────────────────────────────────

        [Fact]
        public async Task GetApproved_ReturnsOnlyApprovedAndActive()
        {
            var (controller, factory) = Create();
            var approved = _faker
                .RuleFor(p => p.BackgroundCheckStatus, VerificationStatus.Approved)
                .RuleFor(p => p.IsActive, true)
                .Generate(3);
            var pending = _faker
                .RuleFor(p => p.BackgroundCheckStatus, VerificationStatus.Pending)
                .RuleFor(p => p.IsActive, true)
                .Generate(2);
            var approvedInactive = _faker
                .RuleFor(p => p.BackgroundCheckStatus, VerificationStatus.Approved)
                .RuleFor(p => p.IsActive, false)
                .Generate(1);

            var ctx = factory.CreateDbContext();
            ctx.CaregiverProfiles.AddRange(approved);
            ctx.CaregiverProfiles.AddRange(pending);
            ctx.CaregiverProfiles.AddRange(approvedInactive);
            await ctx.SaveChangesAsync();

            var result = await controller.GetApproved();
            Assert.Equal(3, result.Value.Count());
            Assert.All(result.Value, p =>
            {
                Assert.Equal(VerificationStatus.Approved, p.BackgroundCheckStatus);
                Assert.True(p.IsActive);
            });
        }

        [Fact]
        public async Task GetApproved_ReturnsEmpty_WhenNoneApproved()
        {
            var (controller, factory) = Create();
            var pending = _faker
                .RuleFor(p => p.BackgroundCheckStatus, VerificationStatus.Pending)
                .Generate(3);
            var ctx = factory.CreateDbContext();
            ctx.CaregiverProfiles.AddRange(pending);
            await ctx.SaveChangesAsync();

            var result = await controller.GetApproved();
            Assert.Empty(result.Value);
        }

        // ── Post ──────────────────────────────────────────────────────────────

        [Fact]
        public async Task Post_CreatesProfile_Returns201()
        {
            var (controller, _) = Create();
            var profile = _faker.Ignore(p => p.Id).Generate();

            var result = await controller.Post(profile);
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(201, created.StatusCode);
            var value = Assert.IsType<CaregiverProfile>(created.Value);
            Assert.NotEqual(Guid.Empty, value.Id);
            Assert.Equal(profile.UserId, value.UserId);
        }

        [Fact]
        public async Task Post_PersistsAllCertificationFields()
        {
            var (controller, factory) = Create();
            var profile = _faker.Ignore(p => p.Id)
                .RuleFor(p => p.RcpCertified, true)
                .RuleFor(p => p.FirstAidCertified, true)
                .RuleFor(p => p.HasVehicle, true)
                .Generate();

            await controller.Post(profile);

            var saved = await factory.CreateDbContext().CaregiverProfiles
                .FirstOrDefaultAsync(p => p.UserId == profile.UserId);
            Assert.True(saved.RcpCertified);
            Assert.True(saved.FirstAidCertified);
            Assert.True(saved.HasVehicle);
            Assert.Equal(profile.HourlyRate, saved.HourlyRate);
        }

        // ── Update ────────────────────────────────────────────────────────────

        [Fact]
        public async Task Update_Returns204_WhenSuccessful()
        {
            var (controller, factory) = Create();
            var profile = _faker.Generate();
            var ctx = factory.CreateDbContext();
            ctx.CaregiverProfiles.Add(profile);
            await ctx.SaveChangesAsync();

            profile.HourlyRate = 30.00m;
            profile.Bio = "Nouvelle bio mise à jour.";
            var result = await controller.Update(profile.Id, profile);
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Update_Returns400_WhenIdMismatch()
        {
            var (controller, _) = Create();
            var profile = _faker.Generate();
            var result = await controller.Update(Guid.NewGuid(), profile);
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task Update_Returns404_WhenProfileNotFound()
        {
            var (controller, _) = Create();
            var profile = _faker.Generate();
            var result = await controller.Update(profile.Id, profile);
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Update_PersistsChanges()
        {
            var (controller, factory) = Create();
            var profile = _faker.Generate();
            var ctx = factory.CreateDbContext();
            ctx.CaregiverProfiles.Add(profile);
            await ctx.SaveChangesAsync();

            profile.HourlyRate = 99.99m;
            profile.Languages = "Français, Anglais, Espagnol";
            await controller.Update(profile.Id, profile);

            var updated = await factory.CreateDbContext().CaregiverProfiles.FindAsync(profile.Id);
            Assert.Equal(99.99m, updated.HourlyRate);
            Assert.Equal("Français, Anglais, Espagnol", updated.Languages);
        }

        // ── Verify ────────────────────────────────────────────────────────────

        [Fact]
        public async Task Verify_Approve_SetsStatusAndDate()
        {
            var (controller, factory) = Create();
            var profile = _faker
                .RuleFor(p => p.BackgroundCheckStatus, VerificationStatus.Pending)
                .RuleFor(p => p.BackgroundCheckDate, (DateTime?)null)
                .Generate();
            var ctx = factory.CreateDbContext();
            ctx.CaregiverProfiles.Add(profile);
            await ctx.SaveChangesAsync();

            var result = await controller.Verify(profile.Id, VerificationStatus.Approved);
            Assert.IsType<NoContentResult>(result);

            var updated = await factory.CreateDbContext().CaregiverProfiles.FindAsync(profile.Id);
            Assert.Equal(VerificationStatus.Approved, updated.BackgroundCheckStatus);
            Assert.NotNull(updated.BackgroundCheckDate);
            Assert.InRange(updated.BackgroundCheckDate.Value,
                DateTime.UtcNow.AddSeconds(-5), DateTime.UtcNow.AddSeconds(1));
        }

        [Fact]
        public async Task Verify_Reject_SetsStatusWithoutDate()
        {
            var (controller, factory) = Create();
            var profile = _faker
                .RuleFor(p => p.BackgroundCheckStatus, VerificationStatus.Pending)
                .RuleFor(p => p.BackgroundCheckDate, (DateTime?)null)
                .Generate();
            var ctx = factory.CreateDbContext();
            ctx.CaregiverProfiles.Add(profile);
            await ctx.SaveChangesAsync();

            var result = await controller.Verify(profile.Id, VerificationStatus.Rejected);
            Assert.IsType<NoContentResult>(result);

            var updated = await factory.CreateDbContext().CaregiverProfiles.FindAsync(profile.Id);
            Assert.Equal(VerificationStatus.Rejected, updated.BackgroundCheckStatus);
            Assert.Null(updated.BackgroundCheckDate);
        }

        [Fact]
        public async Task Verify_Returns404_WhenProfileNotFound()
        {
            var (controller, _) = Create();
            var result = await controller.Verify(Guid.NewGuid(), VerificationStatus.Approved);
            Assert.IsType<NotFoundResult>(result);
        }

        [Theory]
        [InlineData(VerificationStatus.Pending)]
        [InlineData(VerificationStatus.InReview)]
        [InlineData(VerificationStatus.Rejected)]
        public async Task Verify_AllNonApprovedStatuses_DoNotSetDate(VerificationStatus status)
        {
            var (controller, factory) = Create();
            var profile = _faker
                .RuleFor(p => p.BackgroundCheckStatus, VerificationStatus.Pending)
                .RuleFor(p => p.BackgroundCheckDate, (DateTime?)null)
                .Generate();
            var ctx = factory.CreateDbContext();
            ctx.CaregiverProfiles.Add(profile);
            await ctx.SaveChangesAsync();

            await controller.Verify(profile.Id, status);

            var updated = await factory.CreateDbContext().CaregiverProfiles.FindAsync(profile.Id);
            Assert.Equal(status, updated.BackgroundCheckStatus);
            Assert.Null(updated.BackgroundCheckDate);
        }

        // ── Delete ────────────────────────────────────────────────────────────

        [Fact]
        public async Task Delete_Returns204_WhenSuccessful()
        {
            var (controller, factory) = Create();
            var profile = _faker.Generate();
            var ctx = factory.CreateDbContext();
            ctx.CaregiverProfiles.Add(profile);
            await ctx.SaveChangesAsync();

            var result = await controller.Delete(profile.Id);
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
        public async Task Delete_RemovesProfileFromDb()
        {
            var (controller, factory) = Create();
            var profile = _faker.Generate();
            var ctx = factory.CreateDbContext();
            ctx.CaregiverProfiles.Add(profile);
            await ctx.SaveChangesAsync();

            await controller.Delete(profile.Id);

            var deleted = await factory.CreateDbContext().CaregiverProfiles.FindAsync(profile.Id);
            Assert.Null(deleted);
        }
    }
}
