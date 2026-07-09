using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Core.Domain.Interfaces;
using AutoMapper;

namespace RealEstateApp.Core.Application.Services;

public class TipoVentaService : GenericService<TipoVenta>, ITipoVentaService
{
    public TipoVentaService(IGenericRepository<TipoVenta> repository, IMapper mapper)
        : base(repository, mapper)
    {
    }
}