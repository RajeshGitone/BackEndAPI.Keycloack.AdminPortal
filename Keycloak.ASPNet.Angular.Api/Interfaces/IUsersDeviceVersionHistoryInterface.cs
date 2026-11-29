using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IUsersDeviceVersionHistoryInterface
    {
        Task<IEnumerable<UsersDeviceVersionHistory>> GetUsersDeviceVersionHistoryPagination(
            int Page,
            int PageSize,
            String? searchTerm = null,
            String? filterCriteria = null,
            DeviceVersionHistorySortOption? sortOption = null
            );
        Task<int> GetUsersDeviceVersionCountAsync(string? searchTerm = null,string? filterCriteria = null);
        Task<IEnumerable<UsersDeviceVersionHistory>> GetUsersDeviceVersionHistory(string device);
        Task<UsersDeviceVersionHistory?> GetUsersDeviceVersionHistoryByVersion(string appversion);
        Task<IEnumerable<Users?>> GetAllUsersDeviceVersionHistoryById(string appversion);
        Task<byte[]> Export_Android_VersionHistoryToExcelAsync();
        Task<byte[]> Export_IOS_VersionHistoryToExcelAsync();
        Task<byte[]> Export_NotYetUpdated_VersionHistoryToExcelAsync();
    }
}
