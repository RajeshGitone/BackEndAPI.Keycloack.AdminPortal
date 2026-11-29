using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IRecycleCollectionCenterInterface
    {
        // Get paginated list of Recycle Collection Centers with optional search, filter, and sort options
        Task<IEnumerable<RecycleCollectionCenter>> GetRecycleCollectionCentersPaginationAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null, // Optional filter criteria (e.g., by district, city, etc.)
            RecycleCollectionCenterSortOption? sortOption = null // Optional sorting option (e.g., by center name, city, etc.)
        );

        // Get count of Recycle Collection Centers based on optional search and filter criteria
        Task<int> GetRecycleCollectionCentersCountAsync(string? searchTerm = null, string? filterCriteria = null);

        // Get a specific Recycle Collection Center by ID (No)
        Task<RecycleCollectionCenter> GetRecycleCollectionCenterByIDAsync(long No);

        // Get Recycle Collection Centers by a specific version (if applicable)
        // Task<IEnumerable<RecycleCollectionCenter>> GetRecycleCollectionCentersByVersionAsync(string version);

        // Export Recycle Collection Centers to an Excel file (optional, if needed)
        Task<byte[]> ExportRecycleCollectionCentersToExcelAsync();
    }
}
