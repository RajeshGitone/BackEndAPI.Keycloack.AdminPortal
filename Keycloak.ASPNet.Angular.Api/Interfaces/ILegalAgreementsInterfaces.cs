using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options for Legal Agreements
using Microsoft.AspNetCore.Http; // For IFormFile
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface ILegalAgreementsInterfaces
    {
        // Get a Legal Agreement by its ID
        Task<LookUp_Values?> GetLegalAgreementByIdAsync(int id);

        // Get a paginated list of Legal Agreements with optional filtering and sorting
        Task<IEnumerable<LookUp_Values>> GetAllLegalAgreementsAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            LegalAgreementsSortOption? sortOption = null // Optional sorting option (e.g., by description, created date, etc.)
        );

        // Get all Legal Agreements (no pagination)
        Task<IEnumerable<LookUp_Values>> GetLegalAgreementsAsync();

        // Get the total number of Legal Agreements for pagination
        Task<int> GetTotalLegalAgreementsCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if a Legal Agreement with the given description exists
        Task<bool> CheckLegalAgreementExistsAsync(string? description);

        // Create a new Legal Agreement
        Task<LookUp_Values> CreateLegalAgreementAsync(LookUp_Values legalAgreement);

        // Update an existing Legal Agreement
        Task UpdateLegalAgreementAsync(LookUp_Values legalAgreement);

        // Delete an existing Legal Agreement
        Task DeleteLegalAgreementAsync(int id);

        // Import Legal Agreements from an Excel file (if applicable)
        Task<object> ImportLegalAgreementsFromExcelAsync(IFormFile file);

        // Export Legal Agreements to an Excel file
        Task<byte[]> ExportLegalAgreementsToExcelAsync();
    }
}
