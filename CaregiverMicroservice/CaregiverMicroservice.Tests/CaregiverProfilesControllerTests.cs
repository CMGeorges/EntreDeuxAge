using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bogus;
using CaregiverMicroservice.API.Controllers;
using CaregiverMicroservice.Domain.Models;
using CaregiverMicroservice.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CaregiverMicroservice.Tests
{
    public class CaregiverProfilesControllerTests
    {
        public Faker<CaregiverProfile> Faker { get; set; }
        public CaregiverDbContextFactory Factory { get; set; }
        public CaregiverProfilesController Controller { get; set; }

        public CaregiverProfilesControllerTests()
        {
            Faker = new Faker<CaregiverProfile>()
                .RuleFor(p => p.Id, f => f.Random.Guid())
                .RuleFor(p => p.UserId, f => f.Random.Guid())
                .RuleFor(p => p.BackgroundCheckStatus, f => f.PickRandom<VerificationStatus>())
                .RuleFor(p => p.RcpCertified, f => f.Random.Bool())
                .RuleFor(p => p.FirstAidCertified, f => f.Random.Bool())
                .RuleFor(p => p.ChildcareCertified, f => f.Random.Bool())
                .RuleFor(p => p.HourlyRate, f => f.Random.Decimal(10, 50))
                .RuleFor(p => p.Bio, f => f.Lorem.Paragraph())
                .RuleFor(p => p.Languages, f => "French, English")
                .RuleFor(p => p.Rating, f => f.Random.Double(1, 5))
                .RuleFor(p => p.ReviewCount, f => f.Random.Int(0, 100))
                .RuleFor(p => p.HasVehicle, f => f.Random.Bool())
                .RuleFor(p => p.IsActive, f => f.Random.Bool())
                .RuleFor(p => p.CreatedAt, f => f.Date.Recent());

            Action<DbContextOptionsBuilder> builder = o => o.UseInMemoryDatabase("entre2ages_caregivers");
            Factory = new CaregiverDbContextFactory(builder);
            Controller = new CaregiverProfilesController(Factory);
        }

        [Fact]
        public async Task GetAll_ReturnCaregiverProfiles()
        {
            var context = Factory.CreateDbContext();
            var profiles = Enumerable.Range(1, 5)
                .Select(_ => Faker.Generate())
                .ToList();

            context.CaregiverProfiles.AddRange(profiles);
            context.SaveChanges();

            var result = await Controller.GetAll();
            var model = Assert.IsAssignableFrom<IEnumerable<CaregiverProfile>>(result.Value);
            Assert.True(model.Count() >= 5);
        }
    }
}
