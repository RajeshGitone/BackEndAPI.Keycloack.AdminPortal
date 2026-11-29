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
    public class DeActivationReasonsRepository : IDeActivationReasonsInterfaces
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<DeActivationReasonsRepository> _logger;

        public DeActivationReasonsRepository(ApplicationDBContext dbContext, ILogger<DeActivationReasonsRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<DeActivationReasons?> GetDeActivationReasonByIdAsync(int id)
        {
            return await _dbContext.DeActivationReasons
                .Include(c => c.City)  // Including City for CityName if needed
                .FirstOrDefaultAsync(dr => dr.Id == id);
        }

        public async Task<IEnumerable<DeActivationReasons>> GetAllDeActivationReasonsAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            DeActivationReasonsSortOption? sortOption = null) // Optional sort option
        {
            var query = _dbContext.DeActivationReasons
                .Include(c => c.City)  // Include City for CityName
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(dr =>
                                    dr.Description.Contains(searchTerm) || 
                                    dr.Ar_Description.Contains(searchTerm) ||
                                    dr.IsActive.ToString().Contains(searchTerm) ||
                                    dr.City.CityName.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(dr =>
                                    dr.Description.Contains(filterCriteria) ||
                                    dr.Ar_Description.Contains(filterCriteria) ||
                                    dr.IsActive.ToString().Contains(filterCriteria) ||
                                    dr.City.CityName.Contains(filterCriteria));
            }

            // Apply sorting based on DeActivationReasonsSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    DeActivationReasonsSortOption.DescriptionAsc => query.OrderBy(dr => dr.Description),
                    DeActivationReasonsSortOption.DescriptionDesc => query.OrderByDescending(dr => dr.Description),
                    DeActivationReasonsSortOption.CreatedDateAsc => query.OrderBy(dr => dr.CreatedDateTime),
                    DeActivationReasonsSortOption.CreatedDateDesc => query.OrderByDescending(dr => dr.CreatedDateTime),
                    DeActivationReasonsSortOption.IsActiveAsc => query.OrderBy(dr => dr.IsActive),
                    DeActivationReasonsSortOption.IsActiveDesc => query.OrderByDescending(dr => dr.IsActive),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<DeActivationReasons>> GetDeActivationReasonsAsync()
        {
            return await _dbContext.DeActivationReasons
                .Include(c => c.City)  // Including City for CityName
                .ToListAsync();
        }

        public async Task<int> GetTotalDeActivationReasonCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.DeActivationReasons
                .Include(c => c.City)  // Include City for CityName
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(dr =>
                                    dr.Description.Contains(searchTerm) ||
                                    dr.Ar_Description.Contains(searchTerm) ||
                                    dr.IsActive.ToString().Contains(searchTerm) ||
                                    dr.City.CityName.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(dr =>
                                    dr.Description.Contains(filterCriteria) ||
                                    dr.Ar_Description.Contains(filterCriteria) ||
                                    dr.IsActive.ToString().Contains(filterCriteria) ||
                                    dr.City.CityName.Contains(filterCriteria));
            }

            return await query.CountAsync();
        }

        public async Task<bool> CheckDeActivationReasonExistsAsync(string? description,int? cityid)
        {
            if (string.IsNullOrEmpty(description))
            {
                return false;
            }

            return await _dbContext.DeActivationReasons
                .AnyAsync(dr => dr.Description == description && dr.CityId == cityid);
        }

        public async Task<DeActivationReasons> CreateDeActivationReasonAsync(DeActivationReasons deActivationReason)
        {
            // Validate CreatedDateTime
            if (deActivationReason.CreatedDateTime.HasValue)
            {
                if (deActivationReason.CreatedDateTime < new DateTime(1753, 1, 1) || deActivationReason.CreatedDateTime > new DateTime(9999, 12, 31))
                {
                    throw new ArgumentOutOfRangeException(nameof(deActivationReason.CreatedDateTime), "The datetime value is out of range.");
                }
            }
            else
            {
                // Set default CreatedDateTime if null
                deActivationReason.CreatedDateTime = DateTime.Now;
            }

            _dbContext.DeActivationReasons.Add(deActivationReason);
            await _dbContext.SaveChangesAsync();
            return deActivationReason;
        }

        public async Task UpdateDeActivationReasonAsync(DeActivationReasons deActivationReason)
        {
            var existingDeActivationReason = await _dbContext.DeActivationReasons.FindAsync(deActivationReason.Id);
            if (existingDeActivationReason == null)
            {
                throw new KeyNotFoundException("DeActivationReason not found.");
            }

            // Update fields
            existingDeActivationReason.Description = deActivationReason.Description;
            existingDeActivationReason.Ar_Description = deActivationReason.Ar_Description;
            existingDeActivationReason.IsActive = deActivationReason.IsActive;
            existingDeActivationReason.CityId = deActivationReason.CityId;
            existingDeActivationReason.CreatedDateTime = deActivationReason.CreatedDateTime;
            existingDeActivationReason.ModifiedBy = deActivationReason.ModifiedBy;
            existingDeActivationReason.UpdatedDateTime = DateTime.Now;

            _dbContext.DeActivationReasons.Update(existingDeActivationReason);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteDeActivationReasonAsync(int id)
        {
            var deActivationReason = await _dbContext.DeActivationReasons.FindAsync(id);
            if (deActivationReason == null)
            {
                throw new KeyNotFoundException("DeActivationReason not found.");
            }

            _dbContext.DeActivationReasons.Remove(deActivationReason);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<object> ImportDeActivationReasonsFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var deActivationReasons = new List<DeActivationReasons>();
            var existingDeActivationReasons = new List<DeActivationReasons>();
            var newDeActivationReasons = new List<DeActivationReasons>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var description = worksheet.Cells[row, 1].Text;
                var arDescription = worksheet.Cells[row, 2].Text;
                var isActive = bool.TryParse(worksheet.Cells[row, 3].Text, out var isActiveVal) ? isActiveVal : true;
                var cityId = int.TryParse(worksheet.Cells[row, 4].Text, out var cityIdVal) ? cityIdVal : 0;

                var existingDeActivationReason = await _dbContext.DeActivationReasons
                    .FirstOrDefaultAsync(dr => dr.Description == description);

                if (existingDeActivationReason != null)
                {
                    existingDeActivationReason.Description = description;
                    existingDeActivationReason.Ar_Description = arDescription;
                    existingDeActivationReason.IsActive = isActive;
                    existingDeActivationReason.CityId = cityId;

                    existingDeActivationReasons.Add(existingDeActivationReason);
                }
                else
                {
                    var newDeActivationReason = new DeActivationReasons
                    {
                        Description = description,
                        Ar_Description = arDescription,
                        IsActive = isActive,
                        CityId = cityId
                    };

                    deActivationReasons.Add(newDeActivationReason);
                    newDeActivationReasons.Add(newDeActivationReason);
                }
            }

            if (deActivationReasons.Any())
            {
                await _dbContext.DeActivationReasons.AddRangeAsync(deActivationReasons);
                await _dbContext.SaveChangesAsync();
            }

            if (existingDeActivationReasons.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "DeActivationReasons imported successfully.",
                newRecords = newDeActivationReasons.Count,
                existingRecords = existingDeActivationReasons.Count,
                newDescriptions = newDeActivationReasons.Select(dr => dr.Description).ToList(),
                existingDescriptions = existingDeActivationReasons.Select(dr => dr.Description).ToList()
            };

            return response;
        }

        public async Task<byte[]> ExportDeActivationReasonsToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("DeActivationReasons");

            // Set headers for columns
            worksheet.Cells[1, 1].Value = "Description";
            worksheet.Cells[1, 2].Value = "Arabic Description";
            worksheet.Cells[1, 3].Value = "IsActive";
            worksheet.Cells[1, 4].Value = "CityId";

            var deActivationReasons = await _dbContext.DeActivationReasons.ToListAsync();

            for (int i = 0; i < deActivationReasons.Count; i++)
            {
                var dr = deActivationReasons[i];

                worksheet.Cells[i + 2, 1].Value = dr.Description;
                worksheet.Cells[i + 2, 2].Value = dr.Ar_Description;
                worksheet.Cells[i + 2, 3].Value = dr.IsActive;
                worksheet.Cells[i + 2, 4].Value = dr.CityId;
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            return package.GetAsByteArray();
        }
    }
}
