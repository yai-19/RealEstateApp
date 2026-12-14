using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Core.Domain.Interfaces;
using AutoMapper;

namespace RealEstateApp.Core.Application.Services;

public class PropiedadService : GenericService<Propiedad>, IPropiedadService
{
    private readonly IPropiedadRepository _propiedadRepository;
    private readonly IGenericRepository<ImagenPropiedad> _imagenRepository;
    private readonly IGenericRepository<PropiedadMejora> _propiedadMejoraRepository;

    public PropiedadService(
        IPropiedadRepository propiedadRepository,
        IGenericRepository<ImagenPropiedad> imagenRepository,
        IGenericRepository<PropiedadMejora> propiedadMejoraRepository,
        IMapper mapper)
        : base(propiedadRepository, mapper)
    {
        _propiedadRepository = propiedadRepository;
        _imagenRepository = imagenRepository;
        _propiedadMejoraRepository = propiedadMejoraRepository;
    }

    public async Task AgregarImagenesAsync(int propiedadId, List<string> urls)
    {
        if (urls == null || !urls.Any()) return;
        foreach (var url in urls)
        {
            await _imagenRepository.AddAsync(new ImagenPropiedad
            {
                PropiedadId = propiedadId,
                Url = url
            });
        }
    }

    public async Task AgregarMejorasAsync(int propiedadId, List<int> mejorasIds)
    {
        if (mejorasIds == null || !mejorasIds.Any()) return;
        foreach (var mejoraId in mejorasIds)
        {
            await _propiedadMejoraRepository.AddAsync(new PropiedadMejora
            {
                PropiedadId = propiedadId,
                MejoraId = mejoraId
            });
        }
    }

    public async Task<bool> CodigoExisteAsync(string codigo)
    {
        return await _propiedadRepository.ExisteCodigoAsync(codigo);
    }

    public async Task<List<RealEstateApp.Core.Application.ViewModels.Propiedades.PropertyViewModel>> GetAllWithFiltersAsync(RealEstateApp.Core.Application.ViewModels.Propiedades.PropertyFilterViewModel filters)
    {
        var propiedades = await _propiedadRepository.GetAllListWithIncludeAsync(
            p => p.TipoPropiedad!,
            p => p.TipoVenta!,
            p => p.ImagenesPropiedades!
        );

        if (!string.IsNullOrEmpty(filters.Codigo))
        {
            propiedades = propiedades.Where(p => p.Codigo == filters.Codigo).ToList();
        }
        if (filters.TipoPropiedadId.HasValue && filters.TipoPropiedadId > 0)
        {
            propiedades = propiedades.Where(p => p.TipoPropiedadId == filters.TipoPropiedadId).ToList();
        }
        if (filters.PrecioMinimo.HasValue)
        {
            propiedades = propiedades.Where(p => p.Precio >= filters.PrecioMinimo).ToList();
        }
        if (filters.PrecioMaximo.HasValue)
        {
            propiedades = propiedades.Where(p => p.Precio <= filters.PrecioMaximo).ToList();
        }
        if (filters.Habitaciones.HasValue)
        {
            propiedades = propiedades.Where(p => p.CantidadHabitaciones == filters.Habitaciones).ToList();
        }
        if (filters.Banos.HasValue)
        {
            propiedades = propiedades.Where(p => p.CantidadBanos == filters.Banos).ToList();
        }


        return propiedades.Select(p => new RealEstateApp.Core.Application.ViewModels.Propiedades.PropertyViewModel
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
            AgenteId = p.AgenteId,
            Descripcion = p.Descripcion
        }).OrderByDescending(p => p.Id).ToList();
    }

    public async Task<RealEstateApp.Core.Application.ViewModels.Propiedades.PropertyViewModel?> GetDetailsByIdAsync(int id)
    {
        var p = await _propiedadRepository.GetWithAllDetailsAsync(id);
        if (p == null) return null;

        return new RealEstateApp.Core.Application.ViewModels.Propiedades.PropertyViewModel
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
            Imagenes = p.ImagenesPropiedades?.Select(img => img.Url).ToList() ?? new(),
            Estado = p.Estado.ToString(),
            AgenteId = p.AgenteId,
            Descripcion = p.Descripcion,
            Mejoras = p.PropiedadMejoras?.Select(pm => pm.Mejora?.Nombre ?? "").Where(n => !string.IsNullOrEmpty(n)).ToList() ?? new()
        };
    }

    public async Task<List<RealEstateApp.Core.Application.ViewModels.Propiedades.PropertyViewModel>> GetPropertiesByAgentIdAsync(string agentId)
    {
        var propiedades = await _propiedadRepository.GetAllListWithIncludeAsync(
            p => p.TipoPropiedad!,
            p => p.TipoVenta!,
            p => p.ImagenesPropiedades!
        );

        return propiedades.Where(p => p.AgenteId == agentId).Select(p => new RealEstateApp.Core.Application.ViewModels.Propiedades.PropertyViewModel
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
            AgenteId = p.AgenteId,
            Descripcion = p.Descripcion
        }).OrderByDescending(p => p.Id).ToList();
    }
}