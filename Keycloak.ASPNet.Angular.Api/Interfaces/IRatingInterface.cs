using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IRatingInterface
    {
        Task<IEnumerable<Rating>> GetRatingPaginationAsync(
            int Page,
            int PageSize,
            String searchTerm=null,
            string filterCriteria = null,
            RatingSortOption? sortOption=null
            );
        Task<int> GetRatingCountAsync(string? searchTerm = null, string? filterCriteria = null);
        Task<Rating> GetRatingByIdAsync(int id);
        Task<byte[]> ExportRatingToExcelAsync();
    }
}
