using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IActiveCollectionCentreInterface
    {
        Task<IEnumerable<ActiveCollectors>> GetActiveCollectionCentrePaginationAsync(
          int Page,
          int PageSize,
          string? searchTerm = null,
          string? filterCriteria = null,
          ActiveCollectorsSortOption? sortOption = null
          );
        Task<ActiveCollectors> GetActiveCollectionCentreByIdAsync(int id);
        Task<int> GetActiveCollectionCentreCountAsync(string? searchTerm = null, string? filterCriteria = null);
        //Task<Notification_History> GetNotification_HistoryByUserIdAsync(int id);
        Task<byte[]> ExportActiveCollectionCentreToExcelAsync();
    }
}
