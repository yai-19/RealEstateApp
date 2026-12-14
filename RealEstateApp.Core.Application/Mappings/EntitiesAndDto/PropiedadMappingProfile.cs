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
                .ForMember(dest => dest.IdAgente, opt => opt.MapFrom(src => src.AgenteId))
                .ForMember(dest => dest.IdTipoPropiedad, opt => opt.MapFrom(src => src.TipoPropiedadId))
                .ForMember(dest => dest.IdTipoVenta, opt => opt.MapFrom(src => src.TipoVentaId))
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado.ToString()))
                .ForMember(dest => dest.NombreTipoPropiedad, opt => opt.MapFrom(src => src.TipoPropiedad != null ? src.TipoPropiedad.Nombre : ""))
                .ForMember(dest => dest.NombreTipoVenta, opt => opt.MapFrom(src => src.TipoVenta != null ? src.TipoVenta.Nombre : ""))
                .ReverseMap();

            CreateMap<CrearPropiedadDto, Propiedad>()
                .ForMember(dest => dest.TipoPropiedadId, opt => opt.MapFrom(src => src.IdTipoPropiedad))
                .ForMember(dest => dest.TipoVentaId, opt => opt.MapFrom(src => src.IdTipoVenta))
                .ForMember(dest => dest.AgenteId, opt => opt.MapFrom(src => src.IdAgente))
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => RealEstateApp.Core.Domain.Common.Enums.EstadoPropiedad.Disponible))
                .ForMember(dest => dest.FechaCreacion, opt => opt.MapFrom(src => DateTime.Now))
                .ReverseMap();

            CreateMap<ActualizarPropiedadDto, Propiedad>()
                .ForMember(dest => dest.TipoPropiedadId, opt => opt.MapFrom(src => src.IdTipoPropiedad))
                .ForMember(dest => dest.TipoVentaId, opt => opt.MapFrom(src => src.IdTipoVenta))
                .ReverseMap();

            CreateMap<ImagenPropiedad, RespuestaImagenPropiedadDto>()
                .ReverseMap();
        }
    }
}
