using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Infrastructure.Persistence.EntitiesConfigurations
{
    public class PropiedadConfiguration : IEntityTypeConfiguration<Propiedad>
    {
        public void Configure(EntityTypeBuilder<Propiedad> builder)
        {
            builder.ToTable("Propiedades");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Codigo)
                .IsRequired()
                .HasMaxLength(6);
            builder.HasIndex(p => p.Codigo)
                .IsUnique();

            builder.Property(p => p.Precio)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(p => p.Descripcion)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(p => p.Tamano)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(p => p.CantidadHabitaciones)
                .IsRequired();

            builder.Property(p => p.CantidadBanos)
                .IsRequired();

            builder.Property(p => p.Estado)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(p => p.AgenteId)
                .IsRequired();

            builder.HasOne(p => p.TipoPropiedad)
                .WithMany(t => t.Propiedades)
                .HasForeignKey(p => p.TipoPropiedadId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.TipoVenta)
                .WithMany(t => t.Propiedades)
                .HasForeignKey(p => p.TipoVentaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}