using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IDropoff_LocationsInterface
    {
        // Get a Dropoff_Locations by its id
        Task<Dropoff_Locations> GetDropoff_LocationsByIdAsync();

        // Get a paginated list of Dropoff_Locations with optional filtering, searching, and sorting
        Task<IEnumerable<Dropoff_Locations>> GetDropoff_LocationsByNameAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm=null,
            string? filterCriteria=null,
            Dropoff_LocationsSortOption? sortOption=null
            );

        // Get the total number of Dropoff_Locations for pagination purposes
        Task<int> GetTotalDropoff_LocationsCountAsync(string? searchTerm,string? filterCriteria);

        // Check if a LookUp_Header with the given description exists
        Task<bool> CheckDropoff_LocationsExistsAsync(string? LocationName);

        // Create a new Dropoff_Locations
        Task<Dropoff_Locations> CreateDropoff_LocationsAsync(Dropoff_Locations dropOfLocations);

        // Update an existing Dropoff_Locations
        Task UpdateDropoff_LocationsAsync(Dropoff_Locations dropOfLocations);

        // Delete an existing Dropoff_Locations by its ID
        Task DeleteDropoff_LocationsAsync(int locId);

        // Import Dropoff_Locations from an Excel file (optional, if needed)
        Task<object> ImportDropoff_LocationsFromExcelAsync(IFormFile file);

        // Export Dropoff_Locations to an Excel file (optional, if needed)
        Task<byte[]> ExportDropoff_LocationsToExcelAsync();
    }
}
