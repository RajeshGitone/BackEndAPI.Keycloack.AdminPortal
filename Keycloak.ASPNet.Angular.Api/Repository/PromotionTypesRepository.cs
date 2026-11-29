using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class PromotionTypesRepository : IPromotionTypesInterfaces
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<PromotionTypesRepository> _logger;

        public PromotionTypesRepository(ApplicationDBContext dbContext, ILogger<PromotionTypesRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<PromotionTypes?> GetPromotionTypeByIdAsync(int id)
        {
            return await _dbContext.PromotionTypes
                .Include(c => c.City)  // Including City for CityName if needed
                .FirstOrDefaultAsync(pt => pt.Id == id);
        }

        public async Task<IEnumerable<PromotionTypes>> GetAllPromotionTypesAsync(
      int page,
      int pageSize,
      string? searchTerm = null,
      string? filterCriteria = null,
      PromotionTypesSortOption? sortOption = null) // Optional sort option
        {
            var query = _dbContext.PromotionTypes
                .Include(c => c.City)  // Include City for CityName
                .AsQueryable();

            // Apply search filter (if search term is provided)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(pt =>
                                    pt.PromotionName.Contains(searchTerm) ||
                                    pt.PromotionValueAmt.ToString().Contains(searchTerm) ||
                                    pt.Description.Contains(searchTerm) ||
                                    pt.Ar_PromotionName.Contains(searchTerm) || 
                                    pt.Ar_Description.Contains(searchTerm) ||
                                    pt.City.CityName.Contains(searchTerm) ||
                                    pt.IsActive.ToString().Contains(searchTerm) ||
                                    pt.Ar_Title.Contains(searchTerm) ||
                                    pt.Key.Contains(searchTerm) ||
                                    pt.Title.Contains(searchTerm));
            }

            // Apply 'Sign Up Bonus' filter specifically
            if (filterCriteria == "Sign Up Bonus")
            {
                query = query.Where(pt => pt.PromotionName == "Sign Up Bonus");
            }
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(pt =>
                                    pt.PromotionName.Contains(filterCriteria) ||
                                    pt.PromotionValueAmt.ToString().Contains(searchTerm) ||
                                    pt.Description.Contains(filterCriteria) ||
                                    pt.Ar_PromotionName.Contains(filterCriteria) ||
                                    pt.Ar_Description.Contains(filterCriteria) ||
                                    pt.City.CityName.Contains(filterCriteria) ||
                                    pt.IsActive.ToString().Contains(filterCriteria) ||
                                    pt.Ar_Title.Contains(filterCriteria) ||
                                    pt.Key.Contains(filterCriteria) ||
                                    pt.Title.Contains(filterCriteria));
            }

            // Apply sorting based on PromotionTypesSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    PromotionTypesSortOption.PromotionNameAsc => query.OrderBy(pt => pt.PromotionName),
                    PromotionTypesSortOption.PromotionNameDesc => query.OrderByDescending(pt => pt.PromotionName),
                    PromotionTypesSortOption.CreatedDateAsc => query.OrderBy(pt => pt.CreatedDateTime),
                    PromotionTypesSortOption.CreatedDateDesc => query.OrderByDescending(pt => pt.CreatedDateTime),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }


        public async Task<IEnumerable<PromotionTypes>> GetPromotionTypesAsync()
        {
            return await _dbContext.PromotionTypes
                .Include(c => c.City)  // Including City for CityName
                .ToListAsync();
        }

        public async Task<int> GetTotalPromotionTypeCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.PromotionTypes
                .Include(c => c.City)  // Include City for CityName
                .AsQueryable();

            // Apply search filter (if search term is provided)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(pt =>
                                    pt.PromotionName.Contains(searchTerm) ||
                                    pt.PromotionValueAmt.ToString().Contains(searchTerm) ||
                                    pt.Description.Contains(searchTerm) ||
                                    pt.Ar_PromotionName.Contains(searchTerm) ||
                                    pt.Ar_Description.Contains(searchTerm) ||
                                    pt.City.CityName.Contains(searchTerm) ||
                                    pt.IsActive.ToString().Contains(searchTerm) ||
                                    pt.Ar_Title.Contains(searchTerm) ||
                                    pt.Key.Contains(searchTerm) ||
                                    pt.Title.Contains(searchTerm));
            }

            // Apply 'Sign Up Bonus' filter specifically
            if (filterCriteria == "Sign Up Bonus")
            {
                query = query.Where(pt => pt.PromotionName == "Sign Up Bonus");
            }
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(pt =>
                                    pt.PromotionName.Contains(filterCriteria) ||
                                    pt.PromotionValueAmt.ToString().Contains(searchTerm) ||
                                    pt.Description.Contains(filterCriteria) ||
                                    pt.Ar_PromotionName.Contains(filterCriteria) ||
                                    pt.Ar_Description.Contains(filterCriteria) ||
                                    pt.City.CityName.Contains(filterCriteria) ||
                                    pt.IsActive.ToString().Contains(filterCriteria) ||
                                    pt.Ar_Title.Contains(filterCriteria) ||
                                    pt.Key.Contains(filterCriteria) ||
                                    pt.Title.Contains(filterCriteria));
            }

            return await query.CountAsync();
        }

        public async Task<bool> CheckPromotionTypeExistsAsync(string? promotionName, int? cityId)
        {
            if (string.IsNullOrEmpty(promotionName))
            {
                return false;
            }

            return await _dbContext.PromotionTypes
                .AnyAsync(pt => pt.PromotionName == promotionName && pt.CityId == cityId);
        }


        //public async Task<PromotionTypes> CreatePromotionTypeAsync(PromotionTypes promotionType)
        //{
        //    _dbContext.PromotionTypes.Add(promotionType);
        //    await _dbContext.SaveChangesAsync();
        //    return promotionType;
        //}
        public async Task<PromotionTypes> CreatePromotionTypeAsync(PromotionTypes promotionType)
        {
            // Check if the promotion name already exists
            bool exists = await CheckPromotionTypeExistsAsync(promotionType.PromotionName, promotionType.CityId);
            if (exists)
            {
                throw new InvalidOperationException($"Promotion with name '{promotionType.PromotionName}' already exists for the specified city.");
            }

            // Validate if CreatedDateTime is not null and falls within the valid range
            if (promotionType.CreatedDateTime.HasValue)
            {
                if (promotionType.CreatedDateTime < new DateTime(1753, 1, 1) || promotionType.CreatedDateTime > new DateTime(9999, 12, 31))
                {
                    throw new ArgumentOutOfRangeException(nameof(promotionType.CreatedDateTime), "The datetime value is out of range.");
                }
            }
            else
            {
                // Handle the case when CreatedDateTime is null (if necessary, set a default value)
                // For example, setting CreatedDateTime to current date if it is null:
                promotionType.CreatedDateTime = DateTime.Now;
            }

            // Add the PromotionType to the database context
            _dbContext.PromotionTypes.Add(promotionType);

            // Save changes asynchronously
            await _dbContext.SaveChangesAsync();

            // Return the created PromotionType
            return promotionType;
        }


        public async Task UpdatePromotionTypeAsync(PromotionTypes promotionType)
        {
            var existingPromotion = await _dbContext.PromotionTypes.FindAsync(promotionType.Id);
            if (existingPromotion == null)
            {
                throw new KeyNotFoundException("PromotionType not found.");
            }

            // Check if the updated PromotionName already exists (except for the current promotion being updated)

            bool exists = await _dbContext.PromotionTypes
       .AnyAsync(pt => pt.PromotionName == promotionType.PromotionName && pt.CityId == promotionType.CityId && pt.Id != promotionType.Id);
            if (exists)
            {
                throw new InvalidOperationException($"A promotion with the name '{promotionType.PromotionName}' already exists for the specified city.");
            }

            // Update fields
            existingPromotion.PromotionName = promotionType.PromotionName;
            existingPromotion.Ar_PromotionName = promotionType.Ar_PromotionName;
            existingPromotion.PromotionValueAmt = promotionType.PromotionValueAmt;
            existingPromotion.Description = promotionType.Description;
            existingPromotion.Ar_Description = promotionType.Ar_Description;
            existingPromotion.Title = promotionType.Title;
            existingPromotion.Ar_Title = promotionType.Ar_Title;
            existingPromotion.Key = promotionType.Key;
            existingPromotion.ShareableLink = promotionType.ShareableLink;
            existingPromotion.Ar_ShareableLink = promotionType.Ar_ShareableLink;
            existingPromotion.ShareableLink_Remarks = promotionType.ShareableLink_Remarks;
            existingPromotion.CityId = promotionType.CityId;
            existingPromotion.IsActive = promotionType.IsActive;
            existingPromotion.CreatedDateTime = promotionType.CreatedDateTime;

            _dbContext.PromotionTypes.Update(existingPromotion);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeletePromotionTypeAsync(int id)
        {
            var promotionType = await _dbContext.PromotionTypes.FindAsync(id);
            if (promotionType == null)
            {
                throw new KeyNotFoundException("PromotionType not found.");
            }

            _dbContext.PromotionTypes.Remove(promotionType);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<object> ImportPromotionTypesFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var promotionTypes = new List<PromotionTypes>();
            var existingPromotionTypes = new List<PromotionTypes>();
            var newPromotionTypes = new List<PromotionTypes>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var promotionName = worksheet.Cells[row, 1].Text;
                var description = worksheet.Cells[row, 2].Text;
                var arDescription = worksheet.Cells[row, 3].Text;
                var arPromotionName = worksheet.Cells[row, 4].Text;
                var promotionValueAmt = decimal.TryParse(worksheet.Cells[row, 5].Text, out var value) ? value : 0;
                var cityId = int.TryParse(worksheet.Cells[row, 6].Text, out var cityIdVal) ? cityIdVal : 0;
                var isActive = bool.TryParse(worksheet.Cells[row, 7].Text, out var isActiveVal) ? isActiveVal : true;

                var existingPromotion = await _dbContext.PromotionTypes
                    .FirstOrDefaultAsync(pt => pt.PromotionName == promotionName);

                if (existingPromotion != null)
                {
                    existingPromotion.PromotionName = promotionName;
                    existingPromotion.Description = description;
                    existingPromotion.Ar_Description = arDescription;
                    existingPromotion.Ar_PromotionName = arPromotionName;
                    existingPromotion.PromotionValueAmt = promotionValueAmt;
                    existingPromotion.CityId = cityId;
                    existingPromotion.IsActive = isActive;

                    existingPromotionTypes.Add(existingPromotion);
                }
                else
                {
                    var newPromotion = new PromotionTypes
                    {
                        PromotionName = promotionName,
                        Description = description,
                        Ar_Description = arDescription,
                        Ar_PromotionName = arPromotionName,
                        PromotionValueAmt = promotionValueAmt,
                        CityId = cityId,
                        IsActive = isActive
                    };

                    promotionTypes.Add(newPromotion);
                    newPromotionTypes.Add(newPromotion);
                }
            }

            if (promotionTypes.Any())
            {
                await _dbContext.PromotionTypes.AddRangeAsync(promotionTypes);
                await _dbContext.SaveChangesAsync();
            }

            if (existingPromotionTypes.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "PromotionTypes imported successfully.",
                newRecords = newPromotionTypes.Count,
                existingRecords = existingPromotionTypes.Count,
                newPromotionNames = newPromotionTypes.Select(pt => pt.PromotionName).ToList(),
                existingPromotionNames = existingPromotionTypes.Select(pt => pt.PromotionName).ToList()
            };

            return response;
        }

        public async Task<byte[]> ExportPromotionTypesToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("PromotionTypes");

            // Set headers for columns
            worksheet.Cells[1, 1].Value = "PromotionName";
            worksheet.Cells[1, 2].Value = "Description";
            worksheet.Cells[1, 3].Value = "Arabic Description";
            worksheet.Cells[1, 4].Value = "Arabic PromotionName";
            worksheet.Cells[1, 5].Value = "PromotionValueAmt";
            worksheet.Cells[1, 6].Value = "CityId";
            worksheet.Cells[1, 7].Value = "IsActive";

            var promotionTypes = await _dbContext.PromotionTypes.ToListAsync();

            for (int i = 0; i < promotionTypes.Count; i++)
            {
                var pt = promotionTypes[i];

                worksheet.Cells[i + 2, 1].Value = pt.PromotionName;
                worksheet.Cells[i + 2, 2].Value = pt.Description;
                worksheet.Cells[i + 2, 3].Value = pt.Ar_Description;
                worksheet.Cells[i + 2, 4].Value = pt.Ar_PromotionName;
                worksheet.Cells[i + 2, 5].Value = pt.PromotionValueAmt;
                worksheet.Cells[i + 2, 6].Value = pt.CityId;
                worksheet.Cells[i + 2, 7].Value = pt.IsActive;
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            return package.GetAsByteArray();
        }

        public Task GetPromotionTypeByIdAsync(int? promotionId)
        {
            throw new NotImplementedException();
        }
    }
}
