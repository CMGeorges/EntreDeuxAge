using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;

namespace ChildMicroservice.EntityFramework
{
    public class ChildDbContextFactory : IDesignTimeDbContextFactory<ChildDbContext>
    {
        private readonly Action<DbContextOptionsBuilder> _configureDbContext;

        public ChildDbContextFactory()
        {
            var connexionString = Environment.GetEnvironmentVariable("CHILDREN_CONNECTION_STRING") ??
                                   "Server=localhost;Username=postgres;Password=changeme;Database=entre2ages;Port=5434";
            _configureDbContext = o => o.UseNpgsql(connexionString).UseSnakeCaseNamingConvention();
        }

        public ChildDbContextFactory(Action<DbContextOptionsBuilder> configureDbContext)
        {
            this._configureDbContext = configureDbContext;
        }

        public ChildDbContext CreateDbContext(string[] args = null)
        {
            var options = new DbContextOptionsBuilder<ChildDbContext>();

            _configureDbContext(options);

            return new ChildDbContext(options.Options);
        }
    }
}
