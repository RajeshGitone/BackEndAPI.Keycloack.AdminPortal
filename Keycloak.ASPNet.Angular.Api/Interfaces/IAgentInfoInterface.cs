using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IAgentInfoInterface
    {
        Task<IEnumerable<AgentInfo>> GetAgentInfoPaginationAsync(
            int Page,
            int PageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            AgentInfoSortOption? sortOption = null);
        Task<AgentInfo> GetAgentInfoByAgentIdAsync(long AId);
        Task<int> GetAgentInfoCountAsync(string? searchTerm, string? filterCriteria);
        Task<byte[]> ExportAgentInfoToExcelAsync();
    }
}
