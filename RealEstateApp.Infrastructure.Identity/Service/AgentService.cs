using Microsoft.AspNetCore.Identity;
using RealEstateApp.Core.Application.Interfaces.Services;
using RealEstateApp.Core.Application.ViewModels.Account;
using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Core.Domain.Interfaces;
using RealEstateApp.Infrastructure.Identity.Entities;
using RealEstateApp.Core.Application.Enums;

namespace RealEstateApp.Infrastructure.Identity.Service
{
    public class AgentService : IAgentService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IPropiedadRepository _propiedadRepository;

        public AgentService(UserManager<AppUser> userManager, IPropiedadRepository propiedadRepository)
        {
            _userManager = userManager;
            _propiedadRepository = propiedadRepository;
        }

        public async Task<List<AgentViewModel>> GetAllActiveAgentsAsync(string? filterName)
        {
            var agents = await _userManager.GetUsersInRoleAsync(Roles.Agente.ToString());
            

            agents = agents.Where(a => a.EstaActivo).ToList();

            if (!string.IsNullOrEmpty(filterName))
            {
                agents = agents.Where(a => a.Nombre.Contains(filterName, StringComparison.OrdinalIgnoreCase) || 
                                           a.Apellido.Contains(filterName, StringComparison.OrdinalIgnoreCase)).ToList();
            }


            var result = new List<AgentViewModel>();
            foreach(var a in agents)
            {
                var propiedades = await _propiedadRepository.GetByAgenteIdAsync(a.Id);
                int count = propiedades.Count(p => p.Estado == RealEstateApp.Core.Domain.Common.Enums.EstadoPropiedad.Disponible);

                result.Add(new AgentViewModel
                {
                    Id = a.Id,
                    Nombre = a.Nombre,
                    Apellido = a.Apellido,
                    Correo = a.Email ?? "",
                    Telefono = a.PhoneNumber ?? "",
                    FotoUrl = a.ImagenPerfil ?? "",
                    EsActivo = a.EstaActivo,
                    CantidadPropiedades = count
                });
            }

            return result.OrderBy(a => a.Nombre).ToList();
        }

        public async Task<AgentViewModel?> GetAgentByIdAsync(string id)
        {
            var agent = await _userManager.FindByIdAsync(id);
            if (agent == null) return null;

            return new AgentViewModel
            {
                Id = agent.Id,
                Nombre = agent.Nombre,
                Apellido = agent.Apellido,
                Correo = agent.Email ?? "",
                Telefono = agent.PhoneNumber ?? "",
                FotoUrl = agent.ImagenPerfil ?? "",
                EsActivo = agent.EstaActivo
            };
        }
    }
}
