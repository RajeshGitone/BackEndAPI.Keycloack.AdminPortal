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
    public class IssueTrackTypesRepository : IIssueTrackTypesInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<IssueTrackTypesRepository> _logger;

        public IssueTrackTypesRepository(ApplicationDBContext dbContext, ILogger<IssueTrackTypesRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<IssueTrackTypes?> GetIssueTrackTypeByIdAsync(int id)
        {
            return await _dbContext.IssueTrackTypes
                .FirstOrDefaultAsync(it => it.Id == id);
        }

        public async Task<IEnumerable<IssueTrackTypes>> GetAllIssueTrackTypesAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            IssueTrackTypesSortOption? sortOption = null) // Optional sort option
        {
            var query = _dbContext.IssueTrackTypes.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(it =>
                                    it.Name.Contains(searchTerm) || 
                                    it.Ar_Name.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(it =>
                                    it.Name.Contains(filterCriteria) ||
                                    it.Ar_Name.Contains(filterCriteria));
            }

            // Apply sorting based on IssueTrackTypesSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    IssueTrackTypesSortOption.NameAsc => query.OrderBy(it => it.Name),
                    IssueTrackTypesSortOption.NameDesc => query.OrderByDescending(it => it.Name),
                    IssueTrackTypesSortOption.CreatedDateAsc => query.OrderBy(it => it.CreatedDateTime),
                    IssueTrackTypesSortOption.CreatedDateDesc => query.OrderByDescending(it => it.CreatedDateTime),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<IssueTrackTypes>> GetIssueTrackTypesAsync()
        {
            return await _dbContext.IssueTrackTypes.ToListAsync();
        }

        public async Task<int> GetTotalIssueTrackTypeCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.IssueTrackTypes.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(it =>
                                    it.Name.Contains(searchTerm) ||
                                    it.Ar_Name.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(it =>
                                    it.Name.Contains(filterCriteria) ||
                                    it.Ar_Name.Contains(filterCriteria));
            }
            return await query.CountAsync();
        }

        public async Task<bool> CheckIssueTrackTypeExistsAsync(string? name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            return await _dbContext.IssueTrackTypes
                .AnyAsync(it => it.Name == name);
        }

        public async Task<IssueTrackTypes> CreateIssueTrackTypeAsync(IssueTrackTypes issueTrackType)
        {
            // Validate if CreatedDateTime is not null and falls within the valid range
            if (issueTrackType.CreatedDateTime.HasValue)
            {
                if (issueTrackType.CreatedDateTime < new DateTime(1753, 1, 1) || issueTrackType.CreatedDateTime > new DateTime(9999, 12, 31))
                {
                    throw new ArgumentOutOfRangeException(nameof(issueTrackType.CreatedDateTime), "The datetime value is out of range.");
                }
            }
            else
            {
                // Handle the case when CreatedDateTime is null (set to current date if necessary)
                issueTrackType.CreatedDateTime = DateTime.Now;
            }

            // Add the IssueTrackType to the database context
            _dbContext.IssueTrackTypes.Add(issueTrackType);

            // Save changes asynchronously
            await _dbContext.SaveChangesAsync();

            // Return the created IssueTrackType
            return issueTrackType;
        }

        public async Task UpdateIssueTrackTypeAsync(IssueTrackTypes issueTrackType)
        {
            var existingIssueTrackType = await _dbContext.IssueTrackTypes.FindAsync(issueTrackType.Id);
            if (existingIssueTrackType == null)
            {
                throw new KeyNotFoundException("IssueTrackType not found.");
            }

            // Update fields
            existingIssueTrackType.Name = issueTrackType.Name;
            existingIssueTrackType.Ar_Name = issueTrackType.Ar_Name;
            existingIssueTrackType.CreatedDateTime = issueTrackType.CreatedDateTime;

            _dbContext.IssueTrackTypes.Update(existingIssueTrackType);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteIssueTrackTypeAsync(int id)
        {
            var issueTrackType = await _dbContext.IssueTrackTypes.FindAsync(id);
            if (issueTrackType == null)
            {
                throw new KeyNotFoundException("IssueTrackType not found.");
            }

            _dbContext.IssueTrackTypes.Remove(issueTrackType);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<object> ImportIssueTrackTypesFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var issueTrackTypes = new List<IssueTrackTypes>();
            var existingIssueTrackTypes = new List<IssueTrackTypes>();
            var newIssueTrackTypes = new List<IssueTrackTypes>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var name = worksheet.Cells[row, 1].Text;
                var arName = worksheet.Cells[row, 2].Text;
                var createdDateTime = DateTime.TryParse(worksheet.Cells[row, 3].Text, out var createdDate) ? createdDate : DateTime.Now;

                var existingIssueTrackType = await _dbContext.IssueTrackTypes
                    .FirstOrDefaultAsync(it => it.Name == name);

                if (existingIssueTrackType != null)
                {
                    existingIssueTrackType.Name = name;
                    existingIssueTrackType.Ar_Name = arName;
                    existingIssueTrackType.CreatedDateTime = createdDateTime;

                    existingIssueTrackTypes.Add(existingIssueTrackType);
                }
                else
                {
                    var newIssueTrackType = new IssueTrackTypes
                    {
                        Name = name,
                        Ar_Name = arName,
                        CreatedDateTime = createdDateTime
                    };

                    issueTrackTypes.Add(newIssueTrackType);
                    newIssueTrackTypes.Add(newIssueTrackType);
                }
            }

            if (issueTrackTypes.Any())
            {
                await _dbContext.IssueTrackTypes.AddRangeAsync(issueTrackTypes);
                await _dbContext.SaveChangesAsync();
            }

            if (existingIssueTrackTypes.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "IssueTrackTypes imported successfully.",
                newRecords = newIssueTrackTypes.Count,
                existingRecords = existingIssueTrackTypes.Count,
                newNames = newIssueTrackTypes.Select(it => it.Name).ToList(),
                existingNames = existingIssueTrackTypes.Select(it => it.Name).ToList()
            };

            return response;
        }

        public async Task<byte[]> ExportIssueTrackTypesToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("IssueTrackTypes");

            // Set headers for columns
            worksheet.Cells[1, 1].Value = "Name";
            worksheet.Cells[1, 2].Value = "Arabic Name";
            worksheet.Cells[1, 3].Value = "Created Date Time";

            var issueTrackTypes = await _dbContext.IssueTrackTypes.ToListAsync();

            for (int i = 0; i < issueTrackTypes.Count; i++)
            {
                var it = issueTrackTypes[i];

                worksheet.Cells[i + 2, 1].Value = it.Name;
                worksheet.Cells[i + 2, 2].Value = it.Ar_Name;
                worksheet.Cells[i + 2, 3].Value = it.CreatedDateTime?.ToString("yyyy-MM-dd HH:mm:ss");
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            return package.GetAsByteArray();
        }
    }
}
