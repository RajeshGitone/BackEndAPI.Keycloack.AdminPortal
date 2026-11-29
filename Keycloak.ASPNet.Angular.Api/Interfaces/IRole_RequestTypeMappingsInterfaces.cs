using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options defined for Role_RequestTypeMapping
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http; // For IFormFile

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IRoleRequestTypeMappingInterfaces
    {
        // Get a Role_RequestTypeMapping by its ID
        Task<Role_RequestTypeMappings?> GetRoleRequestTypeMappingByIdAsync(int mappingId);

        // Get a paginated list of Role_RequestTypeMappings with optional filtering and sorting
        Task<IEnumerable<Role_RequestTypeMappings>> GetRoleRequestTypeMappingsPaginationAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null, // Optional filter criteria (e.g., by role or request type)
            RoleRequestTypeMappingSortOption? sortOption = null // Optional sorting option (e.g., by role name, request type, etc.)
        );

        // Get all Role_RequestTypeMappings (no pagination)
        Task<IEnumerable<Role_RequestTypeMappings>> GetRoleRequestTypeMappingsAsync();

        // Get the total number of Role_RequestTypeMappings for pagination
        Task<int> GetTotalRoleRequestTypeMappingCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if a Role_RequestTypeMapping with the given role and request type exists
        Task<bool> CheckRoleRequestTypeMappingExistsAsync(int? smartsortRoleId, int? requestTypeRoleId);

        // Create a new Role_RequestTypeMapping
        Task<Role_RequestTypeMappings> CreateRoleRequestTypeMappingAsync(Role_RequestTypeMappings roleRequestTypeMapping);

        // Update an existing Role_RequestTypeMapping
        Task UpdateRoleRequestTypeMappingAsync(Role_RequestTypeMappings roleRequestTypeMapping);

        // Delete an existing Role_RequestTypeMapping
        Task DeleteRoleRequestTypeMappingAsync(Role_RequestTypeMappings role_RequestTypeMappings);

        // Import Role_RequestTypeMappings from an Excel file
        Task<object> ImportRoleRequestTypeMappingsFromExcelAsync(IFormFile file);

        // Export Role_RequestTypeMappings to an Excel file
        Task<byte[]> ExportRoleRequestTypeMappingsToExcelAsync();
    }
}
