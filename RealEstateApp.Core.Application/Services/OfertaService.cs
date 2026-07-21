using RealEstateApp.Core.Application.Interfaces.Services;
using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Core.Domain.Interfaces;
using AutoMapper;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Domain.Common.Enums;

namespace RealEstateApp.Core.Application.Services
{
    public class OfertaService : GenericService<Oferta>, RealEstateApp.Core.Application.Interfaces.IOfertaService, RealEstateApp.Core.Application.Interfaces.Services.IOfertaService
    {
        private readonly IOfertaRepository _ofertaRepository;

        public OfertaService(IOfertaRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _ofertaRepository = repository;
        }

        public async Task<List<Oferta>> ObtenerOfertasPorPropiedadIdAsync(int propiedadId)
        {
            return await _ofertaRepository.GetByPropiedadIdAsync(propiedadId);
        }

        public async Task<List<Oferta>> GetByPropiedadIdAsync(int propiedadId)
        {
            return await ObtenerOfertasPorPropiedadIdAsync(propiedadId);
        }

        public async Task<(bool Exito, string Mensaje)> AceptarOfertaAsync(int ofertaId)
        {
            return await _ofertaRepository.AceptarOfertaTransaccionalAsync(ofertaId);
        }

        public async Task<(bool Exito, string Mensaje)> RechazarOfertaAsync(int ofertaId)
        {
            try
            {
                var oferta = await _ofertaRepository.GetByIdAsync(ofertaId);
                if (oferta == null) return (false, "Oferta no encontrada");

                if (oferta.Estado != EstadoOferta.Pendiente)
                    return (false, "La oferta ya ha sido respondida previamente");

                oferta.Estado = EstadoOferta.Rechazada;
                await _ofertaRepository.UpdateAsync(oferta);
                return (true, "La oferta ha sido rechazada correctamente");
            }
            catch (Exception ex)
            {
                return (false, $"Error al rechazar oferta: {ex.Message}");
            }
        }
    }
}
