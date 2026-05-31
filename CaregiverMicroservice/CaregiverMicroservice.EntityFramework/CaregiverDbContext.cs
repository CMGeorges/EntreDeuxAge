using CaregiverMicroservice.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace CaregiverMicroservice.EntityFramework
{
    public class CaregiverDbContext : DbContext
    {
        public DbSet<CaregiverProfile> CaregiverProfiles { get; set; }

        public CaregiverDbContext(DbContextOptions options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
