using Microsoft.EntityFrameworkCore;
using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Core.Domain.Interfaces;
using RealEstateApp.Infrastructure.Persistence.Contexts;

namespace RealEstateApp.Infrastructure.Persistence.Repositories
{
    public class MensajeRepository : GenericRepository<Mensaje>, IMensajeRepository
    {
        public MensajeRepository(RealEstateAppDbContext dbContext) : base(dbContext) { }

        public async Task<List<Mensaje>> GetByPropiedadYClienteAsync(int propiedadId, string clienteId)
        {
            return await _dbContext.Mensajes
                .Where(m => m.PropiedadId == propiedadId &&
                            (m.RemitenteId == clienteId || m.DestinatarioId == clienteId))
                .OrderBy(m => m.Fecha)
                .ToListAsync();
        }

        public async Task<List<string>> GetClientesConversacionAsync(int propiedadId)
        {
            return await _dbContext.Mensajes
                .Where(m => m.PropiedadId == propiedadId)
                .Select(m => m.RemitenteId)
                .Distinct()
                .ToListAsync();
        }
    }
}