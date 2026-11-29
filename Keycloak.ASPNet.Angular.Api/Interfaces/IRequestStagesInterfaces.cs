using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options defined for RequestStages
using Microsoft.AspNetCore.Http; // For IFormFile
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IRequestStagesInterfaces
    {
        // Get a RequestStage by its ID
        Task<RequestStages?> GetRequestStageByIdAsync(int id);

        // Get a paginated list of RequestStages with optional filtering and sorting
        Task<IEnumerable<RequestStages>> GetAllRequestStagesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            RequestStagesSortOption? sortOption = null // Optional sorting option (e.g., by pending stage number, status, etc.)
        );

        // Get all RequestStages (no pagination)
        Task<IEnumerable<RequestStages>> GetRequestStagesAsync();

        // Get the total number of RequestStages for pagination
        Task<int> GetTotalRequestStageCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if a RequestStage with the given request type key exists
      
        Task<bool> CheckRequestStageExistsAsync(int? StatusId);

        // Create a new RequestStage
        Task<RequestStages> CreateRequestStagesAsync(RequestStages requestStage);

        // Update an existing RequestStage
        Task UpdateRequestStagesAsync(RequestStages requestStage);

        // Delete an existing RequestStage
        Task DeleteRequestStagesAsync(int id);

        // Import RequestStages from an Excel file
        Task<object> ImportRequestStagesFromExcelAsync(IFormFile file);

        // Export RequestStages to an Excel file
        Task<byte[]> ExportRequestStagesToExcelAsync();
    }
}
