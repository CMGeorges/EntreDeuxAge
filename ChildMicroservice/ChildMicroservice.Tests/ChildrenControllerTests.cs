using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bogus;
using ChildMicroservice.API.Controllers;
using ChildMicroservice.Domain.Models;
using ChildMicroservice.EntityFramework;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ChildMicroservice.Tests
{
    public class ChildrenControllerTests
    {
        private readonly Faker<Child> _faker;

        public ChildrenControllerTests()
        {
            _faker = new Faker<Child>()
                .RuleFor(c => c.Id, f => f.Random.Guid())
                .RuleFor(c => c.ParentId, f => f.Random.Guid())
                .RuleFor(c => c.FirstName, f => f.Name.FirstName())
                .RuleFor(c => c.LastName, f => f.Name.LastName())
                .RuleFor(c => c.DateOfBirth, f => f.Date.Past(10, DateTime.Today.AddYears(-1)))
                .RuleFor(c => c.Allergies, f => f.Lorem.Sentence(2))
                .RuleFor(c => c.SpecialNeeds, f => f.Lorem.Sentence(2))
                .RuleFor(c => c.MedicalNotes, f => f.Lorem.Sentence(3))
                .RuleFor(c => c.EmergencyContactName, f => f.Name.FullName())
                .RuleFor(c => c.EmergencyContactPhone, f => f.Phone.PhoneNumber("###-###-####"))
                .RuleFor(c => c.DoctorName, f => f.Name.FullName())
                .RuleFor(c => c.DoctorPhone, f => f.Phone.PhoneNumber("###-###-####"))
                .RuleFor(c => c.HealthCardNumber, f => f.Random.AlphaNumeric(12).ToUpper());
        }

        private (ChildrenController controller, ChildDbContextFactory factory) Create()
        {
            var dbName = Guid.NewGuid().ToString();
            Action<DbContextOptionsBuilder> config = o => o.UseInMemoryDatabase(dbName);
            var factory = new ChildDbContextFactory(config);
            return (new ChildrenController(factory), factory);
        }

        // ── GetAll ────────────────────────────────────────────────────────────

        [Fact]
        public async Task GetAll_ReturnEmptyList_WhenNoChildren()
        {
            var (controller, _) = Create();
            var result = await controller.GetAll();
            Assert.NotNull(result.Value);
            Assert.Empty(result.Value);
        }

        [Fact]
        public async Task GetAll_ReturnAllChildren()
        {
            var (controller, factory) = Create();
            var children = Enumerable.Range(0, 5).Select(_ => _faker.Generate()).ToList();
            var ctx = factory.CreateDbContext();
            ctx.Children.AddRange(children);
            await ctx.SaveChangesAsync();

            var result = await controller.GetAll();
            Assert.Equal(5, result.Value.Count());
        }

        // ── Get by ID ─────────────────────────────────────────────────────────

        [Fact]
        public async Task Get_ReturnsChild_WhenFound()
        {
            var (controller, factory) = Create();
            var child = _faker.Generate();
            var ctx = factory.CreateDbContext();
            ctx.Children.Add(child);
            await ctx.SaveChangesAsync();

            var result = await controller.Get(child.Id);
            Assert.IsType<ActionResult<Child>>(result);
            Assert.Equal(child.FirstName, result.Value.FirstName);
            Assert.Equal(child.LastName, result.Value.LastName);
            Assert.Equal(child.HealthCardNumber, result.Value.HealthCardNumber);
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
        public async Task GetByParent_ReturnsOnlyParentsChildren()
        {
            var (controller, factory) = Create();
            var parentId = Guid.NewGuid();
            var myChildren = Enumerable.Range(0, 3)
                .Select(_ => _faker.RuleFor(c => c.ParentId, parentId).Generate()).ToList();
            var otherChildren = Enumerable.Range(0, 2).Select(_ => _faker.Generate()).ToList();

            var ctx = factory.CreateDbContext();
            ctx.Children.AddRange(myChildren);
            ctx.Children.AddRange(otherChildren);
            await ctx.SaveChangesAsync();

            var result = await controller.GetByParent(parentId);
            Assert.Equal(3, result.Value.Count());
            Assert.All(result.Value, c => Assert.Equal(parentId, c.ParentId));
        }

        [Fact]
        public async Task GetByParent_ReturnsEmpty_WhenNoChildrenForParent()
        {
            var (controller, _) = Create();
            var result = await controller.GetByParent(Guid.NewGuid());
            Assert.Empty(result.Value);
        }

        // ── Post ──────────────────────────────────────────────────────────────

        [Fact]
        public async Task Post_CreatesChild_Returns201()
        {
            var (controller, _) = Create();
            var child = _faker.Ignore(c => c.Id).Generate();

            var result = await controller.Post(child);
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(201, created.StatusCode);
            var value = Assert.IsType<Child>(created.Value);
            Assert.Equal(child.FirstName, value.FirstName);
            Assert.Equal(child.LastName, value.LastName);
            Assert.NotEqual(Guid.Empty, value.Id);
        }

        [Fact]
        public async Task Post_PersistsAllFields()
        {
            var (controller, factory) = Create();
            var child = _faker.Ignore(c => c.Id).Generate();
            await controller.Post(child);

            var ctx = factory.CreateDbContext();
            var saved = await ctx.Children.FirstOrDefaultAsync(c => c.ParentId == child.ParentId);
            Assert.NotNull(saved);
            Assert.Equal(child.Allergies, saved.Allergies);
            Assert.Equal(child.EmergencyContactName, saved.EmergencyContactName);
            Assert.Equal(child.HealthCardNumber, saved.HealthCardNumber);
        }

        // ── Update ────────────────────────────────────────────────────────────

        [Fact]
        public async Task Update_Returns204_WhenSuccessful()
        {
            var (controller, factory) = Create();
            var child = _faker.Generate();
            var ctx = factory.CreateDbContext();
            ctx.Children.Add(child);
            await ctx.SaveChangesAsync();

            child.FirstName = "NouveauPrenom";
            child.Allergies = "Arachides, Noix";
            var result = await controller.Update(child.Id, child);
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Update_Returns400_WhenIdMismatch()
        {
            var (controller, _) = Create();
            var child = _faker.Generate();
            var result = await controller.Update(Guid.NewGuid(), child);
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task Update_Returns404_WhenChildNotFound()
        {
            var (controller, _) = Create();
            var child = _faker.Generate();
            var result = await controller.Update(child.Id, child);
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Update_PersistsChanges()
        {
            var (controller, factory) = Create();
            var child = _faker.Generate();
            var ctx = factory.CreateDbContext();
            ctx.Children.Add(child);
            await ctx.SaveChangesAsync();

            child.FirstName = "Amelie";
            child.SpecialNeeds = "TSA légère";
            await controller.Update(child.Id, child);

            var updated = await factory.CreateDbContext().Children.FindAsync(child.Id);
            Assert.Equal("Amelie", updated.FirstName);
            Assert.Equal("TSA légère", updated.SpecialNeeds);
        }

        // ── Delete ────────────────────────────────────────────────────────────

        [Fact]
        public async Task Delete_Returns204_WhenSuccessful()
        {
            var (controller, factory) = Create();
            var child = _faker.Generate();
            var ctx = factory.CreateDbContext();
            ctx.Children.Add(child);
            await ctx.SaveChangesAsync();

            var result = await controller.Delete(child.Id);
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
        public async Task Delete_RemovesChildFromDb()
        {
            var (controller, factory) = Create();
            var child = _faker.Generate();
            var ctx = factory.CreateDbContext();
            ctx.Children.Add(child);
            await ctx.SaveChangesAsync();

            await controller.Delete(child.Id);

            var deleted = await factory.CreateDbContext().Children.FindAsync(child.Id);
            Assert.Null(deleted);
        }
    }
}
