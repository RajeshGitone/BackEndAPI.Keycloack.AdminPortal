using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options defined for LookUp_Values
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http; // For IFormFile

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface ILookUpValuesInterface
    {
        // Get a LookUp_Values by its ValueId
        Task<LookUp_Values?> GetLookUpValueByIdAsync(int valueId);

        // Get a paginated list of LookUp_Values with optional filtering and sorting
        Task<IEnumerable<LookUp_Values>> GetAllLookUpValuesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,       // Optional search term (e.g., Description, Category, etc.)
            string? filterCriteria = null,   // Optional filter criteria (e.g., category, agreement)
            LookUpValuesSortOption? sortOption = null // Optional sorting option (e.g., by Description, Category, etc.)
        );

        // Get all LookUp_Values (no pagination)
        Task<IEnumerable<LookUp_Values>> GetLookUpValuesAsync();

        // Get the total number of LookUp_Values for pagination
        Task<int> GetTotalLookUpValueCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if a LookUp_Values entry with the given Description or any other criteria exists
        Task<bool> CheckLookUpValueExistsAsync(string? description);

        // Create a new LookUp_Values entry
        Task<LookUp_Values> CreateLookUpValueAsync(LookUp_Values lookUpValue);

        // Update an existing LookUp_Values entry
        Task UpdateLookUpValueAsync(LookUp_Values lookUpValue);

        // Delete an existing LookUp_Values entry
        Task DeleteLookUpValueAsync(int valueId);

        // Import LookUp_Values from an Excel file
        Task<object> ImportLookUpValuesFromExcelAsync(IFormFile file);

        // Export LookUp_Values to an Excel file
        Task<byte[]> ExportLookUpValuesToExcelAsync();
    }
}
