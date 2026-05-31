using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bogus;
using ChildMicroservice.API.Controllers;
using ChildMicroservice.Domain.Models;
using ChildMicroservice.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ChildMicroservice.Tests
{
    public class ChildrenControllerTests
    {
        public Faker<Child> Faker { get; set; }
        public ChildDbContextFactory Factory { get; set; }
        public ChildrenController Controller { get; set; }

        public ChildrenControllerTests()
        {
            Faker = new Faker<Child>()
                .RuleFor(c => c.Id, f => f.Random.Guid())
                .RuleFor(c => c.ParentId, f => f.Random.Guid())
                .RuleFor(c => c.FirstName, f => f.Name.FirstName())
                .RuleFor(c => c.LastName, f => f.Name.LastName())
                .RuleFor(c => c.DateOfBirth, f => f.Date.Past(10))
                .RuleFor(c => c.Allergies, f => f.Lorem.Sentence(3))
                .RuleFor(c => c.SpecialNeeds, f => f.Lorem.Sentence(3))
                .RuleFor(c => c.MedicalNotes, f => f.Lorem.Sentence(5))
                .RuleFor(c => c.EmergencyContactName, f => f.Name.FullName())
                .RuleFor(c => c.EmergencyContactPhone, f => f.Phone.PhoneNumber("###-###-####"))
                .RuleFor(c => c.DoctorName, f => f.Name.FullName())
                .RuleFor(c => c.DoctorPhone, f => f.Phone.PhoneNumber("###-###-####"))
                .RuleFor(c => c.HealthCardNumber, f => f.Random.AlphaNumeric(10));

            Action<DbContextOptionsBuilder> builder = o => o.UseInMemoryDatabase("entre2ages_children");
            Factory = new ChildDbContextFactory(builder);
            Controller = new ChildrenController(Factory);
        }

        [Fact]
        public async Task GetAll_ReturnChildren()
        {
            var context = Factory.CreateDbContext();
            var children = Enumerable.Range(1, 5)
                .Select(_ => Faker.Generate())
                .ToList();

            context.Children.AddRange(children);
            context.SaveChanges();

            var result = await Controller.GetAll();
            var model = Assert.IsAssignableFrom<IEnumerable<Child>>(result.Value);
            Assert.True(model.Count() >= 5);
        }
    }
}
