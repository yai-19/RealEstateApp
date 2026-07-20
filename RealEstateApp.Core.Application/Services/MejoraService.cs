using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Application.Interfaces.Services;
using RealEstateApp.Core.Application.ViewModels.Mejoras;
using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Core.Domain.Interfaces;
using AutoMapper;

namespace RealEstateApp.Core.Application.Services;

public class MejoraService : GenericService<Mejora>,
    Interfaces.IMejoraService,
    Interfaces.Services.IMejoraService
{
    public MejoraService(IGenericRepository<Mejora> repository, IMapper mapper)
        : base(repository, mapper)
    {
    }

    public async Task<List<MejoraViewModel>> GetAllViewModelAsync()
    {
        var mejoras = await _repository.GetAllListWithIncludeAsync(m => m.PropiedadMejoras);
        return mejoras.Select(m => new MejoraViewModel
        {
            Id = m.id,
            Nombre = m.Nombre,
            Descripcion = m.Descripcion,
            CantidadPropiedades = m.PropiedadMejoras?.Count ?? 0
        }).ToList();
    }

    public async Task<SaveMejoraViewModel> AddAsync(SaveMejoraViewModel vm)
    {
        var mejora = new Mejora
        {
            Nombre = vm.Nombre,
            Descripcion = vm.Descripcion
        };
        var created = await _repository.AddAsync(mejora);
        vm.Id = created.id;
        return vm;
    }

    public async Task UpdateAsync(SaveMejoraViewModel vm, int id)
    {
        var mejora = await _repository.GetByIdAsync(id);
        if (mejora != null)
        {
            mejora.Nombre = vm.Nombre;
            mejora.Descripcion = vm.Descripcion;
            await _repository.UpdateAsync(mejora);
        }
    }

    public async Task DeleteAsync(int id)
    {
        var mejora = await _repository.GetByIdAsync(id);
        if (mejora != null)
        {
            await _repository.DeleteAsync(mejora);
        }
    }

    public async Task<SaveMejoraViewModel> GetByIdSaveViewModelAsync(int id)
    {
        var mejora = await _repository.GetByIdAsync(id);
        if (mejora == null) return null!;
        return new SaveMejoraViewModel
        {
            Id = mejora.id,
            Nombre = mejora.Nombre,
            Descripcion = mejora.Descripcion
        };
    }
}