using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IRecycleCollectorInterface
    {
        // Get paginated list of Recycle Collectors with optional search, filter, and sort options
        Task<IEnumerable<RecycleCollector>> GetRecycleCollectorsPaginationAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null, // Optional filter criteria (e.g., by district, city, etc.)
            RecycleCollectorSortOption? sortOption = null // Optional sorting option (e.g., by user name, city, etc.)
        );

        // Get count of Recycle Collectors based on optional search and filter criteria
        Task<int> GetRecycleCollectorsCountAsync(string? searchTerm = null, string? filterCriteria = null);

        // Get a specific Recycle Collector by ID (No)
        Task<RecycleCollector> GetRecycleCollectorByIDAsync(long No);

        // Get Recycle Collectors by a specific version (if applicable)
       
      

        // Export AppDownloads to an Excel file (optional, if needed)
        Task<byte[]> ExportRecycleCollectorsToExcelAsync();
    }
}
