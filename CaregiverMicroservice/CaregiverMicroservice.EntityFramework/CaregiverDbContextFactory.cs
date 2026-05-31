using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;

namespace CaregiverMicroservice.EntityFramework
{
    public class CaregiverDbContextFactory : IDesignTimeDbContextFactory<CaregiverDbContext>
    {
        private readonly Action<DbContextOptionsBuilder> _configureDbContext;

        public CaregiverDbContextFactory()
        {
            var connexionString = Environment.GetEnvironmentVariable("CAREGIVERS_CONNECTION_STRING") ??
                                   "Server=localhost;Username=postgres;Password=changeme;Database=entre2ages;Port=5435";
            _configureDbContext = o => o.UseNpgsql(connexionString).UseSnakeCaseNamingConvention();
        }

        public CaregiverDbContextFactory(Action<DbContextOptionsBuilder> configureDbContext)
        {
            this._configureDbContext = configureDbContext;
        }

        public CaregiverDbContext CreateDbContext(string[] args = null)
        {
            var options = new DbContextOptionsBuilder<CaregiverDbContext>();

            _configureDbContext(options);

            return new CaregiverDbContext(options.Options);
        }
    }
}
