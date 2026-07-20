using Microsoft.EntityFrameworkCore;
using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Core.Domain.Interfaces;
using RealEstateApp.Infrastructure.Persistence.Contexts;

namespace RealEstateApp.Infrastructure.Persistence.Repositories
{
    public class PropiedadRepository : GenericRepository<Propiedad>, IPropiedadRepository
    {
        public PropiedadRepository(RealEstateAppDbContext dbContext) : base(dbContext) { }

        public async Task<Propiedad?> GetByCodigoAsync(string codigo)
        {
            return await _dbContext.Propiedades
                .FirstOrDefaultAsync(p => p.Codigo == codigo);
        }

        public async Task<List<Propiedad>> GetByAgenteIdAsync(string agenteId)
        {
            return await _dbContext.Propiedades
                .Where(p => p.AgenteId == agenteId)
                .ToListAsync();
        }

        public async Task<bool> ExisteCodigoAsync(string codigo)
        {
            return await _dbContext.Propiedades
                .AnyAsync(p => p.Codigo == codigo);
        }

        public async Task<Propiedad?> GetWithAllDetailsAsync(int id)
        {
            return await _dbContext.Propiedades
                .Include(p => p.TipoPropiedad)
                .Include(p => p.TipoVenta)
                .Include(p => p.ImagenesPropiedades)
                .Include(p => p.PropiedadMejoras)
                    .ThenInclude(pm => pm.Mejora)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}