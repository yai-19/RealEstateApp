using AutoMapper;
using RealEstateApp.Core.Application.Dtos.Propiedad;
using RealEstateApp.Core.Application.Dtos.Mejora;
using RealEstateApp.Core.Domain.Entities;


namespace RealEstateApp.Core.Application.Mappings.EntitiesAndDto
{
    public class PropiedadMappingProfile : Profile
    {
        public PropiedadMappingProfile()
        {
            CreateMap<Propiedad, RespuestaPropiedadDto>()
                .ForMember(dest => dest.NombreTipoPropiedad, opt => opt.MapFrom(src => src.TipoPropiedad!.Nombre))
                .ForMember(dest => dest.NombreTipoVenta, opt => opt.MapFrom(src => src.TipoVenta!.Nombre))
                .ReverseMap();

            CreateMap<CrearPropiedadDto, Propiedad>()
                .ReverseMap();

            CreateMap<ActualizarPropiedadDto, Propiedad>()
                .ReverseMap();

            CreateMap<ImagenPropiedad, RespuestaImagenPropiedadDto>()
                .ReverseMap();

            CreateMap<Mejora, RespuestaMejoraDto>()
                .ReverseMap();
        }
    }
}
