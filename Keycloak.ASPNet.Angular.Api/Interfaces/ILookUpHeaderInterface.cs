using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options defined for LookUp_Header
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http; // For IFormFile

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface ILookUpHeaderInterface
    {
        // Get a LookUp_Header by its ID
        Task<LookUp_Header?> GetLookUpHeaderByIdAsync(int lookId);

        // Get a paginated list of LookUp_Headers with optional filtering, searching, and sorting
        Task<IEnumerable<LookUp_Header>> GetLookUpHeadersAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null, // Optional search term (e.g., for description or major category)
            string? filterCriteria = null, // Optional filter criteria
            LookUpHeaderSortOption? sortOption = null // Optional sorting option (e.g., by description, major category, etc.)
        );

        // Get all LookUp_Headers (no pagination)
        Task<IEnumerable<LookUp_Header>> GetAllLookUpHeadersAsync();

        // Get the total number of LookUp_Headers for pagination purposes
        Task<int> GetTotalLookUpHeaderCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if a LookUp_Header with the given description exists
        Task<bool> CheckLookUpHeaderExistsAsync(string? description);

        // Create a new LookUp_Header
        Task<LookUp_Header> CreateLookUpHeaderAsync(LookUp_Header lookUpHeader);

        // Update an existing LookUp_Header
        Task UpdateLookUpHeaderAsync(LookUp_Header lookUpHeader);

        // Delete an existing LookUp_Header by its ID
        Task DeleteLookUpHeaderAsync(int lookId);

        // Import LookUp_Headers from an Excel file (optional, if needed)
        Task<object> ImportLookUpHeadersFromExcelAsync(IFormFile file);

        // Export LookUp_Headers to an Excel file (optional, if needed)
        Task<byte[]> ExportLookUpHeadersToExcelAsync();
    }
}
