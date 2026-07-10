using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Infrastructure.Persistence.EntitiesConfigurations
{
    public class ImagenPropiedadConfiguration : IEntityTypeConfiguration<ImagenPropiedad>
    {
        public void Configure(EntityTypeBuilder<ImagenPropiedad> builder)
        {
            builder.ToTable("ImagenesPropiedad");
            builder.HasKey(i => i.Id);
            builder.Property(i => i.Url)
                .IsRequired()
                .HasMaxLength(300);

            builder.HasOne(i => i.Propiedad)
        .WithMany(p => p.ImagenesPropiedades)
        .HasForeignKey(i => i.PropiedadId)
        .OnDelete(DeleteBehavior.Cascade);
        }
    }
}