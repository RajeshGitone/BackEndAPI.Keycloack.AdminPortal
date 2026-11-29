using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options for UOM
using Microsoft.AspNetCore.Http; // For IFormFile
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IUOMInterfaces
    {
        // Get a UOM by its ID
        Task<LookUp_Values?> GetUOMByIdAsync(int id);

        // Get a paginated list of UOMs with optional filtering and sorting
        Task<IEnumerable<LookUp_Values?>> GetAllUOMsAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            UOMSortOption? sortOption = null // Optional sorting option (e.g., by description, created date, etc.)
        );

        // Get all UOMs (no pagination)
        Task<IEnumerable<LookUp_Values>> GetUOMsAsync();

        // Get the total number of UOMs for pagination
        Task<int> GetTotalUOMCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if a UOM with the given description exists
        Task<bool> CheckUOMExistsAsync(string? description);

        // Create a new UOM
        Task<LookUp_Values> CreateUOMAsync(LookUp_Values uom);

        // Update an existing UOM
        Task UpdateUOMAsync(LookUp_Values uom);

        // Delete an existing UOM
        Task DeleteUOMAsync(int id);

        // Import UOMs from an Excel file (if applicable)
        Task<object> ImportUOMsFromExcelAsync(IFormFile file);

        // Export UOMs to an Excel file
        Task<byte[]> ExportUOMsToExcelAsync();
    }
}
