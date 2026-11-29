using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface ICategoryPointsInterface
    {
        // Get a CategoryPoint by its ID
        Task<CategoryPoints?> GetCategoryPointByIdAsync(int pointId);

        // Get a paginated list of CategoryPoints with optional filtering and sorting
        Task<IEnumerable<CategoryPoints>> GetAllCategoryPointsAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            CategoryPointsSortOption? sortOption = null // Optional sorting option (e.g., by category name, price, etc.)
        );

        // Get all CategoryPoints (no pagination)
        Task<IEnumerable<CategoryPoints>> GetCategoryPointsAsync();

        // Get the total number of CategoryPoints for pagination
        Task<int> GetTotalCategoryPointCountAsync(string? searchTerm,string? filterCriteria);

        // Check if a CategoryPoint with the given name exists
        //Task<bool> CheckCategoryPointExistsAsync(string? categoryName);

        Task<bool> CheckCategoryPointExistsAsync(
             string? categoryName,
             int? zoneId,
             int? cityId,
             int? catId,
             string? materialType,
             string? requestType,
             string? userType
         );

        // Create a new CategoryPoint
        Task<CategoryPoints> CreateCategoryPointAsync(CategoryPoints categoryPoint);

        // Update an existing CategoryPoint
        Task UpdateCategoryPointAsync(CategoryPoints categoryPoint);

        // Delete an existing CategoryPoint
        Task DeleteCategoryPointAsync(int pointId);

        // Import CategoryPoints from an Excel file
        Task<object> ImportCategoryPointsFromExcelAsync(IFormFile file);

        // Export CategoryPoints to an Excel file
        Task<byte[]> ExportCategoryPointsToExcelAsync();
    }
}
