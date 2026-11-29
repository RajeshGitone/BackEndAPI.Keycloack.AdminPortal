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
    public class LegalAgreementsRepository : ILegalAgreementsInterfaces
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<LegalAgreementsRepository> _logger;

        public LegalAgreementsRepository(ApplicationDBContext dbContext, ILogger<LegalAgreementsRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<LookUp_Values?> GetLegalAgreementByIdAsync(int id)
        {
            return await _dbContext.LookUp_Values
                .FirstOrDefaultAsync(l => l.ValueId == id && l.LookId == 6); // Assuming LookId for Legal Agreements is 6
        }

        public async Task<IEnumerable<LookUp_Values>> GetAllLegalAgreementsAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            LegalAgreementsSortOption? sortOption = null) // SortOption for Legal Agreements
        {
            var query = _dbContext.LookUp_Values
                .Where(l => l.LookId == 6) // Only Legal Agreements with LookId 6
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(l =>
                                    l.Description.Contains(searchTerm) || 
                                    l.ArDescription.Contains(searchTerm) ||
                                    l.Category.Contains(searchTerm) ||
                                    l.ReqType.Contains(searchTerm) ||
                                    l.UserType.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(l =>
                                    l.Description.Contains(filterCriteria) ||
                                    l.ArDescription.Contains(filterCriteria) ||
                                    l.Category.Contains(filterCriteria) ||
                                    l.ReqType.Contains(filterCriteria) ||
                                    l.UserType.Contains(filterCriteria));
            }

            // Apply sorting based on LegalAgreementsSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    LegalAgreementsSortOption.DescriptionAsc => query.OrderBy(l => l.Description),
                    LegalAgreementsSortOption.DescriptionDesc => query.OrderByDescending(l => l.Description),
                    LegalAgreementsSortOption.CreatedDateAsc => query.OrderBy(l => l.CreatedDateTime),
                    LegalAgreementsSortOption.CreatedDateDesc => query.OrderByDescending(l => l.CreatedDateTime),
                    LegalAgreementsSortOption.CategoryAsc => query.OrderBy(l => l.Category),
                    LegalAgreementsSortOption.CategoryDesc => query.OrderByDescending(l => l.Category),
                    LegalAgreementsSortOption.IsContractAsc => query.OrderBy(l => l.IsContract),
                    LegalAgreementsSortOption.IsContractDesc => query.OrderByDescending(l => l.IsContract),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<LookUp_Values>> GetLegalAgreementsAsync()
        {
            return await _dbContext.LookUp_Values
                .Where(l => l.LookId == 6) // Only Legal Agreements with LookId 6
                .ToListAsync();
        }

        public async Task<int> GetTotalLegalAgreementsCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.LookUp_Values
                .Where(l => l.LookId == 6) // Only Legal Agreements with LookId 6
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(l =>
                                    l.Description.Contains(searchTerm) ||
                                    l.ArDescription.Contains(searchTerm) ||
                                    l.Category.Contains(searchTerm) ||
                                    l.ReqType.Contains(searchTerm) ||
                                    l.UserType.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(l =>
                                    l.Description.Contains(filterCriteria) ||
                                    l.ArDescription.Contains(filterCriteria) ||
                                    l.Category.Contains(filterCriteria) ||
                                    l.ReqType.Contains(filterCriteria) ||
                                    l.UserType.Contains(filterCriteria));
            }
            return await query.CountAsync();
        }

        public async Task<bool> CheckLegalAgreementExistsAsync(string? description)
        {
            if (string.IsNullOrEmpty(description))
            {
                return false;
            }

            return await _dbContext.LookUp_Values
                .AnyAsync(l => l.Description == description && l.LookId == 6); // Only Legal Agreements with LookId 6
        }

        public async Task<LookUp_Values> CreateLegalAgreementAsync(LookUp_Values legalAgreement)
        {
            // Force LookId to be 6, regardless of the input
            legalAgreement.LookId = 6;

            // Set creation metadata
            legalAgreement.CreatedDateTime = DateTime.Now;
            legalAgreement.UpdatedDateTime = DateTime.Now;

            _dbContext.LookUp_Values.Add(legalAgreement);
            await _dbContext.SaveChangesAsync();
            return legalAgreement;
        }

        public async Task UpdateLegalAgreementAsync(LookUp_Values legalAgreement)
        {
            var existingLegalAgreement = await _dbContext.LookUp_Values
                .FirstOrDefaultAsync(l => l.ValueId == legalAgreement.ValueId && l.LookId == 6); // Ensure LookId is 6

            if (existingLegalAgreement == null)
            {
                throw new KeyNotFoundException("Legal Agreement not found.");
            }

            // Update fields (except LookId, which remains 6)
            existingLegalAgreement.LookId = 6;
            existingLegalAgreement.Description = legalAgreement.Description;
            existingLegalAgreement.ArDescription = legalAgreement.ArDescription;
            existingLegalAgreement.Category = legalAgreement.Category;
            existingLegalAgreement.Agreement = legalAgreement.Agreement;
            existingLegalAgreement.ArAgreement = legalAgreement.ArAgreement;
            existingLegalAgreement.ReqType = legalAgreement.ReqType;
            existingLegalAgreement.UserType = legalAgreement.UserType;
            existingLegalAgreement.IsContract = legalAgreement.IsContract;
            existingLegalAgreement.LegalCnt = legalAgreement.LegalCnt;
            existingLegalAgreement.UpdatedBy = legalAgreement.UpdatedBy;
            existingLegalAgreement.UpdatedDateTime = DateTime.Now;

            _dbContext.LookUp_Values.Update(existingLegalAgreement);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteLegalAgreementAsync(int id)
        {
            var legalAgreement = await _dbContext.LookUp_Values
                .FirstOrDefaultAsync(l => l.ValueId == id && l.LookId == 6); // Ensure LookId is 6

            if (legalAgreement == null)
            {
                throw new KeyNotFoundException("Legal Agreement not found.");
            }

            _dbContext.LookUp_Values.Remove(legalAgreement);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<object> ImportLegalAgreementsFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var legalAgreements = new List<LookUp_Values>();
            var existingLegalAgreements = new List<LookUp_Values>();
            var newLegalAgreements = new List<LookUp_Values>();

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

                var existingLegalAgreement = await _dbContext.LookUp_Values
                    .FirstOrDefaultAsync(l => l.Description == description && l.LookId == 6); // Only Legal Agreements with LookId 6

                if (existingLegalAgreement != null)
                {
                    existingLegalAgreement.Description = description;
                    existingLegalAgreement.ArDescription = arDescription;
                    existingLegalAgreement.Category = category;
                    existingLegalAgreement.Agreement = agreement;

                    existingLegalAgreements.Add(existingLegalAgreement);
                }
                else
                {
                    var newLegalAgreement = new LookUp_Values
                    {
                        Description = description,
                        ArDescription = arDescription,
                        Category = category,
                        Agreement = agreement,
                        LookId = 6 // Ensure LookId is 6
                    };

                    legalAgreements.Add(newLegalAgreement);
                    newLegalAgreements.Add(newLegalAgreement);
                }
            }

            if (legalAgreements.Any())
            {
                await _dbContext.LookUp_Values.AddRangeAsync(legalAgreements);
                await _dbContext.SaveChangesAsync();
            }

            if (existingLegalAgreements.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "Legal Agreements imported successfully.",
                newRecords = newLegalAgreements.Count,
                existingRecords = existingLegalAgreements.Count,
                newDescriptions = newLegalAgreements.Select(l => l.Description).ToList(),
                existingDescriptions = existingLegalAgreements.Select(l => l.Description).ToList()
            };

            return response;
        }

        public async Task<byte[]> ExportLegalAgreementsToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Legal Agreements");

            // Set headers for columns
            worksheet.Cells[1, 1].Value = "Description";
            worksheet.Cells[1, 2].Value = "Arabic Description";
            worksheet.Cells[1, 3].Value = "Category";
            worksheet.Cells[1, 4].Value = "Agreement";

            var legalAgreements = await _dbContext.LookUp_Values
                .Where(l => l.LookId == 6) // Only Legal Agreements with LookId 6
                .ToListAsync();

            for (int i = 0; i < legalAgreements.Count; i++)
            {
                var legalAgreement = legalAgreements[i];

                worksheet.Cells[i + 2, 1].Value = legalAgreement.Description;
                worksheet.Cells[i + 2, 2].Value = legalAgreement.ArDescription;
                worksheet.Cells[i + 2, 3].Value = legalAgreement.Category;
                worksheet.Cells[i + 2, 4].Value = legalAgreement.Agreement;
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            return package.GetAsByteArray();
        }
    }
}
