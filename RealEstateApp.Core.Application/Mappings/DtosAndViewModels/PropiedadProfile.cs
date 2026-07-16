using AutoMapper;
using RealEstateApp.Core.Application.ViewModels;
using RealEstateApp.Core.Application.Dtos.Propiedad;

namespace RealEstateApp.Core.Application.Mappings.DtosAndViewModels;

public class PropiedadProfile : Profile
{
    public PropiedadProfile()
    {
        CreateMap<MantenimientoPropiedadVm, CrearPropiedadDto>()
            .ForMember(dest => dest.IdTipoPropiedad, opt => opt.MapFrom(src => src.TipoPropiedadId))
            .ForMember(dest => dest.IdTipoVenta, opt => opt.MapFrom(src => src.TipoVentaId))
            .ForMember(dest => dest.IdAgente, opt => opt.MapFrom(src => src.AgenteId))
            .ReverseMap();

        CreateMap<MantenimientoPropiedadVm, ActualizarPropiedadDto>()
            .ForMember(dest => dest.IdTipoPropiedad, opt => opt.MapFrom(src => src.TipoPropiedadId))
            .ForMember(dest => dest.IdTipoVenta, opt => opt.MapFrom(src => src.TipoVentaId))
            .ReverseMap();
    }
}
