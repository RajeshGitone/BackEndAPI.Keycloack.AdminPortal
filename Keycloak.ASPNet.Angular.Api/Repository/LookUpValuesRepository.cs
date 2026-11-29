using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using OfficeOpenXml;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class LookUpValuesRepository : ILookUpValuesInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<LookUpValuesRepository> _logger;

        // Injecting dependencies via constructor
        public LookUpValuesRepository(ApplicationDBContext dbContext, ILogger<LookUpValuesRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        // Get a LookUp_Values by its ValueId
        public async Task<LookUp_Values?> GetLookUpValueByIdAsync(int valueId)
        {
            return await _dbContext.LookUp_Values
                .FirstOrDefaultAsync(lv => lv.ValueId == valueId);
        }

        // Get all LookUp_Values records with optional filtering and sorting (Paginated)
        public async Task<IEnumerable<LookUp_Values>> GetAllLookUpValuesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            LookUpValuesSortOption? sortOption = null)
        {
            var query = _dbContext.LookUp_Values.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(lv =>
                                    lv.Description.Contains(searchTerm) || 
                                    lv.ArDescription.Contains(searchTerm) ||
                                    lv.Category.Contains(searchTerm) || 
                                    lv.Agreement.Contains(searchTerm) ||
                                    lv.ReqType.Contains(searchTerm) ||
                                    lv.UserType.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(lv =>
                                   lv.Description.Contains(filterCriteria) ||
                                   lv.ArDescription.Contains(filterCriteria) ||
                                   lv.Category.Contains(filterCriteria) ||
                                   lv.Agreement.Contains(filterCriteria) ||
                                   lv.ReqType.Contains(filterCriteria) ||
                                   lv.UserType.Contains(filterCriteria));
            }

            // Apply sorting based on LookUpValuesSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    LookUpValuesSortOption.ValueIdAscending => query.OrderBy(lv => lv.ValueId),
                    LookUpValuesSortOption.ValueIdDescending => query.OrderByDescending(lv => lv.ValueId),
                    LookUpValuesSortOption.DescriptionAscending => query.OrderBy(lv => lv.Description),
                    LookUpValuesSortOption.DescriptionDescending => query.OrderByDescending(lv => lv.Description),
                    LookUpValuesSortOption.ArDescriptionAscending => query.OrderBy(lv => lv.ArDescription),
                    LookUpValuesSortOption.ArDescriptionDescending => query.OrderByDescending(lv => lv.ArDescription),
                    LookUpValuesSortOption.CategoryAscending => query.OrderBy(lv => lv.Category),
                    LookUpValuesSortOption.CategoryDescending => query.OrderByDescending(lv => lv.Category),
                    LookUpValuesSortOption.AgreementAscending => query.OrderBy(lv => lv.Agreement),
                    LookUpValuesSortOption.AgreementDescending => query.OrderByDescending(lv => lv.Agreement),
                    LookUpValuesSortOption.ArAgreementAscending => query.OrderBy(lv => lv.ArAgreement),
                    LookUpValuesSortOption.ArAgreementDescending => query.OrderByDescending(lv => lv.ArAgreement),
                    LookUpValuesSortOption.ReqTypeAscending => query.OrderBy(lv => lv.ReqType),
                    LookUpValuesSortOption.ReqTypeDescending => query.OrderByDescending(lv => lv.ReqType),
                    LookUpValuesSortOption.UserTypeAscending => query.OrderBy(lv => lv.UserType),
                    LookUpValuesSortOption.UserTypeDescending => query.OrderByDescending(lv => lv.UserType),
                    LookUpValuesSortOption.IsContractAscending => query.OrderBy(lv => lv.IsContract),
                    LookUpValuesSortOption.IsContractDescending => query.OrderByDescending(lv => lv.IsContract),
                    LookUpValuesSortOption.LegalCntAscending => query.OrderBy(lv => lv.LegalCnt),
                    LookUpValuesSortOption.LegalCntDescending => query.OrderByDescending(lv => lv.LegalCnt),
                    LookUpValuesSortOption.CreatedDateTimeAscending => query.OrderBy(lv => lv.CreatedDateTime),
                    LookUpValuesSortOption.CreatedDateTimeDescending => query.OrderByDescending(lv => lv.CreatedDateTime),
                    LookUpValuesSortOption.UpdatedDateTimeAscending => query.OrderBy(lv => lv.UpdatedDateTime),
                    LookUpValuesSortOption.UpdatedDateTimeDescending => query.OrderByDescending(lv => lv.UpdatedDateTime),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // Get all LookUp_Values (no pagination)
        public async Task<IEnumerable<LookUp_Values>> GetLookUpValuesAsync()
        {
            return await _dbContext.LookUp_Values.ToListAsync();
        }

        // Get the total count of LookUp_Values
        public async Task<int> GetTotalLookUpValueCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.LookUp_Values.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(lv =>
                                    lv.Description.Contains(searchTerm) ||
                                    lv.ArDescription.Contains(searchTerm) ||
                                    lv.Category.Contains(searchTerm) ||
                                    lv.Agreement.Contains(searchTerm) ||
                                    lv.ReqType.Contains(searchTerm) ||
                                    lv.UserType.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(lv =>
                                   lv.Description.Contains(filterCriteria) ||
                                   lv.ArDescription.Contains(filterCriteria) ||
                                   lv.Category.Contains(filterCriteria) ||
                                   lv.Agreement.Contains(filterCriteria) ||
                                   lv.ReqType.Contains(filterCriteria) ||
                                   lv.UserType.Contains(filterCriteria));
            }

            return await query.CountAsync();
        }

        // Check if a LookUp_Values exists by its Description
        public async Task<bool> CheckLookUpValueExistsAsync(string? description)
        {
            return await _dbContext.LookUp_Values
                .AnyAsync(lv => lv.Description == description);
        }

        // Create a new LookUp_Values
        public async Task<LookUp_Values> CreateLookUpValueAsync(LookUp_Values lookUpValue)
        {
            _dbContext.LookUp_Values.Add(lookUpValue);
            await _dbContext.SaveChangesAsync();
            return lookUpValue;
        }

        // Update an existing LookUp_Values
        public async Task UpdateLookUpValueAsync(LookUp_Values lookUpValue)
        {
            _dbContext.LookUp_Values.Update(lookUpValue);
            await _dbContext.SaveChangesAsync();
        }

        // Delete a LookUp_Values by its ValueId
        public async Task DeleteLookUpValueAsync(int valueId)
        {
            var existingLookUpValue = await _dbContext.LookUp_Values.FindAsync(valueId);
            if (existingLookUpValue == null)
            {
                throw new KeyNotFoundException("LookUp_Values not found.");
            }

            _dbContext.LookUp_Values.Remove(existingLookUpValue);
            await _dbContext.SaveChangesAsync();
        }

        // Import LookUp_Values from an Excel file
        public async Task<object> ImportLookUpValuesFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var lookUpValues = new List<LookUp_Values>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "")
                {
                    continue; // Skip empty rows
                }

                var description = worksheet.Cells[row, 1].Text;
                var arDescription = worksheet.Cells[row, 2].Text;
                var category = worksheet.Cells[row, 3].Text;
                var agreement = worksheet.Cells[row, 4].Text;
                var arAgreement = worksheet.Cells[row, 5].Text;
                var reqType = worksheet.Cells[row, 6].Text;
                var userType = worksheet.Cells[row, 7].Text;
                var isContract = worksheet.Cells[row, 8].Text;
                var legalCnt = worksheet.Cells[row, 9].Text;

                var lookUpValue = new LookUp_Values
                {
                    Description = description,
                    ArDescription = arDescription,
                    Category = category,
                    Agreement = agreement,
                    ArAgreement = arAgreement,
                    ReqType = reqType,
                    UserType = userType,
                    IsContract = int.TryParse(isContract, out var contract) ? contract : (int?)null,
                    LegalCnt = int.TryParse(legalCnt, out var legal) ? legal : (int?)null
                };

                lookUpValues.Add(lookUpValue);
            }

            // Add LookUp_Values to the database
            if (lookUpValues.Any())
            {
                await _dbContext.LookUp_Values.AddRangeAsync(lookUpValues);
                await _dbContext.SaveChangesAsync();
            }

            return new { message = "LookUp_Values imported successfully." };
        }

        // Export LookUp_Values to an Excel file
        public async Task<byte[]> ExportLookUpValuesToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("LookUpValues");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "Description";
            worksheet.Cells[1, 2].Value = "ArDescription";
            worksheet.Cells[1, 3].Value = "Category";
            worksheet.Cells[1, 4].Value = "Agreement";
            worksheet.Cells[1, 5].Value = "ArAgreement";
            worksheet.Cells[1, 6].Value = "ReqType";
            worksheet.Cells[1, 7].Value = "UserType";
            worksheet.Cells[1, 8].Value = "IsContract";
            worksheet.Cells[1, 9].Value = "LegalCnt";

            // Retrieve the list of LookUp_Values from the database
            var lookUpValues = await _dbContext.LookUp_Values.ToListAsync();

            // Write data to the worksheet
            for (int i = 0; i < lookUpValues.Count; i++)
            {
                var lookUpValue = lookUpValues[i];

                worksheet.Cells[i + 2, 1].Value = lookUpValue.Description;
                worksheet.Cells[i + 2, 2].Value = lookUpValue.ArDescription;
                worksheet.Cells[i + 2, 3].Value = lookUpValue.Category;
                worksheet.Cells[i + 2, 4].Value = lookUpValue.Agreement;
                worksheet.Cells[i + 2, 5].Value = lookUpValue.ArAgreement;
                worksheet.Cells[i + 2, 6].Value = lookUpValue.ReqType;
                worksheet.Cells[i + 2, 7].Value = lookUpValue.UserType;
                worksheet.Cells[i + 2, 8].Value = lookUpValue.IsContract;
                worksheet.Cells[i + 2, 9].Value = lookUpValue.LegalCnt;
            }

            // Return the Excel file as byte array
            return package.GetAsByteArray();
        }
    }
}
