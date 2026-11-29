using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IPushNotificationInfosInterface
    {
        Task<IEnumerable<PushNotificationInfos>> GetPushNotificationInfosPaginationAsync(
            int Page,
            int PageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            PushNotificationInfosSortOption? sortOption = null
            );

        Task<IEnumerable<PushNotificationInfos>> GetPushNotificationInfosAsync();

        Task<PushNotificationInfos> GetPushNotificationInfosByIdAsync(int Id);

        // Get the total number of Banks for pagination
        Task<int> GetTotalPushNotificationInfosCountAsync(string? searchTerm = null, string? filterCriteria = null);  // Updated

        // Create a new Bank
        Task<PushNotificationInfos> CreatePushNotificationInfosAsync(PushNotificationInfos pushNotificationInfos);

        // Update an existing Bank
        Task UpdatePushNotificationInfosAsync(PushNotificationInfos pushNotificationInfos);

        // Delete an existing Bank
        Task DeletePushNotificationInfosAsync(int bankId);

        Task<object> ImportPushNotificationInfosFromExcelAsync(IFormFile file);

        // Export Banks to an Excel file
        Task<byte[]> ExportPushNotificationInfosToExcelAsync();
    }
}
