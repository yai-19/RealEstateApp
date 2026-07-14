using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Core.Domain.Interfaces;
using AutoMapper;

namespace RealEstateApp.Core.Application.Services;

public class MejoraService : GenericService<Mejora>, IMejoraService
{
    public MejoraService(IGenericRepository<Mejora> repository, IMapper mapper)
        : base(repository, mapper)
    {
    }
}