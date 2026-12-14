using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Core.Application.Interfaces
{
    public interface IPropiedadService : IGenericService<Propiedad>
    {
        Task<bool> CodigoExisteAsync(string codigo);
        Task<List<RealEstateApp.Core.Application.ViewModels.Propiedades.PropertyViewModel>> GetAllWithFiltersAsync(RealEstateApp.Core.Application.ViewModels.Propiedades.PropertyFilterViewModel filters);
        Task<RealEstateApp.Core.Application.ViewModels.Propiedades.PropertyViewModel?> GetDetailsByIdAsync(int id);
        Task<List<RealEstateApp.Core.Application.ViewModels.Propiedades.PropertyViewModel>> GetPropertiesByAgentIdAsync(string agentId);
        Task AgregarImagenesAsync(int propiedadId, List<string> urls);
        Task AgregarMejorasAsync(int propiedadId, List<int> mejorasIds);
    }
}
