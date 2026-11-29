using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options defined for BusinessHours
using Microsoft.AspNetCore.Http; // For IFormFile
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IBusinessHoursInterfaces
    {
        // Get a BusinessHour by its ID
        Task<BusinessHours?> GetBusinessHourByIdAsync(long id);

        // Get a paginated list of BusinessHours with optional filtering and sorting
        Task<IEnumerable<BusinessHours?>> GetAllBusinessHoursAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            BusinessHoursSortOption? sortOption = null // Optional sorting option (e.g., by day of the week, user ID, etc.)
        );

        // Get all BusinessHours (no pagination)
        Task<IEnumerable<BusinessHours?>> GetBusinessHoursAsync();

        // Get the total number of BusinessHours for pagination
        Task<int> GetTotalBusinessHoursCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if a BusinessHour exists for a specific user
        Task<bool> CheckBusinessHourExistsAsync(int? userId, string? dayOfWeek, long? excludeId = null);

        // Create a new BusinessHour
        Task<BusinessHours?> CreateBusinessHourAsync(BusinessHours businessHour);

        // Update an existing BusinessHour
        Task UpdateBusinessHourAsync(BusinessHours businessHour);

        // Delete an existing BusinessHour
        Task DeleteBusinessHourAsync(long id);

        // Import BusinessHours from an Excel file
        Task<object> ImportBusinessHoursFromExcelAsync(IFormFile file);

        // Export BusinessHours to an Excel file
        Task<byte[]> ExportBusinessHoursToExcelAsync();
    }
}
