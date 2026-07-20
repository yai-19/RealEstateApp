using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Infrastructure.Persistence.EntitiesConfigurations
{
    public class TipoVentaConfiguration : IEntityTypeConfiguration<TipoVenta>
    {
        public void Configure(EntityTypeBuilder<TipoVenta> builder)
        {
            builder.ToTable("TiposVenta");
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(t => t.Descripcion)
                .IsRequired()
                .HasMaxLength(300);
        }
    }
}