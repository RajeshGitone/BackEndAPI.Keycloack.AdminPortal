using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface INotification_HistoryInterface
    {
        Task<IEnumerable<Notification_History>> GetNotification_HistoriesAsync();
        Task<IEnumerable<Notification_History>> GetNotification_HistoriesPaginationAsync(
            int pageNumber, 
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null, 
            Notification_HistorySortOption? sortOption = null //,
            //String? ReqSubType = null
            );
        Task<Notification_History> GetNotification_HistoryByNotificatoinIdAsync(long id);
        Task<Notification_History> GetNotification_HistoryByUserIdAsync(int id);
        Task<int> GetNotification_HistoryCountAsync(string? searchTerm = null, string? filterCriteria = null);
        Task<byte[]> ExportNotification_HistoryToExcelAsync();
    }
}
