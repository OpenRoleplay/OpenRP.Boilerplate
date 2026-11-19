using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OpenRP.Boilerplate.Configuration;
using OpenRP.Framework.Database;
using OpenRP.Framework.Database.Extensions;
using OpenRP.Framework.Database.Models;
using OpenRP.Framework.Extensions;

namespace OpenRP.Boilerplate.Data
{
    public class DataContext : BaseDataContext
    {
        // Constructor
        public DataContext() { }
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Only configure if options haven't been configured yet
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder
                    .UseMySql(
                        ConfigManager.Instance.Data.ConnectionString,
                        new MariaDbServerVersion(new Version(10, 4, 21)),
                        mysqlOptions => mysqlOptions.EnableRetryOnFailure()
                    )
                    .LogTo(Console.WriteLine, LogLevel.Information);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyOpenRoleplayFrameworkModelConfigurations();

            // Fishing levels are saved under this skill; the Framework leaves seeding skills to the host.
            modelBuilder.Entity<SkillModel>().HasDefaultData(
                new SkillModel
                {
                    Id = 1,
                    Name = "Fishing",
                    Description = "Patience, a steady hand and a high tolerance for wet socks."
                }
            );
        }
    }
}
