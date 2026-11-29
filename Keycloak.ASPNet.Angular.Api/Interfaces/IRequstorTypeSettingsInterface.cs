using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IRequstorTypeSettingsInterface
    {
        Task<IEnumerable<Users>> GetRequstorTypeSettingsPaginatedAsync(
            int Page,
            int PageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            RequstorTypeSettingsSortOption? sortOption = null
            );
    }
}
