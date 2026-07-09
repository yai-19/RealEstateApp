using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Core.Domain.Interfaces
{
    public interface IOfertaRepository : IGenericRepository<Oferta>
    {
        Task<List<Oferta>> GetByPropiedadIdAsync(int propiedadId);
        Task<List<Oferta>> GetPendientesByPropiedadIdAsync(int propiedadId);
    }
}
