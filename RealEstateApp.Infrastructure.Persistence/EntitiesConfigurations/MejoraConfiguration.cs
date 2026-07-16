using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Infrastructure.Persistence.EntitiesConfigurations
{
    public class MejoraConfiguration : IEntityTypeConfiguration<Mejora>
    {
        public void Configure(EntityTypeBuilder<Mejora> builder)
        {
            builder.ToTable("Mejoras");
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Nombre)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(m => m.Descripcion)
                .IsRequired()
                .HasMaxLength(500);
        }
    }
}