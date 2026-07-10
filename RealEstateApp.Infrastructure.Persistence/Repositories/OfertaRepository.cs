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
    }
}