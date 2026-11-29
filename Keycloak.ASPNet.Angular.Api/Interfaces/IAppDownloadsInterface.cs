using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // If you have sort options defined for AppDownloads
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http; // For IFormFile

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IAppDownloadsInterface
    {
        // Get an AppDownload by its ID
        Task<AppDownloads?> GetAppDownloadByIdAsync(int id);

        // Get a paginated list of AppDownloads with optional filtering, searching, and sorting
        Task<IEnumerable<AppDownloads>> GetAppDownloadsAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null, // Optional search term (e.g., for download counts or date)
            string? filterCriteria = null, // Optional filter criteria (e.g., filtering by specific criteria)
            AppDownloadsSortOption? sortOption = null // Optional sorting option (e.g., by download count, date, etc.)
        );

        // Get all AppDownloads (no pagination)
        Task<IEnumerable<AppDownloads>> GetAllAppDownloadsAsync();

        // Get the total number of AppDownloads for pagination purposes
        Task<int> GetTotalAppDownloadsCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if an AppDownload with the given counts exists (you can change the logic based on your needs)
        Task<bool> CheckAppDownloadExistsAsync(DateTime? createddatetime,int? id = null);

        // Create a new AppDownload
        Task<AppDownloads> CreateAppDownloadAsync(AppDownloads appDownload);

        // Update an existing AppDownload
        Task UpdateAppDownloadAsync(AppDownloads appDownload);

        // Delete an existing AppDownload by its ID
        Task DeleteAppDownloadAsync(int id);

        // Import AppDownloads from an Excel file (optional, if needed)
        Task<object> ImportAppDownloadsFromExcelAsync(IFormFile file);

        // Export AppDownloads to an Excel file (optional, if needed)
        Task<byte[]> ExportAppDownloadsToExcelAsync();
    }
}
