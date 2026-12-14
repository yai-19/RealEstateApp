using RealEstateApp.Core.Application.ViewModels.Account;

namespace RealEstateApp.Core.Application.Interfaces
{
    public interface IAgentService
    {
        Task<List<AgentViewModel>> GetAllActiveAgentsAsync(string? filterName);
        Task<AgentViewModel?> GetAgentByIdAsync(string id);
    }
}
