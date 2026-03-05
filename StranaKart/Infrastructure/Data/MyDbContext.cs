using Microsoft.EntityFrameworkCore;

using StranaKart.Domain.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StranaKart.Infrastructure.Data
{
    public class MyDbContext : DbContext
    {
        public DbSet<Office> Offices => Set<Office>();

        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Одной строкой подключаем все конфигурации из папки Configurations
            builder.ApplyConfigurationsFromAssembly(typeof(MyDbContext).Assembly);
        }
    }
}
