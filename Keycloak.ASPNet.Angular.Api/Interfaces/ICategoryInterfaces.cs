using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface ICategoriesInterface
    {
        // Get a Category by its ID
        Task<Categories?> GetCategoryByIdAsync(int categoryId);

        Task<Categories?> GetCategoryByCityAndZoneIdAsync(int cityId,int zoneId);

        // Get a paginated list of categories with optional filtering and sorting
        Task<IEnumerable<Categories>> GetAllCategoriesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null, 
            string? filterCriteria = null, 
            CategorySortOption? sortOption = null // Optional sorting option (e.g., by category name, commission, etc.)
        );

        // Get all categories (no pagination)
        Task<IEnumerable<Categories>> GetCategoriesAsync();

        // Get the total number of categories for pagination
        Task<int> GetTotalCategoryCountAsync(string? searchTerm,string? filterCriteria);

        // Check if a category with the given name exists
        Task<bool> CheckCategoryExistsAsync( int CityId,int ZoneId);

        // Create a new Category
        Task<Categories> CreateCategoryAsync(Categories category);

        // Update an existing Category
        Task UpdateCategoryAsync(Categories category);

        // Delete an existing Category
        Task DeleteCategoryAsync(int categoryId);

        // Import categories from an Excel file
        Task<object> ImportCategoriesFromExcelAsync(IFormFile file);

        // Export categories to an Excel file
        Task<byte[]> ExportCategoriesToExcelAsync();
    }
}
