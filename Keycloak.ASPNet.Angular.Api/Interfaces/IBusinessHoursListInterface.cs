using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options defined for BusinessHoursList
using Microsoft.AspNetCore.Http; // For IFormFile
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IBusinessHoursListInterface
    {
        // Get a BusinessHour by its UserId and DayOfWeek
        Task<BusinessHoursList?> GetBusinessHourByUserIdAndDayAsync(int? userId, string dayOfWeek);

        // Get a paginated list of BusinessHours with optional filtering and sorting
        Task<IEnumerable<BusinessHoursList?>> GetAllBusinessHoursAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            BusinessHoursSortOption? sortOption = null // Optional sorting option (e.g., by day of the week, user ID, etc.)
        );

        // Get all BusinessHours (no pagination)
        Task<IEnumerable<BusinessHoursList>> GetBusinessHoursAsync();

        // Get the total number of BusinessHours for pagination
        Task<int> GetTotalBusinessHoursCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if a BusinessHour exists for a specific user and day of the week
        Task<bool> CheckBusinessHourExistsAsync(int? userId, string dayOfWeek);

        // Create a new BusinessHour record
        //Task<BusinessHoursList> CreateBusinessHourAsync(BusinessHoursList businessHour);

        // Update an existing BusinessHour record
       // Task UpdateBusinessHourAsync(BusinessHoursList businessHour);

        // Delete an existing BusinessHour record
       // Task DeleteBusinessHourAsync(int userId, string dayOfWeek);

        // Import BusinessHours from an Excel file
        Task<object> ImportBusinessHoursFromExcelAsync(IFormFile file);

        // Export BusinessHours to an Excel file
        Task<byte[]> ExportBusinessHoursToExcelAsync();
    }
}
