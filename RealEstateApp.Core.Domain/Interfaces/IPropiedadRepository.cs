using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Core.Domain.Interfaces
{
    public interface IPropiedadRepository : IGenericRepository<Propiedad>
    {
        Task<Propiedad?> GetByCodigoAsync(string codigo);
        Task<List<Propiedad>> GetByAgenteIdAsync(string agenteId);
        Task<bool> ExisteCodigoAsync(string codigo);
        Task<Propiedad?> GetWithAllDetailsAsync(int id);
    }
}
