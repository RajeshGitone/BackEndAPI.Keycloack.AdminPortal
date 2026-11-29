using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface ITrackRequestsInterface
    {
        Task<IEnumerable<TrackRequests>> GetTrackRequestsPaginationAsync(
            int Page,
            int PageSize,
            String? searchTerm =null,
            string? filterCriteria = null,
             string? sortField=null,
            TrackRequestsSortOption? sortOption = null
            );
        Task<int> GetTrackRequestsCountAsync(string? searchTerm = null, string? filterCriteria = null);
        Task<byte[]> ExportTrackRequestsToExcelAsync();
    }
}
