using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IActiveCollectorsInterface
    {
        Task<IEnumerable<ActiveCollectors>> GetActiveCollectorsPaginationAsync(
          int Page,
          int PageSize,
          string? searchTerm = null,
          string? filterCriteria = null,
          ActiveCollectorsSortOption? sortOption = null
          );
        Task<ActiveCollectors> GetActiveCollectorsByIdAsync(int id);
        Task<int> GetActiveCollectorsCountAsync(string? searchTerm = null, string? filterCriteria = null);
        //Task<Notification_History> GetNotification_HistoryByUserIdAsync(int id);
        Task<byte[]> ExportActiveCollectorsToExcelAsync();
    }
}
