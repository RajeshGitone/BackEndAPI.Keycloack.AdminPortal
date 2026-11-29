using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options defined for PromotionTypes
using Microsoft.AspNetCore.Http; // For IFormFile
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IPromotionTypesInterfaces
    {
        // Get a PromotionType by its ID
        Task<PromotionTypes?> GetPromotionTypeByIdAsync(int id);

        // Get a paginated list of PromotionTypes with optional filtering and sorting
        Task<IEnumerable<PromotionTypes>> GetAllPromotionTypesAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            PromotionTypesSortOption? sortOption = null // Optional sorting option (e.g., by promotion name, created date, etc.)
        );

        // Get all PromotionTypes (no pagination)
        Task<IEnumerable<PromotionTypes>> GetPromotionTypesAsync();

        // Get the total number of PromotionTypes for pagination
        Task<int> GetTotalPromotionTypeCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if a PromotionType with the given name or key exists
        Task<bool> CheckPromotionTypeExistsAsync(string? promotionName, int? cityId);

        // Create a new PromotionType
        Task<PromotionTypes> CreatePromotionTypeAsync(PromotionTypes promotionType);

        // Update an existing PromotionType
        Task UpdatePromotionTypeAsync(PromotionTypes promotionType);

        // Delete an existing PromotionType
        Task DeletePromotionTypeAsync(int id);

        // Import PromotionTypes from an Excel file
        Task<object> ImportPromotionTypesFromExcelAsync(IFormFile file);

        // Export PromotionTypes to an Excel file
        Task<byte[]> ExportPromotionTypesToExcelAsync();
        Task GetPromotionTypeByIdAsync(int? promotionId);
    }
}
