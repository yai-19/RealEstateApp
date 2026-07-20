using Microsoft.EntityFrameworkCore;
using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Core.Domain.Common.Enums;
using RealEstateApp.Core.Domain.Interfaces;
using RealEstateApp.Infrastructure.Persistence.Contexts;

namespace RealEstateApp.Infrastructure.Persistence.Repositories
{
    public class OfertaRepository : GenericRepository<Oferta>, IOfertaRepository
    {
        public OfertaRepository(RealEstateAppDbContext dbContext) : base(dbContext) { }

        public async Task<List<Oferta>> GetByPropiedadIdAsync(int propiedadId)
        {
            return await _dbContext.Ofertas
                .Where(o => o.PropiedadId == propiedadId)
                .ToListAsync();
        }

        public async Task<List<Oferta>> GetPendientesByPropiedadIdAsync(int propiedadId)
        {
            return await _dbContext.Ofertas
                .Where(o => o.PropiedadId == propiedadId && o.Estado == EstadoOferta.Pendiente)
                .ToListAsync();
        }

        public async Task<(bool Exito, string Mensaje)> AceptarOfertaTransaccionalAsync(int ofertaId)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                var oferta = await _dbContext.Ofertas.FindAsync(ofertaId);
                if (oferta == null) return (false, "Oferta no encontrada");

                var propiedad = await _dbContext.Propiedades.FindAsync(oferta.PropiedadId);
                if (propiedad == null) return (false, "Propiedad no encontrada");

                if (propiedad.Estado == EstadoPropiedad.Vendida)
                    return (false, "Esta propiedad ya ha sido vendida");

                oferta.Estado = EstadoOferta.Aceptada;

                var otrasOfertas = await _dbContext.Ofertas
                    .Where(o => o.PropiedadId == oferta.PropiedadId && o.Id != ofertaId && o.Estado == EstadoOferta.Pendiente)
                    .ToListAsync();

                foreach (var o in otrasOfertas)
                {
                    o.Estado = EstadoOferta.Rechazada;
                }

                propiedad.Estado = EstadoPropiedad.Vendida;

                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                return (true, "La oferta ha sido aceptada correctamente y la propiedad fue marcada como vendida.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Error interno al aceptar la oferta: {ex.Message}");
            }
        }
    }
}