using AutoMapper;
using RealEstateApp.Core.Application.Dtos.Mejora;
using RealEstateApp.Core.Domain.Entities;

namespace RealEstateApp.Core.Application.Mappings.EntitiesAndDto
{
    public class MejoraMappingProfile : Profile
    {
        public MejoraMappingProfile()
        {
            CreateMap<Mejora, RespuestaMejoraDto>()
                .ReverseMap();

            CreateMap<CrearMejoraDto, Mejora>()
                .ReverseMap();

            CreateMap<ActualizarMejoraDto, Mejora>()
                .ReverseMap();
        }
    }
}
