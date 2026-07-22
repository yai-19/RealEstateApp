using RealEstateApp.Core.Application.ViewModels.Mejoras;
using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Core.Application.Interfaces
{
    public interface IMejoraService : IGenericService<Mejora>
    {
        Task<List<MejoraViewModel>> GetAllViewModelAsync();
        Task<SaveMejoraViewModel> AddAsync(SaveMejoraViewModel vm);
        Task UpdateAsync(SaveMejoraViewModel vm, int id);
        Task DeleteAsync(int id);
        Task<SaveMejoraViewModel> GetByIdSaveViewModelAsync(int id);
    }
}
