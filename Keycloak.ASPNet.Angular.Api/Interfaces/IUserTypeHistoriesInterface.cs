using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IUserTypeHistoriesInterface
    {
        Task<IEnumerable<UserTypeHistories>> GetUserTypeHistoriesPaginationAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            UserTypeHistoriesSortOption? sortOption = null
            );
        Task<int> GetUserTypeHistoriesCountAsync(string? searchTerm = null, string? filterCriteria = null);
        
    }
}
