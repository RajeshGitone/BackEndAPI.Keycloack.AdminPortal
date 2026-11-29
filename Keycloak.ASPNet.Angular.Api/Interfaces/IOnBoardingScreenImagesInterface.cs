using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options defined for OnBoardingScreenImages
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http; // For IFormFile

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IOnBoardingScreenImagesInterface
    {
        // Get an OnBoardingScreenImage by its Id
        Task<OnBoardingScreenImages?> GetOnBoardingScreenImageByIdAsync(int id);

        // Get a paginated list of OnBoardingScreenImages with optional filtering and sorting
        Task<IEnumerable<OnBoardingScreenImages>> GetAllOnBoardingScreenImagesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null, // Optional search term for filtering
            string? filterCriteria = null, // Optional additional filter criteria
            OnBoardingScreenImagesSortOption? sortOption = null // Optional sorting option (e.g., by order number, title, etc.)
        );

        // Get all OnBoardingScreenImages (no pagination)
        Task<IEnumerable<OnBoardingScreenImages>> GetOnBoardingScreenImagesAsync();

        // Get the total number of OnBoardingScreenImages for pagination
        Task<int> GetTotalOnBoardingScreenImageCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if an OnBoardingScreenImage with the given title exists
        Task<bool> CheckOnBoardingScreenImageExistsAsync(string? title);

        // Create a new OnBoardingScreenImage
        Task<OnBoardingScreenImages> CreateOnBoardingScreenImageAsync(OnBoardingScreenImages onBoardingScreenImage);

        // Update an existing OnBoardingScreenImage
        Task UpdateOnBoardingScreenImageAsync(OnBoardingScreenImages onBoardingScreenImage);

        // Delete an existing OnBoardingScreenImage by its Id
        Task DeleteOnBoardingScreenImageAsync(int id);

        // Import OnBoardingScreenImages from an Excel file
        Task<object> ImportOnBoardingScreenImagesFromExcelAsync(IFormFile file);

        // Export OnBoardingScreenImages to an Excel file
        Task<byte[]> ExportOnBoardingScreenImagesToExcelAsync();
    }
}
