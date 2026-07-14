using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Core.Domain.Common.Enums;

namespace RealEstateApp.Infrastructure.Persistence.EntitiesConfigurations
{
    public class OfertaConfiguration : IEntityTypeConfiguration<Oferta>
    {
        public void Configure(EntityTypeBuilder<Oferta> builder)
        {
            builder.ToTable("Ofertas");
            builder.HasKey(o => o.Id);

            builder.Property(o => o.Monto)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(o => o.Fecha)
                .IsRequired();

            builder.Property(o => o.Estado)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(o => o.ClienteId)
                .IsRequired();

            builder.HasOne(o => o.Propiedad)
                .WithMany(p => p.Ofertas)
                .HasForeignKey(o => o.PropiedadId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}