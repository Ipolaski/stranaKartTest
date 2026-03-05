using Microsoft.EntityFrameworkCore;

using StranaKart.Domain.Entities;

namespace StranaKart.Infrastructure.Data
{
    public class MyDbContext : DbContext
    {
        public DbSet<Office> Offices => Set<Office>();

        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(typeof(MyDbContext).Assembly);
        }
    }
}
