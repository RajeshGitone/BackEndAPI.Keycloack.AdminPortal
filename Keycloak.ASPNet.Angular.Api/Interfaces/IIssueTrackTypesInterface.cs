using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options defined for IssueTrackTypes
using Microsoft.AspNetCore.Http; // For IFormFile
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IIssueTrackTypesInterface
    {
        // Get an IssueTrackType by its ID
        Task<IssueTrackTypes?> GetIssueTrackTypeByIdAsync(int id);

        // Get a paginated list of IssueTrackTypes with optional filtering and sorting
        Task<IEnumerable<IssueTrackTypes>> GetAllIssueTrackTypesAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            IssueTrackTypesSortOption? sortOption = null // Optional sorting option (e.g., by name, created date, etc.)
        );

        // Get all IssueTrackTypes (no pagination)
        Task<IEnumerable<IssueTrackTypes>> GetIssueTrackTypesAsync();

        // Get the total number of IssueTrackTypes for pagination
        Task<int> GetTotalIssueTrackTypeCountAsync(string? searchTerm = null, string? filterCriteria = null);

        // Check if an IssueTrackType with the given name exists
        Task<bool> CheckIssueTrackTypeExistsAsync(string? name);

        // Create a new IssueTrackType
        Task<IssueTrackTypes> CreateIssueTrackTypeAsync(IssueTrackTypes issueTrackType);

        // Update an existing IssueTrackType
        Task UpdateIssueTrackTypeAsync(IssueTrackTypes issueTrackType);

        // Delete an existing IssueTrackType
        Task DeleteIssueTrackTypeAsync(int id);

        // Import IssueTrackTypes from an Excel file
        Task<object> ImportIssueTrackTypesFromExcelAsync(IFormFile file);

        // Export IssueTrackTypes to an Excel file
        Task<byte[]> ExportIssueTrackTypesToExcelAsync();
    }
}
