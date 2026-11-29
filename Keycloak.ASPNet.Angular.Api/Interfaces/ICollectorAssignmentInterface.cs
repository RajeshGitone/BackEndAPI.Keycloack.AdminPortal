using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface ICollectorAssignmentInterface
    {
        Task<IEnumerable<CollectorAssignment?>> GetCollectorAssignmentPaginationAsync(
            int Page,
            int PageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            CollectorAssignmentSortOption? sortOption = null);
        Task<CollectorAssignment?> GetCollectorAssignmentByAgentIdAsync(long Id);
        Task<int?> GetCollectorAssignmentCountAsync(string? searchTerm, string? filterCriteria);
        Task<byte[]> ExportCollectorAssignmentToExcelAsync();
    }
}
