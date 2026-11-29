using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IZoneInterfaces
    {
        // Get a Zone by its ID
        Task<Zones?> GetZoneByIdAsync(int zoneId);
        // Get a paginated list of zones with optional filtering and sorting
        Task<IEnumerable<Zones>> GetAllZonesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null, 
            string? filterCriteria = null, 
            ZoneSortOption? sortOption = null
        );
        Task<IEnumerable<Zones>> GetZonesAsync();

        // Get the total number of zones for pagination
        Task<int> GetTotalZoneCountAsync(string? searchTerm,string? filterCriteria);
        Task<int> GetTotalZoneCountAsync();

        // Check if a zone with the given name exists
        Task<bool> CheckZoneExistsAsync(string? zoneName, int cityId);

        Task<IEnumerable<Zones>> GetZonesByCityIdAsync(int cityId);

        // Create a new Zone
        Task<Zones> CreateZoneAsync(Zones zone);

        // Update an existing Zone
        Task UpdateZoneAsync(Zones zone);

        // Delete an existing Zone
        Task DeleteZoneAsync(int zoneId);

        // Import zones from an Excel file
        Task<object> ImportZonesFromExcelAsync(IFormFile file);

        // Export zones to an Excel file
        Task<byte[]> ExportZonesToExcelAsync();
    }
}
