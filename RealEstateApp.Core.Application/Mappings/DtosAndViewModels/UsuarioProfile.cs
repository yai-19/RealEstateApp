using AutoMapper;
using RealEstateApp.Core.Application.ViewModels;
using RealEstateApp.Core.Application.Dtos.Cuenta;

namespace RealEstateApp.Core.Application.Mappings.DtosAndViewModels;

public class UsuarioProfile : Profile
{
    public UsuarioProfile()
    {
        CreateMap<MantenimientoAdministradorVm, SolicitudRegistroAdminDto>()
            .ForMember(dest => dest.Usuario, opt => opt.MapFrom(src => src.NombreUsuario))
            .ForMember(dest => dest.Activo, opt => opt.MapFrom(src => src.EstaActivo))
            .ReverseMap();

        CreateMap<MantenimientoDesarrolladorVm, SolicitudRegistroDevelopadorDto>()
            .ForMember(dest => dest.Usuario, opt => opt.MapFrom(src => src.NombreUsuario))
            .ForMember(dest => dest.Activo, opt => opt.MapFrom(src => src.EstaActivo))
            .ReverseMap();
    }
}
