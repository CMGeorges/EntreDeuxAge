using BookingMicroservice.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace BookingMicroservice.EntityFramework
{
    public class BookingDbContext : DbContext
    {
        public DbSet<Booking> Bookings { get; set; }

        public BookingDbContext(DbContextOptions options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
