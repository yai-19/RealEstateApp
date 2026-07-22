using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Core.Application.Interfaces
{
    public interface IOfertaService : IGenericService<Oferta>
    {
        Task<List<Oferta>> ObtenerOfertasPorPropiedadIdAsync(int propiedadId);
        Task<(bool Exito, string Mensaje)> AceptarOfertaAsync(int ofertaId);
        Task<(bool Exito, string Mensaje)> RechazarOfertaAsync(int ofertaId);
        Task<List<Oferta>> GetByPropiedadIdAsync(int propiedadId);
    }
}
