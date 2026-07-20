using RealEstateApp.Core.Application.Interfaces.Services;
using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Core.Domain.Interfaces;
using AutoMapper;

namespace RealEstateApp.Core.Application.Services
{
    public class MensajeService : GenericService<Mensaje>, IMensajeService
    {
        private readonly IMensajeRepository _mensajeRepository;

        public MensajeService(IMensajeRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _mensajeRepository = repository;
        }

        public async Task<List<Mensaje>> GetByPropiedadYClienteAsync(int propiedadId, string clienteId)
        {
            return await _mensajeRepository.GetByPropiedadYClienteAsync(propiedadId, clienteId);
        }
    }
}
