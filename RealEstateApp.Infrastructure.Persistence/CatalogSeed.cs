using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace RealEstateApp.Infrastructure.Persistence
{
    public static class CatalogSeed
    {
        public static async Task RunCatalogSeedAsync(this IServiceProvider serviceProvider)
        {
            var dbContext = serviceProvider.GetRequiredService<RealEstateAppDbContext>();

            if (!await dbContext.TiposPropiedad.AnyAsync())
            {
                dbContext.TiposPropiedad.AddRange(
                    new TipoPropiedad { Nombre = "Casa", Descripcion = "Vivienda unifamiliar independiente" },
                    new TipoPropiedad { Nombre = "Apartamento", Descripcion = "Unidad dentro de un edificio residencial" },
                    new TipoPropiedad { Nombre = "Villa", Descripcion = "Propiedad de lujo con amenidades privadas" },
                    new TipoPropiedad { Nombre = "Solar", Descripcion = "Terreno disponible para construcción" }
                );
            }

            if (!await dbContext.TiposVenta.AnyAsync())
            {
                dbContext.TiposVenta.AddRange(
                    new TipoVenta { Nombre = "Venta", Descripcion = "Venta directa de la propiedad" },
                    new TipoVenta { Nombre = "Alquiler", Descripcion = "Alquiler o renta mensual" }
                );
            }

            if (!await dbContext.Mejoras.AnyAsync())
            {
                dbContext.Mejoras.AddRange(
                    new Mejora { Nombre = "Piscina", Descripcion = "Piscina privada o común" },
                    new Mejora { Nombre = "Seguridad 24h", Descripcion = "Vigilancia y control de acceso" },
                    new Mejora { Nombre = "Jardín", Descripcion = "Áreas verdes privadas" },
                    new Mejora { Nombre = "Garaje doble", Descripcion = "Estacionamiento para 2 o más vehículos" },
                    new Mejora { Nombre = "Gimnasio", Descripcion = "Área de ejercicios equipada" },
                    new Mejora { Nombre = "Balcón", Descripcion = "Balcón con vista exterior" }
                );
            }

            await dbContext.SaveChangesAsync();
        }
    }
}
