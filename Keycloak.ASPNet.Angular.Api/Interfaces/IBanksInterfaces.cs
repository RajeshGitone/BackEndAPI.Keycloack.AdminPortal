using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options defined for Bank
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http; // For IFormFile

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IBanksInterface
    {
        // Get a Bank by its ID
        Task<Banks?> GetBankByIdAsync(int bankId);

        // Get a paginated list of Banks with optional filtering and sorting
        Task<IEnumerable<Banks>> GetAllBanksAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            BanksSortOption? sortOption = null // Optional sorting option (e.g., by bank name, IBAN, etc.)
        );

        // Get all Banks (no pagination)
        Task<IEnumerable<Banks>> GetBanksAsync();

        // Get the total number of Banks for pagination
        Task<int> GetTotalBankCountAsync(string? searchTerm = null, string? filterCriteria = null);  // Updated

        // Check if a bank with the given name exists
        Task<bool> CheckBankExistsAsync(string? bankName);

        // Create a new Bank
        Task<Banks> CreateBankAsync(Banks banks);

        // Update an existing Bank
        Task UpdateBankAsync(Banks banks);

        // Delete an existing Bank
        Task DeleteBankAsync(int bankId);

        // Import Banks from an Excel file
        Task<object> ImportBanksFromExcelAsync(IFormFile file);

        // Export Banks to an Excel file
        Task<byte[]> ExportBanksToExcelAsync();
    }
}
