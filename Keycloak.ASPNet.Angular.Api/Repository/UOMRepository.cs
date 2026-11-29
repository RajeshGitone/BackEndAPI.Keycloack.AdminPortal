using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class UOMRepository : IUOMInterfaces
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<UOMRepository> _logger;

        public UOMRepository(ApplicationDBContext dbContext, ILogger<UOMRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<LookUp_Values?> GetUOMByIdAsync(int id)
        {
            return await _dbContext.LookUp_Values
                .FirstOrDefaultAsync(u => u.ValueId == id && u.LookId == 7); // Only UOMs with LookID 7
        }

        public async Task<IEnumerable<LookUp_Values>> GetAllUOMsAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            UOMSortOption? sortOption = null) // Added sortOption parameter as per interface
        {
            var query = _dbContext.LookUp_Values
                .Where(l => l.LookId == 7) // Only UOMs with LookID 7
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(u =>
                    u.Description.Contains(searchTerm) || 
                    u.ArDescription.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(u =>
                    u.Description.Contains(filterCriteria) ||
                    u.ArDescription.Contains(filterCriteria));
            }

            // Apply sorting based on UOMSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    UOMSortOption.DescriptionAsc => query.OrderBy(u => u.Description),
                    UOMSortOption.DescriptionDesc => query.OrderByDescending(u => u.Description),
                    UOMSortOption.CreatedDateAsc => query.OrderBy(u => u.CreatedDateTime),
                    UOMSortOption.CreatedDateDesc => query.OrderByDescending(u => u.CreatedDateTime),
                    UOMSortOption.CategoryAsc => query.OrderBy(u => u.Category),
                    UOMSortOption.CategoryDesc => query.OrderByDescending(u => u.Category),
                    UOMSortOption.IsContractAsc => query.OrderBy(u => u.IsContract),
                    UOMSortOption.IsContractDesc => query.OrderByDescending(u => u.IsContract),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<LookUp_Values>> GetUOMsAsync()
        {
            return await _dbContext.LookUp_Values
                .Where(l => l.LookId == 7) // Only UOMs with LookID 7
                .ToListAsync();
        }

        public async Task<int> GetTotalUOMCountAsync(string? searchTerm = null,string? filterCriteria = null)
        {
            return await _dbContext.LookUp_Values
                .Where(l => l.LookId == 7) // Only UOMs with LookID 7
                .CountAsync();
        }

        public async Task<bool> CheckUOMExistsAsync(string? description)
        {
            if (string.IsNullOrEmpty(description))
            {
                return false;
            }

            return await _dbContext.LookUp_Values
                .AnyAsync(u => u.Description == description && u.LookId == 7); // Only UOMs with LookID 7
        }

        public async Task<LookUp_Values> CreateUOMAsync(LookUp_Values uom)
        {
            // Force LookID to be 7, regardless of the input
            uom.LookId = 7;

            // Set creation metadata
            uom.CreatedDateTime = DateTime.Now;
            uom.UpdatedDateTime = DateTime.Now;

            _dbContext.LookUp_Values.Add(uom);
            await _dbContext.SaveChangesAsync();
            return uom;
        }

        public async Task UpdateUOMAsync(LookUp_Values uom)
        {
            var existingUOM = await _dbContext.LookUp_Values
                .FirstOrDefaultAsync(u => u.ValueId == uom.ValueId && u.LookId == 7); // Ensure LookID is 7

            if (existingUOM == null)
            {
                throw new KeyNotFoundException("UOM not found.");
            }

            // Update fields (except LookID, which remains 7)
            existingUOM.LookId = 7;
            existingUOM.Description = uom.Description;
            existingUOM.ArDescription = uom.ArDescription;
            existingUOM.Category = uom.Category;
            existingUOM.Agreement = uom.Agreement;
            existingUOM.ArAgreement = uom.ArAgreement;
            existingUOM.ReqType = uom.ReqType;
            existingUOM.UserType = uom.UserType;
            existingUOM.IsContract = uom.IsContract;
            existingUOM.LegalCnt = uom.LegalCnt;
            existingUOM.UpdatedBy = uom.UpdatedBy;
            existingUOM.UpdatedDateTime = DateTime.Now;

            _dbContext.LookUp_Values.Update(existingUOM);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteUOMAsync(int id)
        {
            var uom = await _dbContext.LookUp_Values
                .FirstOrDefaultAsync(u => u.ValueId == id && u.LookId == 7); // Ensure LookID is 7

            if (uom == null)
            {
                throw new KeyNotFoundException("UOM not found.");
            }

            _dbContext.LookUp_Values.Remove(uom);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<object> ImportUOMsFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var uoms = new List<LookUp_Values>();
            var existingUOMs = new List<LookUp_Values>();
            var newUOMs = new List<LookUp_Values>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var description = worksheet.Cells[row, 1].Text;
                var arDescription = worksheet.Cells[row, 2].Text;
                var category = worksheet.Cells[row, 3].Text;
                var agreement = worksheet.Cells[row, 4].Text;

                var existingUOM = await _dbContext.LookUp_Values
                    .FirstOrDefaultAsync(u => u.Description == description && u.LookId == 7); // Only UOMs with LookID 7

                if (existingUOM != null)
                {
                    existingUOM.Description = description;
                    existingUOM.ArDescription = arDescription;
                    existingUOM.Category = category;
                    existingUOM.Agreement = agreement;

                    existingUOMs.Add(existingUOM);
                }
                else
                {
                    var newUOM = new LookUp_Values
                    {
                        Description = description,
                        ArDescription = arDescription,
                        Category = category,
                        Agreement = agreement,
                        LookId = 7 // Ensure LookID is 7
                    };

                    uoms.Add(newUOM);
                    newUOMs.Add(newUOM);
                }
            }

            if (uoms.Any())
            {
                await _dbContext.LookUp_Values.AddRangeAsync(uoms);
                await _dbContext.SaveChangesAsync();
            }

            if (existingUOMs.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "UOMs imported successfully.",
                newRecords = newUOMs.Count,
                existingRecords = existingUOMs.Count,
                newDescriptions = newUOMs.Select(u => u.Description).ToList(),
                existingDescriptions = existingUOMs.Select(u => u.Description).ToList()
            };

            return response;
        }

        public async Task<byte[]> ExportUOMsToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("UOMs");

            // Set headers for columns
            worksheet.Cells[1, 1].Value = "Description";
            worksheet.Cells[1, 2].Value = "Arabic Description";
            worksheet.Cells[1, 3].Value = "Category";
            worksheet.Cells[1, 4].Value = "Agreement";

            var uoms = await _dbContext.LookUp_Values
                .Where(u => u.LookId == 7) // Only UOMs with LookID 7
                .ToListAsync();

            for (int i = 0; i < uoms.Count; i++)
            {
                var uom = uoms[i];

                worksheet.Cells[i + 2, 1].Value = uom.Description;
                worksheet.Cells[i + 2, 2].Value = uom.ArDescription;
                worksheet.Cells[i + 2, 3].Value = uom.Category;
                worksheet.Cells[i + 2, 4].Value = uom.Agreement;
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            return package.GetAsByteArray();
        }
    }
}
