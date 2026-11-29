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

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class LookUpHeaderRepository : ILookUpHeaderInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<LookUpHeaderRepository> _logger;

        // Injecting dependencies via constructor
        public LookUpHeaderRepository(ApplicationDBContext dbContext, ILogger<LookUpHeaderRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        // Get a LookUp_Header by its ID
        public async Task<LookUp_Header?> GetLookUpHeaderByIdAsync(int lookId)
        {
            return await _dbContext.LookUp_Header
                .FirstOrDefaultAsync(l => l.LookId == lookId);
        }

        // Get a LookUp_Header by its Description
        public async Task<LookUp_Header?> GetLookUpHeaderByDescriptionAsync(string? description)
        {
            return await _dbContext.LookUp_Header
                .FirstOrDefaultAsync(l => l.Description == description);
        }

        // Get all LookUp_Header records
        public async Task<IEnumerable<LookUp_Header>> GetAllLookUpHeadersAsync()
        {
            return await _dbContext.LookUp_Header.ToListAsync();
        }

        // Check if a LookUp_Header exists by Description
        public async Task<bool> CheckLookUpHeaderExistsAsync(string? description)
        {
            if (string.IsNullOrEmpty(description))
            {
                return false;
            }

            return await _dbContext.LookUp_Header
                .AnyAsync(l => l.Description == description);
        }

        // Get a paginated list of LookUp_Headers with optional filtering and sorting
        public async Task<IEnumerable<LookUp_Header>> GetLookUpHeadersAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null, // Optional filter for LookUpHeader
            LookUpHeaderSortOption? sortOption = null) // Enum for sorting
        {
            var query = _dbContext.LookUp_Header.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(l =>
                                    l.Description.Contains(searchTerm) ||
                                    l.ArDescription.Contains(searchTerm) ||
                                    l.MajorCat.Contains(searchTerm) ||
                                    l.ArMajorCat.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(l =>
                                    l.Description.Contains(filterCriteria) ||
                                    l.ArDescription.Contains(filterCriteria) ||
                                    l.MajorCat.Contains(filterCriteria) ||
                                    l.ArMajorCat.Contains(filterCriteria));
            }

            // Apply sorting based on LookUpHeaderSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    LookUpHeaderSortOption.LookIdAscending => query.OrderBy(l => l.LookId),
                    LookUpHeaderSortOption.LookIdDescending => query.OrderByDescending(l => l.LookId),
                    LookUpHeaderSortOption.DescriptionAscending => query.OrderBy(l => l.Description),
                    LookUpHeaderSortOption.DescriptionDescending => query.OrderByDescending(l => l.Description),
                    LookUpHeaderSortOption.MajorCatAscending => query.OrderBy(l => l.MajorCat),
                    LookUpHeaderSortOption.MajorCatDescending => query.OrderByDescending(l => l.MajorCat),
                    LookUpHeaderSortOption.ArDescriptionAscending => query.OrderBy(l => l.ArDescription),
                    LookUpHeaderSortOption.ArDescriptionDescending => query.OrderByDescending(l => l.ArDescription),
                    LookUpHeaderSortOption.ArMajorCatAscending => query.OrderBy(l => l.ArMajorCat),
                    LookUpHeaderSortOption.ArMajorCatDescending => query.OrderByDescending(l => l.ArMajorCat),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // Create a new LookUp_Header
        public async Task<LookUp_Header> CreateLookUpHeaderAsync(LookUp_Header lookUpHeader)
        {
            _dbContext.LookUp_Header.Add(lookUpHeader);
            await _dbContext.SaveChangesAsync();
            return lookUpHeader;
        }

        // Delete a LookUp_Header by its ID
        public async Task DeleteLookUpHeaderAsync(int lookUpHeaderId)
        {
            var existingLookUpHeader = await _dbContext.LookUp_Header.FindAsync(lookUpHeaderId);
            if (existingLookUpHeader == null)
            {
                throw new KeyNotFoundException("LookUp_Header not found.");
            }

            _dbContext.LookUp_Header.Remove(existingLookUpHeader);
            await _dbContext.SaveChangesAsync();
        }

        // Import LookUp_Headers from an Excel file
        public async Task<object> ImportLookUpHeadersFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var lookUpHeaders = new List<LookUp_Header>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var description = worksheet.Cells[row, 1].Text;
                var majorCat = worksheet.Cells[row, 2].Text;
                var arDescription = worksheet.Cells[row, 3].Text;
                var arMajorCat = worksheet.Cells[row, 4].Text;

                var lookUpHeader = new LookUp_Header
                {
                    Description = description,
                    MajorCat = majorCat,
                    ArDescription = arDescription,
                    ArMajorCat = arMajorCat
                };

                lookUpHeaders.Add(lookUpHeader);
            }

            // Add LookUp_Headers to the database
            if (lookUpHeaders.Any())
            {
                await _dbContext.LookUp_Header.AddRangeAsync(lookUpHeaders);
                await _dbContext.SaveChangesAsync();
            }

            return new { message = "LookUp_Headers imported successfully." };
        }

        // Export LookUp_Headers to an Excel file
        public async Task<byte[]> ExportLookUpHeadersToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("LookUpHeaders");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "Description";
            worksheet.Cells[1, 2].Value = "MajorCat";
            worksheet.Cells[1, 3].Value = "ArDescription";
            worksheet.Cells[1, 4].Value = "ArMajorCat";

            // Retrieve the list of LookUp_Headers from the database
            var lookUpHeaders = await _dbContext.LookUp_Header.ToListAsync();

            // Write data to the worksheet
            for (int i = 0; i < lookUpHeaders.Count; i++)
            {
                var lookUpHeader = lookUpHeaders[i];

                worksheet.Cells[i + 2, 1].Value = lookUpHeader.Description;
                worksheet.Cells[i + 2, 2].Value = lookUpHeader.MajorCat;
                worksheet.Cells[i + 2, 3].Value = lookUpHeader.ArDescription;
                worksheet.Cells[i + 2, 4].Value = lookUpHeader.ArMajorCat;
            }

            // Auto-adjust columns width
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return the file as a byte array
            return package.GetAsByteArray();
        }

        // Get the total count of LookUp_Headers
        public async Task<int> GetTotalLookUpHeaderCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.LookUp_Header.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(l =>
                                    l.Description.Contains(searchTerm) ||
                                    l.ArDescription.Contains(searchTerm) ||
                                    l.MajorCat.Contains(searchTerm) ||
                                    l.ArMajorCat.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(l =>
                                    l.Description.Contains(filterCriteria) ||
                                    l.ArDescription.Contains(filterCriteria) ||
                                    l.MajorCat.Contains(filterCriteria) ||
                                    l.ArMajorCat.Contains(filterCriteria));
            }

            return await query.CountAsync();
        }

        // Update a LookUp_Header
        public async Task UpdateLookUpHeaderAsync(LookUp_Header lookUpHeader)
        {
            _dbContext.LookUp_Header.Update(lookUpHeader);
            await _dbContext.SaveChangesAsync();
          
        }

    }
}
