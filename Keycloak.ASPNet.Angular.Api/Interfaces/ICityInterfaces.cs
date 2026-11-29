using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface ICityInterfaces
    {
        // Get a City by its ID
        Task<City?> GetCityByIdAsync(int cityId);

        // Get a paginated list of cities with optional filtering and sorting
        Task<IEnumerable<City>> GetCitiesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null, // Optional search term to filter cities by name or other attributes
            string? filterByRegion = null, // Optional filter criteria for region or other location attributes
            CitySortOption? sortOption = null // Optional sorting option (e.g., by city name, by active status)

        );

        // Get the total number of cities for pagination
        Task<int> GetTotalCityCountAsync(string? searchTerm,string? filterByRegin);

        // Check if a city with the given name or region exists
        Task<bool> CheckCityExistsAsync(string? cityName);

        // Create a new City
        Task<City> CreateCityAsync(City city);

        // Update an existing City
        Task UpdateCityAsync(City city);

        // Delete an existing City
        Task DeleteCityAsync(int cityId);

        // Import cities from an Excel file
        Task<object> ImportCitiesFromExcelAsync(IFormFile file);

        // Export cities to an Excel file
        Task<byte[]> ExportCitiesToExcelAsync();
    }
}
