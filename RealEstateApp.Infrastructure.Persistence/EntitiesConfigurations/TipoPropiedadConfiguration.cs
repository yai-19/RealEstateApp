
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Infrastructure.Persistence.EntitiesConfigurations
{
    public class TipoPropiedadConfiguration : IEntityTypeConfiguration<TipoPropiedad>
    {
        public void Configure(EntityTypeBuilder<TipoPropiedad> builder)
        {
            builder.ToTable("TiposPropiedad");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Nombre)
                .IsRequired()
                .HasMaxLength(100);
        }
    }
}