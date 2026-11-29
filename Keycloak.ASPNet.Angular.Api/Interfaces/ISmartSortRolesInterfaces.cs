using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options defined for SmartSortRoles
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http; // For IFormFile

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface ISmartSortRolesInterfaces
    {
        // Get a SmartSortRole by its ID
        Task<SmartSort_Roles?> GetSmartSortRoleByIdAsync(int roleId);

        // Get a paginated list of SmartSortRoles with optional filtering and sorting
        Task<IEnumerable<SmartSort_Roles>> GetAllSmartSortRolesAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            SmartSortRolesSortOption? sortOption = null // Optional sorting option (e.g., by role name, created date, etc.)
        );

        // Get all SmartSortRoles (no pagination)
        Task<IEnumerable<SmartSort_Roles>> GetSmartSortRolesAsync();

        // Get the total number of SmartSortRoles for pagination
        Task<int> GetTotalSmartSortRoleCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if a SmartSortRole with the given name exists
        Task<bool> CheckSmartSortRoleExistsAsync(string? reqSubtype,int cityId);

        // Create a new SmartSortRole
        Task<SmartSort_Roles> CreateSmartSortRoleAsync(SmartSort_Roles smartSortRole);

        // Update an existing SmartSortRole
        Task UpdateSmartSortRoleAsync(SmartSort_Roles smartSortRole);

        // Delete an existing SmartSortRole
        Task DeleteSmartSortRoleAsync(int roleId);

        // Import SmartSortRoles from an Excel file
        Task<object> ImportSmartSortRolesFromExcelAsync(IFormFile file);

        // Export SmartSortRoles to an Excel file
        Task<byte[]> ExportSmartSortRolesToExcelAsync();
    }
}
