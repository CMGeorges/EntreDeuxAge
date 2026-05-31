using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;

namespace BookingMicroservice.EntityFramework
{
    public class BookingDbContextFactory : IDesignTimeDbContextFactory<BookingDbContext>
    {
        private readonly Action<DbContextOptionsBuilder> _configureDbContext;

        public BookingDbContextFactory()
        {
            var connexionString = Environment.GetEnvironmentVariable("BOOKINGS_CONNECTION_STRING") ??
                                   "Server=localhost;Username=postgres;Password=changeme;Database=entre2ages;Port=5436";
            _configureDbContext = o => o.UseNpgsql(connexionString).UseSnakeCaseNamingConvention();
        }

        public BookingDbContextFactory(Action<DbContextOptionsBuilder> configureDbContext)
        {
            this._configureDbContext = configureDbContext;
        }

        public BookingDbContext CreateDbContext(string[] args = null)
        {
            var options = new DbContextOptionsBuilder<BookingDbContext>();

            _configureDbContext(options);

            return new BookingDbContext(options.Options);
        }
    }
}
