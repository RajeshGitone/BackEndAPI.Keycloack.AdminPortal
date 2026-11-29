using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options defined for RejectedReasons
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http; // For IFormFile

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IRejectedReasonsInterface
    {
        // Get a RejectedReason by its LineID
        Task<Rejectedreasons?> GetRejectedReasonByIdAsync(decimal lineId);

        // Get a paginated list of RejectedReasons with optional filtering and sorting
        Task<IEnumerable<Rejectedreasons>> GetAllRejectedReasonsAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            RejectedReasonsSortOption? sortOption = null // Optional sorting option (e.g., by category, description, etc.)
        );

        // Get all RejectedReasons (no pagination)
        Task<IEnumerable<Rejectedreasons>> GetRejectedReasonsAsync();

        // Get the total number of RejectedReasons for pagination
        Task<int> GetTotalRejectedReasonCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if a RejectedReason with the given category exists
        Task<bool> CheckRejectedReasonExistsAsync(string? category, string? description);

        // Create a new RejectedReason
        Task<Rejectedreasons> CreateRejectedReasonAsync(Rejectedreasons rejectedReason);

        // Update an existing RejectedReason
        Task UpdateRejectedReasonAsync(Rejectedreasons rejectedReason);

        // Delete an existing RejectedReason
        Task DeleteRejectedReasonAsync(decimal lineId);

        // Import RejectedReasons from an Excel file
        Task<object> ImportRejectedReasonsFromExcelAsync(IFormFile file);

        // Export RejectedReasons to an Excel file
        Task<byte[]> ExportRejectedReasonsToExcelAsync();
    }
}
