using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using StranaKart.Domain.Entities;

namespace StranaKart.Infrastructure.Data.Configs
{
    /// <summary>
    /// Конфигурация EF Core.
    /// </summary>
    public class OfficeConfiguration : IEntityTypeConfiguration<Office>
    {
        public void Configure(EntityTypeBuilder<Office> builder)
        {
            builder.ToTable("offices");
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => x.Code).IsUnique();

            builder.OwnsOne(x => x.Coordinates);
        }
    }
}
