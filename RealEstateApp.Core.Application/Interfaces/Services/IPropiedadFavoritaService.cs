using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Core.Application.ViewModels.Propiedades;

namespace RealEstateApp.Core.Application.Interfaces.Services
{
    public interface IPropiedadFavoritaService : IGenericService<PropiedadFavorita>
    {
        Task<bool> ToggleFavoriteAsync(int propertyId, string userId);
        Task<List<PropertyViewModel>> GetFavoritesByUserIdAsync(string userId);
    }
}
