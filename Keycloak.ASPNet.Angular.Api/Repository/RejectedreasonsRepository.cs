using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using System.Linq;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using System.Threading.Tasks;
using System.Collections.Generic;


namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class RejectedReasonsRepository : IRejectedReasonsInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<RejectedReasonsRepository> _logger;

        // Injecting dependencies via constructor
        public RejectedReasonsRepository(ApplicationDBContext dbContext, ILogger<RejectedReasonsRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        // Get a RejectedReason by its LineID
        public async Task<Rejectedreasons?> GetRejectedReasonByIdAsync(decimal lineID)
        {
            return await _dbContext.Rejectedreasons
                .FirstOrDefaultAsync(r => r.LineID == lineID);
        }

        // Get a paginated list of RejectedReasons with optional filtering and sorting
        public async Task<IEnumerable<Rejectedreasons>> GetAllRejectedReasonsAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null, // Optional filter for category or description
            RejectedReasonsSortOption? sortOption = null) // Enum for sorting
        {
            var query = _dbContext.Rejectedreasons.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(r =>
                    r.Category.Contains(searchTerm) || 
                    r.Description.Contains(searchTerm) || 
                    r.AR_Description.Contains(searchTerm) ||
                    r.Category.Contains(searchTerm) ||
                    r.ReqCategory.Contains(searchTerm) ||
                    r.CatDesc.Contains(searchTerm) ||
                    r.ValueID.ToString().Contains(searchTerm) ||
                    r.UserType.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(r =>
                   r.Category.Contains(filterCriteria) ||
                   r.Description.Contains(filterCriteria) ||
                   r.AR_Description.Contains(filterCriteria) ||
                   r.Category.Contains(filterCriteria) ||
                   r.ReqCategory.Contains(filterCriteria) ||
                   r.CatDesc.Contains(filterCriteria) ||
                   r.ValueID.ToString().Contains(filterCriteria) ||
                   r.UserType.Contains(filterCriteria));
            }

            // Apply sorting based on RejectedReasonsSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    RejectedReasonsSortOption.LineIDAscending => query.OrderBy(r => r.LineID),
                    RejectedReasonsSortOption.LineIDDescending => query.OrderByDescending(r => r.LineID),
                    RejectedReasonsSortOption.CategoryAscending => query.OrderBy(r => r.Category),
                    RejectedReasonsSortOption.CategoryDescending => query.OrderByDescending(r => r.Category),
                    RejectedReasonsSortOption.ReqCategoryAscending => query.OrderBy(r => r.ReqCategory),
                    RejectedReasonsSortOption.ReqCategoryDescending => query.OrderByDescending(r => r.ReqCategory),
                    RejectedReasonsSortOption.DescriptionAscending => query.OrderBy(r => r.Description),
                    RejectedReasonsSortOption.DescriptionDescending => query.OrderByDescending(r => r.Description),
                    RejectedReasonsSortOption.ARDescriptionAscending => query.OrderBy(r => r.AR_Description),
                    RejectedReasonsSortOption.ARDescriptionDescending => query.OrderByDescending(r => r.AR_Description),
                    RejectedReasonsSortOption.CatDescAscending => query.OrderBy(r => r.CatDesc),
                    RejectedReasonsSortOption.CatDescDescending => query.OrderByDescending(r => r.CatDesc),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // Get all rejected reasons without pagination
        public async Task<IEnumerable<Rejectedreasons>> GetRejectedReasonsAsync()
        {
            return await _dbContext.Rejectedreasons.ToListAsync();
        }

        // Get the total number of rejected reasons for pagination
   
        public async Task<int> GetTotalRejectedReasonCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.Rejectedreasons.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(r =>
                    r.Category.Contains(searchTerm) ||
                    r.Description.Contains(searchTerm) ||
                    r.AR_Description.Contains(searchTerm) ||
                    r.Category.Contains(searchTerm) ||
                    r.ReqCategory.Contains(searchTerm) ||
                    r.CatDesc.Contains(searchTerm) ||
                    r.ValueID.ToString().Contains(searchTerm) ||
                    r.UserType.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(r =>
                   r.Category.Contains(filterCriteria) ||
                   r.Description.Contains(filterCriteria) ||
                   r.AR_Description.Contains(filterCriteria) ||
                   r.Category.Contains(filterCriteria) ||
                   r.ReqCategory.Contains(filterCriteria) ||
                   r.CatDesc.Contains(filterCriteria) ||
                   r.ValueID.ToString().Contains(filterCriteria) ||
                   r.UserType.Contains(filterCriteria));
            }

            return await query.CountAsync();
        }

        // Check if a rejected reason with the given category exists
        public async Task<bool> CheckRejectedReasonExistsAsync(string? category, string? description)
        {
            if (string.IsNullOrEmpty(category) || string.IsNullOrEmpty(description))
            {
                return false;
            }

            return await _dbContext.Rejectedreasons
                .AnyAsync(r => r.Category == category && r.Description == description);
        }
    // Create a new RejectedReason
    public async Task<Rejectedreasons> CreateRejectedReasonAsync(Rejectedreasons rejectedReason)
        {
            _dbContext.Rejectedreasons.Add(rejectedReason);
            await _dbContext.SaveChangesAsync();
            return rejectedReason;
        }

        // Update an existing RejectedReason
        public async Task UpdateRejectedReasonAsync(Rejectedreasons rejectedReason)
        {
            var existingRejectedReason = await _dbContext.Rejectedreasons.FindAsync(rejectedReason.LineID);
            if (existingRejectedReason == null)
            {
                throw new KeyNotFoundException("RejectedReason not found.");
            }

            existingRejectedReason.Category = rejectedReason.Category;
            existingRejectedReason.ReqCategory = rejectedReason.ReqCategory;
            existingRejectedReason.Description = rejectedReason.Description;
            existingRejectedReason.AR_Description = rejectedReason.AR_Description;
            existingRejectedReason.CatDesc = rejectedReason.CatDesc;
            existingRejectedReason.ValueID = rejectedReason.ValueID;
            existingRejectedReason.UserType = rejectedReason.UserType;
            existingRejectedReason.ApplicableFor = rejectedReason.ApplicableFor;

            _dbContext.Rejectedreasons.Update(existingRejectedReason);
            await _dbContext.SaveChangesAsync();
        }

        // Delete a RejectedReason by its LineID
        public async Task DeleteRejectedReasonAsync(decimal lineID)
        {
            var rejectedReason = await _dbContext.Rejectedreasons.FindAsync(lineID);
            if (rejectedReason == null)
            {
                throw new KeyNotFoundException("RejectedReason not found.");
            }

            _dbContext.Rejectedreasons.Remove(rejectedReason);
            await _dbContext.SaveChangesAsync();
        }

        // Import rejected reasons from an Excel file
        public async Task<object> ImportRejectedReasonsFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var rejectedReasons = new List<Rejectedreasons>();
            var existingRejectedReasons = new List<Rejectedreasons>();
            var newRejectedReasons = new List<Rejectedreasons>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var category = worksheet.Cells[row, 1].Text;
                var reqCategory = worksheet.Cells[row, 2].Text;
                var description = worksheet.Cells[row, 3].Text;
                var arDescription = worksheet.Cells[row, 4].Text;
                var catDesc = worksheet.Cells[row, 5].Text;
                var valueID = worksheet.Cells[row, 6].Text;
                var userType = worksheet.Cells[row, 7].Text;
                var applicableFor = worksheet.Cells[row, 8].Text;

                var existingReason = await _dbContext.Rejectedreasons
                    .FirstOrDefaultAsync(r => r.Category == category);

                if (existingReason != null)
                {
                    existingReason.Category = category;
                    existingReason.ReqCategory = reqCategory;
                    existingReason.Description = description;
                    existingReason.AR_Description = arDescription;
                    existingReason.CatDesc = catDesc;
                    existingReason.ValueID = Convert.ToInt32(valueID);
                    existingReason.UserType = userType;
                    existingReason.ApplicableFor = applicableFor;

                    existingRejectedReasons.Add(existingReason); // Track updated reasons
                }
                else
                {
                    var newReason = new Rejectedreasons
                    {
                        Category = category,
                        ReqCategory = reqCategory,
                        Description = description,
                        AR_Description = arDescription,
                        CatDesc = catDesc,
                        ValueID = Convert.ToInt32(valueID),
                        UserType = userType,
                        ApplicableFor = applicableFor
                    };

                    rejectedReasons.Add(newReason);
                    newRejectedReasons.Add(newReason); // Track new reasons
                }
            }

            // Add new rejected reasons to the database
            if (rejectedReasons.Any())
            {
                await _dbContext.Rejectedreasons.AddRangeAsync(rejectedReasons);
                await _dbContext.SaveChangesAsync();
            }

            // Save any updates to existing reasons
            if (existingRejectedReasons.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "Rejected reasons imported successfully.",
                newRecords = newRejectedReasons.Count,
                existingRecords = existingRejectedReasons.Count,
                newCategories = newRejectedReasons.Select(r => r.Category).ToList(),
                existingCategories = existingRejectedReasons.Select(r => r.Category).ToList()
            };

            return response;
        }

        // Export rejected reasons to an Excel file
        public async Task<byte[]> ExportRejectedReasonsToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("RejectedReasons");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "Category";
            worksheet.Cells[1, 2].Value = "ReqCategory";
            worksheet.Cells[1, 3].Value = "Description";
            worksheet.Cells[1, 4].Value = "AR_Description";
            worksheet.Cells[1, 5].Value = "CatDesc";
            worksheet.Cells[1, 6].Value = "ValueID";
            worksheet.Cells[1, 7].Value = "UserType";
            worksheet.Cells[1, 8].Value = "ApplicableFor";

            // Retrieve the list of rejected reasons from the database
            var rejectedReasons = await _dbContext.Rejectedreasons.ToListAsync();

            // Write rejected reasons data to the worksheet
            for (int i = 0; i < rejectedReasons.Count; i++)
            {
                var reason = rejectedReasons[i];

                worksheet.Cells[i + 2, 1].Value = reason.Category;
                worksheet.Cells[i + 2, 2].Value = reason.ReqCategory;
                worksheet.Cells[i + 2, 3].Value = reason.Description;
                worksheet.Cells[i + 2, 4].Value = reason.AR_Description;
                worksheet.Cells[i + 2, 5].Value = reason.CatDesc;
                worksheet.Cells[i + 2, 6].Value = reason.ValueID;
                worksheet.Cells[i + 2, 7].Value = reason.UserType;
                worksheet.Cells[i + 2, 8].Value = reason.ApplicableFor;
            }

            // Auto-adjust columns width
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return the file as a byte array
            return package.GetAsByteArray();
        }
    }
}
