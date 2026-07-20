using AutoMapper;
using RealEstateApp.Core.Application.Dtos.TipoPropiedad;
using RealEstateApp.Core.Application.ViewModels;
using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Core.Application.Mappings.EntitiesAndDto
{
    public class TipoPropiedadMappingProfile : Profile
    {
        public TipoPropiedadMappingProfile()
        {
            CreateMap<TipoPropiedad, RespuestaTipoPropiedadDto>()
                .ReverseMap();

            CreateMap<CrearTipoPropiedadDto, TipoPropiedad>()
                .ReverseMap();

            CreateMap<ActualizarTipoPropiedadDto, TipoPropiedad>()
                .ReverseMap();

            CreateMap<TipoPropiedad, MantenimientoTipoPropiedadVm>()
                .ForMember(dest => dest.CantidadPropiedadesAsociadas, opt => opt.MapFrom(src => src.Propiedades.Count))
                .ReverseMap();
        }
    }
}
