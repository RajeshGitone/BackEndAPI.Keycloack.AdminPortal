using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Include the sort options enum
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http; // For IFormFile

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IStatusInfoInterface
    {
        // Get a StatusInfo by its StatusID
        Task<StatusInfo?> GetStatusInfoByIdAsync(long statusId);

        // Get a paginated list of StatusInfo with optional filtering and sorting
        Task<IEnumerable<StatusInfo>> GetAllStatusInfoAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            StatusInfoSortOption? sortOption = null // Optional sorting option

        );

        // Get all StatusInfo (no pagination)
        Task<IEnumerable<StatusInfo>> GetStatusInfoAsync();

        // Get the total number of StatusInfo for pagination
        Task<int> GetTotalStatusInfoCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if a StatusInfo with the given Category exists
        //Task<bool> CheckStatusInfoExistsAsync(string? category);

        // Create a new StatusInfo
        Task<StatusInfo> CreateStatusInfoAsync(StatusInfo statusInfo);

        // Update an existing StatusInfo
        Task UpdateStatusInfoAsync(StatusInfo statusInfo);

        // Delete an existing StatusInfo
        Task DeleteStatusInfoAsync(long statusId);

        // Import StatusInfo from an Excel file
        Task<object> ImportStatusInfoFromExcelAsync(IFormFile file);

        // Export StatusInfo to an Excel file
        Task<byte[]> ExportStatusInfoToExcelAsync();
    }
}
