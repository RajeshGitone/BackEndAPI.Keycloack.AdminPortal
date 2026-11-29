using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options defined for RescheduleReasons
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http; // For IFormFile

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IRescheduleReasonInterface
    {
        // Get a RescheduleReason by its LineId
        Task<RescheduleReason?> GetRescheduleReasonByIdAsync(int lineId);

        // Get a paginated list of RescheduleReasons with optional filtering and sorting
        Task<IEnumerable<RescheduleReason>> GetAllRescheduleReasonsAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            RescheduleReasonSortOption? sortOption = null // Optional sorting option (e.g., by category, description, etc.)
        );

        // Get all RescheduleReasons (no pagination)
        Task<IEnumerable<RescheduleReason>> GetRescheduleReasonsAsync();

        // Get the total number of RescheduleReasons for pagination
        Task<int> GetTotalRescheduleReasonCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if a RescheduleReason with the given category exists
       
        Task<bool> CheckRescheduleReasonExistsAsync(string? description, int excludedId);
        // Create a new RescheduleReason
        Task<RescheduleReason> CreateRescheduleReasonAsync(RescheduleReason rescheduleReason);

        // Update an existing RescheduleReason
        Task UpdateRescheduleReasonAsync(RescheduleReason rescheduleReason);

        // Delete an existing RescheduleReason
        Task DeleteRescheduleReasonAsync(int lineId);

        // Import RescheduleReasons from an Excel file
        Task<object> ImportRescheduleReasonsFromExcelAsync(IFormFile file);

        // Export RescheduleReasons to an Excel file
        Task<byte[]> ExportRescheduleReasonsToExcelAsync();
    }
}
