using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Core.Application.Interfaces.Services
{
    public interface IOfertaService : IGenericService<Oferta>
    {
        Task<List<Oferta>> GetByPropiedadIdAsync(int propiedadId);
    }
}
