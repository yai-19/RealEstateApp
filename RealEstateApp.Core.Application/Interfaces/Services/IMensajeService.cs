using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Core.Application.Interfaces.Services
{
    public interface IMensajeService : IGenericService<Mensaje>
    {
        Task<List<Mensaje>> GetByPropiedadYClienteAsync(int propiedadId, string clienteId);
    }
}
