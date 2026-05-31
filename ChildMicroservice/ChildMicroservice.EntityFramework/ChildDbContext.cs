using ChildMicroservice.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace ChildMicroservice.EntityFramework
{
    public class ChildDbContext : DbContext
    {
        public DbSet<Child> Children { get; set; }

        public ChildDbContext(DbContextOptions options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
