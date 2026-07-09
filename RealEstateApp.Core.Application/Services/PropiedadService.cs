using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Core.Domain.Interfaces;
using AutoMapper;

namespace RealEstateApp.Core.Application.Services;

public class PropiedadService : GenericService<Propiedad>, IPropiedadService
{
    private readonly IGenericRepository<Propiedad> _repository;

    public PropiedadService(IGenericRepository<Propiedad> repository, IMapper mapper)
        : base(repository, mapper)
    {
        _repository = repository;
    }

    public async Task<bool> CodigoExisteAsync(string codigo)
    {
        var propiedades = await _repository.GetAllAsync();
        return propiedades.Any(p => p.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));
    }
}