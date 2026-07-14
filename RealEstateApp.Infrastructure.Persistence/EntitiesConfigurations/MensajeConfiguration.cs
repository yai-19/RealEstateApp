using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Infrastructure.Persistence.EntitiesConfigurations
{
    public class MensajeConfiguration : IEntityTypeConfiguration<Mensaje>
    {
        public void Configure(EntityTypeBuilder<Mensaje> builder)
        {
            builder.ToTable("Mensajes");
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Contenido)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(m => m.Fecha)
                .IsRequired();

            builder.Property(m => m.RemitenteId)
                .IsRequired();

            builder.Property(m => m.DestinatarioId)
                .IsRequired();

            builder.HasOne(m => m.Propiedad)
                .WithMany(p => p.Mensajes)
                .HasForeignKey(m => m.PropiedadId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}