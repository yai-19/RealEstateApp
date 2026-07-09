using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Core.Application.Interfaces
{
    public interface IPropiedadService : IGenericService<Propiedad>
    {
        Task<bool> CodigoExisteAsync(string codigo);
    }
}
