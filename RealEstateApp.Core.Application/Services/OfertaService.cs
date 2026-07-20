using RealEstateApp.Core.Application.Interfaces.Services;
using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Core.Domain.Interfaces;
using AutoMapper;

namespace RealEstateApp.Core.Application.Services
{
    public class OfertaService : GenericService<Oferta>, IOfertaService
    {
        private readonly IOfertaRepository _ofertaRepository;

        public OfertaService(IOfertaRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _ofertaRepository = repository;
        }

        public async Task<List<Oferta>> GetByPropiedadIdAsync(int propiedadId)
        {
            return await _ofertaRepository.GetByPropiedadIdAsync(propiedadId);
        }
    }
}
