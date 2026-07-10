using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Infrastructure.Persistence.EntitiesConfigurations
{
    public class PropiedadFavoritaConfiguration : IEntityTypeConfiguration<PropiedadFavorita>
    {
        public void Configure(EntityTypeBuilder<PropiedadFavorita> builder)
        {
            builder.ToTable("PropiedadesFavoritas");
            builder.HasKey(f => f.id);

            builder.Property(f => f.ClienteId)
                .IsRequired();

            builder.HasOne(f => f.Propiedad)
                .WithMany()
                .HasForeignKey(f => f.PropiedadId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(f => new { f.ClienteId, f.PropiedadId })
                .IsUnique();
        }
    }
}