using Microsoft.EntityFrameworkCore;
using RealEstateApp.Core.Domain.Entities;


namespace RealEstateApp.Infrastructure.Persistence.Contexts
{
    public class RealEstateAppDbContext : DbContext   
    { 
        public RealEstateAppDbContext(DbContextOptions<RealEstateAppDbContext> options) : base(options) { }

        public DbSet<Propiedad> Propiedades { get; set; }
        public DbSet<TipoPropiedad> TiposPropiedad { get; set; }
        public DbSet<TipoVenta> TiposVenta { get; set; }
        public DbSet<Mejora> Mejoras { get; set; }
        public DbSet<PropiedadMejora> PropiedadMejoras { get; set; }
        public DbSet<ImagenPropiedad> ImagenesPropiedad { get; set; }
        public DbSet<Oferta> Ofertas { get; set; }
        public DbSet<Mensaje> Mensajes { get; set; }
        public DbSet<PropiedadFavorita> PropiedadesFavoritas { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(RealEstateAppDbContext).Assembly);

        }
    }
}
