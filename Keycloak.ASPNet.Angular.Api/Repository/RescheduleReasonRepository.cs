using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using System.Linq;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class RescheduleReasonRepository : IRescheduleReasonInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<RescheduleReasonRepository> _logger;

        // Injecting dependencies via constructor
        public RescheduleReasonRepository(ApplicationDBContext dbContext, ILogger<RescheduleReasonRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        // Get a RescheduleReason by its ID
        public async Task<RescheduleReason?> GetRescheduleReasonByIdAsync(int id)
        {
            return await _dbContext.RescheduleReason
                .FirstOrDefaultAsync(r => r.LineId == id);
        }

        // Get a paginated list of RescheduleReasons with optional filtering and sorting
        public async Task<IEnumerable<RescheduleReason>> GetAllRescheduleReasonsAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null, // Optional filter, can be based on some field
            RescheduleReasonSortOption? sortOption = null) // Enum for sorting
        {
            var query = _dbContext.RescheduleReason.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(r =>
                                    r.Category.Contains(searchTerm) ||
                                    r.ReqCategory.Contains(searchTerm) ||
                                    r.Description.Contains(searchTerm) ||
                                    r.AR_Description.Contains(searchTerm) ||
                                    r.CatDesc.Contains(searchTerm) ||
                                    r.UserType.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(r =>
                                    r.Category.Contains(filterCriteria) ||
                                    r.ReqCategory.Contains(filterCriteria) ||
                                    r.Description.Contains(filterCriteria) ||
                                    r.AR_Description.Contains(filterCriteria) ||
                                    r.CatDesc.Contains(filterCriteria) ||
                                    r.UserType.Contains(filterCriteria));
            }

            // Apply sorting based on RescheduleReasonSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    RescheduleReasonSortOption.LineIdAscending => query.OrderBy(r => r.LineId),
                    RescheduleReasonSortOption.LineIdDescending => query.OrderByDescending(r => r.LineId),
                    RescheduleReasonSortOption.CategoryAscending => query.OrderBy(r => r.Category),
                    RescheduleReasonSortOption.CategoryDescending => query.OrderByDescending(r => r.Category),
                    RescheduleReasonSortOption.DescriptionAscending => query.OrderBy(r => r.Description),
                    RescheduleReasonSortOption.DescriptionDescending => query.OrderByDescending(r => r.Description),
                    RescheduleReasonSortOption.AR_DescriptionAscending => query.OrderBy(r => r.AR_Description),
                    RescheduleReasonSortOption.AR_DescriptionDescending => query.OrderByDescending(r => r.AR_Description),
                    RescheduleReasonSortOption.CatDescAscending => query.OrderBy(r => r.CatDesc),
                    RescheduleReasonSortOption.CatDescDescending => query.OrderByDescending(r => r.CatDesc),
                    RescheduleReasonSortOption.UserTypeAscending => query.OrderBy(r => r.UserType),
                    RescheduleReasonSortOption.UserTypeDescending => query.OrderByDescending(r => r.UserType),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // Get all RescheduleReasons without pagination
        public async Task<IEnumerable<RescheduleReason>> GetRescheduleReasonsAsync()
        {
            return await _dbContext.RescheduleReason.ToListAsync();
        }

        // Get the total number of RescheduleReasons for pagination
        public async Task<int> GetTotalRescheduleReasonCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.RescheduleReason.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(r =>
                                    r.Category.Contains(searchTerm) ||
                                    r.ReqCategory.Contains(searchTerm) ||
                                    r.Description.Contains(searchTerm) ||
                                    r.AR_Description.Contains(searchTerm) ||
                                    r.CatDesc.Contains(searchTerm) ||
                                    r.UserType.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(r =>
                                    r.Category.Contains(filterCriteria) ||
                                    r.ReqCategory.Contains(filterCriteria) ||
                                    r.Description.Contains(filterCriteria) ||
                                    r.AR_Description.Contains(filterCriteria) ||
                                    r.CatDesc.Contains(filterCriteria) ||
                                    r.UserType.Contains(filterCriteria));
            }
            return await query.CountAsync();
        }

        // Check if a RescheduleReason with the given description exists
        public async Task<bool> CheckRescheduleReasonExistsAsync(string? description, int excludedId)
        {
            
            if (string.IsNullOrEmpty(description))
            {
                return false;
            }

            // Check if any other record with the same description exists, excluding the record with the provided id
            return await _dbContext.RescheduleReason
                .AnyAsync(r => r.Description == description && r.LineId != excludedId);
        }


        // Create a new RescheduleReason
        public async Task<RescheduleReason> CreateRescheduleReasonAsync(RescheduleReason rescheduleReason)
        {
            _dbContext.RescheduleReason.Add(rescheduleReason);
            await _dbContext.SaveChangesAsync();
            return rescheduleReason;
        }

        // Update an existing RescheduleReason
        public async Task UpdateRescheduleReasonAsync(RescheduleReason rescheduleReason)
        {
            var existingRescheduleReason = await _dbContext.RescheduleReason.FindAsync(rescheduleReason.LineId);
            if (existingRescheduleReason == null)
            {
                throw new KeyNotFoundException("RescheduleReason not found.");
            }

            existingRescheduleReason.Category = rescheduleReason.Category;
            existingRescheduleReason.Description = rescheduleReason.Description;
            existingRescheduleReason.AR_Description = rescheduleReason.AR_Description;
            existingRescheduleReason.CatDesc = rescheduleReason.CatDesc;
            existingRescheduleReason.UserType = rescheduleReason.UserType;

            _dbContext.RescheduleReason.Update(existingRescheduleReason);
            await _dbContext.SaveChangesAsync();
        }

        // Delete a RescheduleReason by its ID
        public async Task DeleteRescheduleReasonAsync(int id)
        {
            var rescheduleReason = await _dbContext.RescheduleReason.FindAsync(id);
            if (rescheduleReason == null)
            {
                throw new KeyNotFoundException("RescheduleReason not found.");
            }

            _dbContext.RescheduleReason.Remove(rescheduleReason);
            await _dbContext.SaveChangesAsync();
        }

        // Import RescheduleReasons from an Excel file
        public async Task<object> ImportRescheduleReasonsFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var rescheduleReasons = new List<RescheduleReason>();
            var existingRescheduleReasons = new List<RescheduleReason>();
            var newRescheduleReasons = new List<RescheduleReason>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var category = worksheet.Cells[row, 1].Text;
                var description = worksheet.Cells[row, 2].Text;
                var arDescription = worksheet.Cells[row, 3].Text;
                var catDesc = worksheet.Cells[row, 4].Text;
                var userType = worksheet.Cells[row, 5].Text;

                var existingRescheduleReason = await _dbContext.RescheduleReason
                    .FirstOrDefaultAsync(r => r.Category == category);

                if (existingRescheduleReason != null)
                {
                    existingRescheduleReason.Category = category;
                    existingRescheduleReason.Description = description;
                    existingRescheduleReason.AR_Description = arDescription;
                    existingRescheduleReason.CatDesc = catDesc;
                    existingRescheduleReason.UserType = userType;

                    existingRescheduleReasons.Add(existingRescheduleReason); // Track updated reasons
                }
                else
                {
                    var newRescheduleReason = new RescheduleReason
                    {
                        Category = category,
                        Description = description,
                        AR_Description = arDescription,
                        CatDesc = catDesc,
                        UserType = userType
                    };

                    rescheduleReasons.Add(newRescheduleReason);
                    newRescheduleReasons.Add(newRescheduleReason); // Track new reasons separately for response
                }
            }

            // Add new reschedule reasons to the database
            if (rescheduleReasons.Any())
            {
                await _dbContext.RescheduleReason.AddRangeAsync(rescheduleReasons);
                await _dbContext.SaveChangesAsync();
            }

            // Save any updates to existing reschedule reasons
            if (existingRescheduleReasons.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "RescheduleReasons imported successfully.",
                newRecords = newRescheduleReasons.Count,
                existingRecords = existingRescheduleReasons.Count,
                newCategories = newRescheduleReasons.Select(r => r.Description).ToList(),
                existingCategories = existingRescheduleReasons.Select(r => r.Description).ToList()
            };

            return response;
        }

        // Export RescheduleReasons to an Excel file
        public async Task<byte[]> ExportRescheduleReasonsToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("RescheduleReason");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "Category";
            worksheet.Cells[1, 2].Value = "Description";
            worksheet.Cells[1, 3].Value = "AR_Description";
            worksheet.Cells[1, 4].Value = "CatDesc";
            worksheet.Cells[1, 5].Value = "UserType";

            // Retrieve the list of RescheduleReasons from the database
            var rescheduleReasons = await _dbContext.RescheduleReason.ToListAsync();

            // Write RescheduleReason data to the worksheet
            for (int i = 0; i < rescheduleReasons.Count; i++)
            {
                var reason = rescheduleReasons[i];

                worksheet.Cells[i + 2, 1].Value = reason.Category;
                worksheet.Cells[i + 2, 2].Value = reason.Description;
                worksheet.Cells[i + 2, 3].Value = reason.AR_Description;
                worksheet.Cells[i + 2, 4].Value = reason.CatDesc;
                worksheet.Cells[i + 2, 5].Value = reason.UserType;
            }

            // Auto-adjust columns width
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return the file as a byte array
            return package.GetAsByteArray();
        }
    }
}
