using AutoMapper;
using RealEstateApp.Core.Application.ViewModels;
using RealEstateApp.Core.Application.Dtos.TipoPropiedad;
using RealEstateApp.Core.Application.Dtos.TipoVenta;
using RealEstateApp.Core.Application.Dtos.Mejora;

namespace RealEstateApp.Core.Application.Mappings.DtosAndViewModels;

public class MantenimientoCatalogoProfile : Profile
{
    public MantenimientoCatalogoProfile()
    {
        CreateMap<MantenimientoTipoPropiedadVm, CrearTipoPropiedadDto>()
            .ReverseMap();
        CreateMap<MantenimientoTipoPropiedadVm, ActualizarTipoPropiedadDto>()
            .ReverseMap();
        CreateMap<MantenimientoTipoPropiedadVm, RespuestaTipoPropiedadDto>()
            .ReverseMap();

        CreateMap<MantenimientoTipoVentaVm, CrearTipoVentaDto>()
            .ReverseMap();
        CreateMap<MantenimientoTipoVentaVm, ActualizarTipoVentaDto>()
            .ReverseMap();
        CreateMap<MantenimientoTipoVentaVm, RespuestaTipoVentaDto>()
            .ReverseMap();

        CreateMap<MantenimientoMejoraVm, CrearMejoraDto>()
            .ReverseMap();
        CreateMap<MantenimientoMejoraVm, ActualizarMejoraDto>()
            .ReverseMap();
        CreateMap<MantenimientoMejoraVm, RespuestaMejoraDto>()
            .ReverseMap();
    }
}
