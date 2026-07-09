using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Core.Domain.Interfaces;
using AutoMapper;

namespace RealEstateApp.Core.Application.Services;

public class TipoPropiedadService : GenericService<TipoPropiedad>, ITipoPropiedadService
{
    public TipoPropiedadService(IGenericRepository<TipoPropiedad> repository, IMapper mapper)
        : base(repository, mapper)
    {
    }
}