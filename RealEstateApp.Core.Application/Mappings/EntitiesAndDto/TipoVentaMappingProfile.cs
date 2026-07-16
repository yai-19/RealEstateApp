using AutoMapper;
using RealEstateApp.Core.Application.Dtos.TipoVenta;
using RealEstateApp.Core.Application.ViewModels;
using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Core.Application.Mappings.EntitiesAndDto
{
    public class TipoVentaMappingProfile : Profile
    {
        public TipoVentaMappingProfile()
        {
            CreateMap<TipoVenta, RespuestaTipoVentaDto>()
                .ReverseMap();

            CreateMap<CrearTipoVentaDto, TipoVenta>()
                .ReverseMap();

            CreateMap<ActualizarTipoVentaDto, TipoVenta>()
                .ReverseMap();

            CreateMap<TipoVenta, MantenimientoTipoVentaVm>()
                .ForMember(dest => dest.CantidadPropiedadesAsociadas, opt => opt.MapFrom(src => src.Propiedades.Count))
                .ReverseMap();
        }
    }
}
