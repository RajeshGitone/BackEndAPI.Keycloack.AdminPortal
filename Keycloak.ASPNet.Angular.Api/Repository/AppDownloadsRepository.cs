using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Microsoft.IdentityModel.Tokens;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class AppDownloadsRepository : IAppDownloadsInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<AppDownloadsRepository> _logger;

        // Injecting dependencies via constructor
        public AppDownloadsRepository(ApplicationDBContext dbContext, ILogger<AppDownloadsRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        // Get an AppDownload by its ID
        public async Task<AppDownloads?> GetAppDownloadByIdAsync(int id)
        {
            return await _dbContext.AppDownloads
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        // Get all AppDownloads records
        public async Task<IEnumerable<AppDownloads>> GetAllAppDownloadsAsync()
        {
            return await _dbContext.AppDownloads.ToListAsync();
        }

        // Get a paginated list of AppDownloads with optional filtering and sorting
        public async Task<IEnumerable<AppDownloads>> GetAppDownloadsAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            AppDownloadsSortOption? sortOption = null) // Enum for sorting
        {
            var query = _dbContext.AppDownloads.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(a =>
                    a.AndroidDownloadCount.ToString().Contains(searchTerm) ||
                    a.IosDownloadCount.ToString().Contains(searchTerm) ||
                    a.CreatedDateTime.ToString().Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(a =>
                    a.AndroidDownloadCount.ToString().Contains(filterCriteria) ||
                    a.IosDownloadCount.ToString().Contains(filterCriteria) ||
                    a.CreatedDateTime.ToString().Contains(filterCriteria));
            }

            // Apply sorting based on AppDownloadsSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    AppDownloadsSortOption.AndroidDownloadCountAscending => query.OrderBy(a => a.AndroidDownloadCount),
                    AppDownloadsSortOption.AndroidDownloadCountDescending => query.OrderByDescending(a => a.AndroidDownloadCount),
                    AppDownloadsSortOption.IosDownloadCountAscending => query.OrderBy(a => a.IosDownloadCount),
                    AppDownloadsSortOption.IosDownloadCountDescending => query.OrderByDescending(a => a.IosDownloadCount),
                    AppDownloadsSortOption.CreatedDateTimeAscending => query.OrderBy(a => a.CreatedDateTime),
                    AppDownloadsSortOption.CreatedDateTimeDescending => query.OrderByDescending(a => a.CreatedDateTime),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }


        // Check if a category with the given name exists (for both create and edit scenarios)
        public async Task<bool> CheckAppDownloadExistsAsync(DateTime? createddatetime, int? id = null)
        {
            // If createddatetime is null, no need to check for existence
            if (!createddatetime.HasValue)
            {
                return false;
            }

            // When editing, we also pass the id of the current record, and ensure it's not considered in the check
            if (id.HasValue)
            {
                return await _dbContext.AppDownloads
                    .AnyAsync(c => c.CreatedDateTime == createddatetime && c.Id != id);  // Exclude the current entity by Id
            }

            // For creating, we simply check if any record exists with the same CreatedDateTime
            return await _dbContext.AppDownloads
                .AnyAsync(c => c.CreatedDateTime == createddatetime);
        }


        // Create a new AppDownload
        public async Task<AppDownloads> CreateAppDownloadAsync(AppDownloads appDownload)
        {
            _dbContext.AppDownloads.Add(appDownload);
            await _dbContext.SaveChangesAsync();
            return appDownload;
        }

        // Update an existing AppDownload
        public async Task UpdateAppDownloadAsync(AppDownloads appDownload)
        {
            _dbContext.AppDownloads.Update(appDownload);
            await _dbContext.SaveChangesAsync();
        }

        // Delete an AppDownload by its ID
        public async Task DeleteAppDownloadAsync(int appDownloadId)
        {
            var existingAppDownload = await _dbContext.AppDownloads.FindAsync(appDownloadId);
            if (existingAppDownload == null)
            {
                throw new KeyNotFoundException("AppDownload not found.");
            }

            _dbContext.AppDownloads.Remove(existingAppDownload);
            await _dbContext.SaveChangesAsync();
        }

        // Import AppDownloads from an Excel file
        public async Task<object> ImportAppDownloadsFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var appDownloads = new List<AppDownloads>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var androidDownloadCount = long.TryParse(worksheet.Cells[row, 1].Text, out var androidCount) ? (long?)androidCount : null;
                var iosDownloadCount = long.TryParse(worksheet.Cells[row, 2].Text, out var iosCount) ? (long?)iosCount : null;
                var createdDateTime = DateTime.TryParse(worksheet.Cells[row, 3].Text, out var createdDate) ? (DateTime?)createdDate : null;

                var appDownload = new AppDownloads
                {
                    AndroidDownloadCount = androidDownloadCount,
                    IosDownloadCount = iosDownloadCount,
                    CreatedDateTime = createdDateTime
                };

                appDownloads.Add(appDownload);
            }

            // Add AppDownloads to the database
            if (appDownloads.Any())
            {
                await _dbContext.AppDownloads.AddRangeAsync(appDownloads);
                await _dbContext.SaveChangesAsync();
            }

            return new { message = "AppDownloads imported successfully." };
        }

        // Export AppDownloads to an Excel file
        public async Task<byte[]> ExportAppDownloadsToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("AppDownloads");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "AndroidDownloadCount";
            worksheet.Cells[1, 2].Value = "IosDownloadCount";
            worksheet.Cells[1, 3].Value = "CreatedDateTime";

            // Retrieve the list of AppDownloads from the database
            var appDownloads = await _dbContext.AppDownloads.ToListAsync();

            // Write data to the worksheet
            for (int i = 0; i < appDownloads.Count; i++)
            {
                var appDownload = appDownloads[i];

                worksheet.Cells[i + 2, 1].Value = appDownload.AndroidDownloadCount;
                worksheet.Cells[i + 2, 2].Value = appDownload.IosDownloadCount;
                worksheet.Cells[i + 2, 3].Value = appDownload.CreatedDateTime;
            }

            // Auto-adjust columns width
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return the file as a byte array
            return package.GetAsByteArray();
        }

        // Get the total count of AppDownloads
        public async Task<int> GetTotalAppDownloadsCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.AppDownloads.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(a =>
                    a.AndroidDownloadCount.ToString().Contains(searchTerm) ||
                    a.IosDownloadCount.ToString().Contains(searchTerm) ||
                    a.CreatedDateTime.ToString().Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(a =>
                    a.AndroidDownloadCount.ToString().Contains(filterCriteria) ||
                    a.IosDownloadCount.ToString().Contains(filterCriteria) ||
                    a.CreatedDateTime.ToString().Contains(filterCriteria));
            }

            return await query.CountAsync();
        }
    }
}
