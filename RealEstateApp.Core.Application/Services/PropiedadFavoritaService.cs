using RealEstateApp.Core.Application.Interfaces.Services;
using RealEstateApp.Core.Application.ViewModels.Propiedades;
using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Core.Domain.Interfaces;
using AutoMapper;

namespace RealEstateApp.Core.Application.Services
{
    public class PropiedadFavoritaService : GenericService<PropiedadFavorita>, IPropiedadFavoritaService
    {
        private readonly IGenericRepository<PropiedadFavorita> _favRepository;
        private readonly IPropiedadRepository _propiedadRepository;

        public PropiedadFavoritaService(IGenericRepository<PropiedadFavorita> repository, IMapper mapper, IPropiedadRepository propiedadRepository) 
            : base(repository, mapper)
        {
            _favRepository = repository;
            _propiedadRepository = propiedadRepository;
        }

        public async Task<List<PropertyViewModel>> GetFavoritesByUserIdAsync(string userId)
        {
            var favs = await _favRepository.GetAllListWithIncludeAsync(f => f.Propiedad!);
            var userFavs = favs.Where(f => f.ClienteId == userId).ToList();

            var properties = await _propiedadRepository.GetAllListWithIncludeAsync(
                p => p.TipoPropiedad!,
                p => p.TipoVenta!,
                p => p.ImagenesPropiedades!
            );

            var result = new List<PropertyViewModel>();
            foreach(var f in userFavs)
            {
                var p = properties.FirstOrDefault(x => x.Id == f.PropiedadId);
                if (p != null)
                {
                    result.Add(new PropertyViewModel
                    {
                        Id = p.Id,
                        Codigo = p.Codigo,
                        TipoPropiedad = p.TipoPropiedad?.Nombre ?? "",
                        TipoVenta = p.TipoVenta?.Nombre ?? "",
                        Precio = p.Precio,
                        Habitaciones = p.CantidadHabitaciones,
                        Banos = p.CantidadBanos,
                        Tamano = p.Tamano,
                        ImagenPrincipal = p.ImagenesPropiedades.FirstOrDefault()?.Url ?? "",
                        Estado = p.Estado.ToString(),
                        AgenteId = p.AgenteId
                    });
                }
            }
            return result.OrderByDescending(p => p.Id).ToList();
        }

        public async Task<bool> ToggleFavoriteAsync(int propertyId, string userId)
        {
            var favs = await _favRepository.GetAllAsync();
            var existing = favs.FirstOrDefault(f => f.PropiedadId == propertyId && f.ClienteId == userId);

            if (existing != null)
            {
                await _favRepository.DeleteAsync(existing);
                return false;
            }
            else
            {
                await _favRepository.AddAsync(new PropiedadFavorita
                {
                    PropiedadId = propertyId,
                    ClienteId = userId
                });
                return true;
            }
        }
    }
}
