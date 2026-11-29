using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options defined for DeActivationReasons
using Microsoft.AspNetCore.Http; // For IFormFile
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IDeActivationReasonsInterfaces
    {
        // Get a DeActivationReason by its ID
        Task<DeActivationReasons?> GetDeActivationReasonByIdAsync(int id);

        // Get a paginated list of DeActivationReasons with optional filtering and sorting
        Task<IEnumerable<DeActivationReasons>> GetAllDeActivationReasonsAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            DeActivationReasonsSortOption? sortOption = null // Optional sorting option (e.g., by description, created date, etc.)
        );

        // Get all DeActivationReasons (no pagination)
        Task<IEnumerable<DeActivationReasons>> GetDeActivationReasonsAsync();

        // Get the total number of DeActivationReasons for pagination
        Task<int> GetTotalDeActivationReasonCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if a DeActivationReason with the given description or key exists
        Task<bool> CheckDeActivationReasonExistsAsync(string? description,int? cityid);

        // Create a new DeActivationReason
        Task<DeActivationReasons> CreateDeActivationReasonAsync(DeActivationReasons deActivationReason);

        // Update an existing DeActivationReason
        Task UpdateDeActivationReasonAsync(DeActivationReasons deActivationReason);

        // Delete an existing DeActivationReason
        Task DeleteDeActivationReasonAsync(int id);

        // Import DeActivationReasons from an Excel file
        Task<object> ImportDeActivationReasonsFromExcelAsync(IFormFile file);

        // Export DeActivationReasons to an Excel file
        Task<byte[]> ExportDeActivationReasonsToExcelAsync();
    }
}
