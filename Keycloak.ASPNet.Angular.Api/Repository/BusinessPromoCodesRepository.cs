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
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class BusinessPromoCodesRepository : IBusinessPromoCodesInterfaces
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<BusinessPromoCodesRepository> _logger;

        public BusinessPromoCodesRepository(ApplicationDBContext dbContext, ILogger<BusinessPromoCodesRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<BusinessPromoCodes?> GetBusinessPromoCodeByIdAsync(int id)
        {
            //return await _dbContext.BusinessPromoCodes
            //    .Include(b => b.PromotionTypes) // Including PromotionTypes for additional details
            //    .FirstOrDefaultAsync(bp => bp.Id == id);

            return await _dbContext.BusinessPromoCodes
                .Include(b => b.PromotionTypes)
                .FirstOrDefaultAsync(bp => bp.Id == id);
        }
 

        public async Task<IEnumerable<BusinessPromoCodes>> GetAllBusinessPromoCodesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            BusinessPromoCodesSortOption? sortOption = null) // Optional sort option
        {
            var query = _dbContext.BusinessPromoCodes
                .Include(b => b.PromotionTypes)  // Include PromotionTypes for details
                .AsQueryable();

            //var query = _dbContext.BusinessPromoCodes.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(bp => bp.PromotionId.ToString().Contains(searchTerm) ||
                                    bp.PromotionCode.ToString().Contains(searchTerm) ||
                                    bp.PromotionTypes.PromotionName.Contains(searchTerm) ||
                                    bp.PromoAmount.ToString().Contains(searchTerm)||
                                    bp.IsActive.ToString().Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(bp => bp.PromotionId.ToString().Contains(filterCriteria) ||
                                    bp.PromotionCode.ToString().Contains(filterCriteria) ||
                                    bp.PromotionTypes.PromotionName.Contains(filterCriteria) ||
                                    bp.PromoAmount.ToString().Contains(searchTerm) ||
                                    bp.IsActive.ToString().Contains(filterCriteria));
            }

            // Apply sorting based on BusinessPromoCodesSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    BusinessPromoCodesSortOption.PromotionCodeAsc => query.OrderBy(bp => bp.PromotionCode),
                    BusinessPromoCodesSortOption.PromotionCodeDesc => query.OrderByDescending(bp => bp.PromotionCode),
                    BusinessPromoCodesSortOption.PromoAmountAsc => query.OrderBy(bp => bp.PromoAmount),
                    BusinessPromoCodesSortOption.PromoAmountDesc => query.OrderByDescending(bp => bp.PromoAmount),

                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<BusinessPromoCodes>> GetBusinessPromoCodesAsync()
        {
            return await _dbContext.BusinessPromoCodes
                //.Include(b => b.PromotionTypes) // Including PromotionTypes for details
                .ToListAsync();
        }

        public async Task<int> GetTotalBusinessPromoCodeCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.BusinessPromoCodes
                .Include(b => b.PromotionTypes)  // Include PromotionTypes for details
                .AsQueryable();

            //var query = _dbContext.BusinessPromoCodes.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(bp => bp.PromotionId.ToString().Contains(searchTerm) ||
                                    bp.PromotionCode.ToString().Contains(searchTerm) ||
                                    bp.PromotionTypes.PromotionName.Contains(searchTerm) ||
                                    bp.PromoAmount.ToString().Contains(searchTerm) ||
                                    bp.IsActive.ToString().Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(bp => bp.PromotionId.ToString().Contains(filterCriteria) ||
                                    bp.PromotionCode.ToString().Contains(filterCriteria) ||
                                    bp.PromotionTypes.PromotionName.Contains(searchTerm) ||
                                    bp.PromoAmount.ToString().Contains(searchTerm) ||
                                    bp.IsActive.ToString().Contains(filterCriteria));
            }

            return await query.CountAsync();
        }

        public async Task<bool> CheckBusinessPromoCodeExistsAsync(string? promotionCode)
        {
            if (string.IsNullOrEmpty(promotionCode))
            {
                return false;
            }

            return await _dbContext.BusinessPromoCodes
                .AnyAsync(bp => bp.PromotionCode == promotionCode);
        }

        public async Task<BusinessPromoCodes> CreateBusinessPromoCodeAsync(BusinessPromoCodes businessPromoCode)
        {
            // Validate CreatedDate
            //if (businessPromoCode.CreatedDate.HasValue)
            //{
            //    if (businessPromoCode.CreatedDate < new DateTime(1753, 1, 1) || businessPromoCode.CreatedDate > new DateTime(9999, 12, 31))
            //    {

            //        throw new ArgumentOutOfRangeException(nameof(businessPromoCode.CreatedDate), "The datetime value is out of range.");
            //    }
            //}
            //else
            //{
            //    // Set default CreatedDate if null
            //    businessPromoCode.CreatedDate = DateTime.Now;
            //}

            //var promotion = await _dbContext.PromotionTypes.FirstOrDefaultAsync(bp => bp.Id == businessPromoCode.PromotionId);
            ////var promotion = await _dbContext.PromotionTypes.ToListAsync();

            //if (promotion == null || promotion.PromotionName != "Sign Up Bonus")
            //{
            //    _logger.LogWarning($"PromotionId not found");
            //    throw new KeyNotFoundException("PromotionId not found in PromotionType table.");
            //    //return new Result { Success = false, Message = "PromotionId not found or PromotionName is incorrect." };
            //}


            _dbContext.BusinessPromoCodes.Add(businessPromoCode);
            await _dbContext.SaveChangesAsync();
            return businessPromoCode;
        }

        public async Task UpdateBusinessPromoCodeAsync(BusinessPromoCodes businessPromoCode)
        {
         
            var existingBusinessPromoCode = await _dbContext.BusinessPromoCodes.FindAsync(businessPromoCode.Id);
            if (existingBusinessPromoCode == null)
            {
                throw new KeyNotFoundException("BusinessPromoCode not found.");
            }

            // Update fields
            existingBusinessPromoCode.PromotionCode = businessPromoCode.PromotionCode;
            existingBusinessPromoCode.PromotionId = businessPromoCode.PromotionId;
            existingBusinessPromoCode.IsActive = businessPromoCode.IsActive;
            existingBusinessPromoCode.PromoAmount = businessPromoCode.PromoAmount;
            existingBusinessPromoCode.UpdatedDate = DateTime.UtcNow;

            var promotion = await _dbContext.PromotionTypes.FirstOrDefaultAsync(bp => bp.Id == businessPromoCode.PromotionId);
            //var promotion = await _dbContext.PromotionTypes.ToListAsync();

            if (promotion == null || promotion.PromotionName != "Sign Up Bonus")
            {
                _logger.LogWarning($"PromotionId not found");
                throw new KeyNotFoundException("PromotionId not found in PromotionType table.");
                //return new Result { Success = false, Message = "PromotionId not found or PromotionName is incorrect." };
            }

            _dbContext.BusinessPromoCodes.Update(businessPromoCode);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteBusinessPromoCodeAsync(int id)
        {
            var businessPromoCode = await _dbContext.BusinessPromoCodes.FindAsync(id);
            if (businessPromoCode == null)
            {
                throw new KeyNotFoundException("BusinessPromoCode not found.");
            }

            _dbContext.BusinessPromoCodes.Remove(businessPromoCode);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<object> ImportBusinessPromoCodesFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var businessPromoCodes = new List<BusinessPromoCodes>();
            var existingBusinessPromoCodes = new List<BusinessPromoCodes>();
            var newBusinessPromoCodes = new List<BusinessPromoCodes>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var promotionCode = worksheet.Cells[row, 1].Text;
                var promotionId = worksheet.Cells[row, 2].Text;
                var isActive = bool.TryParse(worksheet.Cells[row, 3].Text, out var isActiveVal) ? isActiveVal : true;
                var promoAmount = decimal.TryParse(worksheet.Cells[row, 4].Text, out var promoAmountVal) ? promoAmountVal : 0m;

                var existingBusinessPromoCode = await _dbContext.BusinessPromoCodes
                    .FirstOrDefaultAsync(bp => bp.PromotionCode == promotionCode);

                if (existingBusinessPromoCode != null)
                {
                    existingBusinessPromoCode.PromotionCode = promotionCode;
                   
                    existingBusinessPromoCode.IsActive = isActive;
                    existingBusinessPromoCode.PromoAmount = promoAmount;

                    existingBusinessPromoCodes.Add(existingBusinessPromoCode);
                }
                else
                {
                    var newBusinessPromoCode = new BusinessPromoCodes
                    {
                        PromotionCode = promotionCode,
                       
                        IsActive = isActive,
                        PromoAmount = promoAmount
                    };

                    businessPromoCodes.Add(newBusinessPromoCode);
                    newBusinessPromoCodes.Add(newBusinessPromoCode);
                }
            }

            if (businessPromoCodes.Any())
            {
                await _dbContext.BusinessPromoCodes.AddRangeAsync(businessPromoCodes);
                await _dbContext.SaveChangesAsync();
            }

            if (existingBusinessPromoCodes.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "BusinessPromoCodes imported successfully.",
                newRecords = newBusinessPromoCodes.Count,
                existingRecords = existingBusinessPromoCodes.Count,
                newPromoCodes = newBusinessPromoCodes.Select(bp => bp.PromotionCode).ToList(),
                existingPromoCodes = existingBusinessPromoCodes.Select(bp => bp.PromotionCode).ToList()
            };

            return response;
        }

        public async Task<byte[]> ExportBusinessPromoCodesToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var businessPromoCodes = await _dbContext.BusinessPromoCodes.ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("BusinessPromoCodes");

            // Set headers for columns
            worksheet.Cells[1, 1].Value = "PromotionCode";
            worksheet.Cells[1, 2].Value = "PromotionId";
            worksheet.Cells[1, 3].Value = "IsActive";
            worksheet.Cells[1, 4].Value = "PromoAmount";
                        
            
            for (int i = 0; i < businessPromoCodes.Count; i++)
            {
                var bp = businessPromoCodes[i];

                worksheet.Cells[i + 2, 1].Value = bp.PromotionCode;
                worksheet.Cells[i + 2, 2].Value = bp.PromotionId;
                worksheet.Cells[i + 2, 3].Value = bp.IsActive;
                worksheet.Cells[i + 2, 4].Value = bp.PromoAmount;
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            return package.GetAsByteArray();
        }

       
    }
}
