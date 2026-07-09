using AutoMapper;
using RealEstateApp.Core.Application.Dtos.TipoVenta;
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
        }
    }
}
