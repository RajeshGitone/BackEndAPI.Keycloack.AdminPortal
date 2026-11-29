using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IBusinessHourLogsInterface
    {
        Task<IEnumerable<BusinessHourLogs>> GetBusinessHourLogsPaginationAsync(
          int Page,
          int PageSize,
          string? searchTerm = null,
          string? filterCriteria = null,
          BusinessHourLogsSortOption? sortOption = null
          );
        Task<BusinessHourLogs> GetBusinessHourLogsByIdAsync(int id);
        Task<IEnumerable<BusinessHourLogs>> GetAllBusinessHourLogsByIdAsync(int id);
        Task<int> GetBusinessHourLogssCountAsync(string? searchTerm = null, string? filterCriteria = null);
        //Task<Notification_History> GetNotification_HistoryByUserIdAsync(int id);
        Task<byte[]> ExportBusinessHourLogsToExcelAsync();
    }
}
