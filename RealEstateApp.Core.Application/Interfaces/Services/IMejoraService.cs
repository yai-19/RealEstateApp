using RealEstateApp.Core.Application.ViewModels.Mejoras;

namespace RealEstateApp.Core.Application.Interfaces.Services
{
    public interface IMejoraService
    {
        Task<List<MejoraViewModel>> GetAllViewModelAsync();
        Task<SaveMejoraViewModel> AddAsync(SaveMejoraViewModel vm);
        Task UpdateAsync(SaveMejoraViewModel vm, int id);
        Task DeleteAsync(int id);
        Task<SaveMejoraViewModel> GetByIdSaveViewModelAsync(int id);
    }
}
