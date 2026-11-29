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
    public class SmartSortRolesRepository : ISmartSortRolesInterfaces
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<SmartSortRolesRepository> _logger;

        public SmartSortRolesRepository(ApplicationDBContext dbContext, ILogger<SmartSortRolesRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<SmartSort_Roles?> GetSmartSortRoleByIdAsync(int roleId)
        {
            return await _dbContext.SmartSort_Roles
                .Include(c => c.City)  // Including the City object
                .FirstOrDefaultAsync(r => r.Id == roleId);
        }

        public async Task<IEnumerable<SmartSort_Roles>> GetAllSmartSortRolesAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            SmartSortRolesSortOption? sortOption = null)
        {
            var query = _dbContext.SmartSort_Roles
                .Include(c => c.City)  // Include City to access CityName
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(r =>
                                    r.City.CityName.Contains(searchTerm) ||
                                    //r.UserType.Contains(searchTerm) ||
                                    r.ReqSubType.Contains(searchTerm) ||
                                    r.RoleName.Contains(searchTerm) || 
                                    r.Description.Contains(searchTerm) ||
                                    r.IsActive.ToString().Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(r =>
                                    r.City.CityName.Contains(filterCriteria) ||
                                    //r.UserType.Contains(filterCriteria) ||
                                    r.ReqSubType.Contains(filterCriteria) ||
                                    r.RoleName.Contains(filterCriteria) ||
                                    r.Description.Contains(filterCriteria) ||
                                    r.IsActive.ToString().Contains(filterCriteria));
            }

            // Apply sorting based on SmartSortRolesSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    SmartSortRolesSortOption.RoleNameAscending => query.OrderBy(r => r.RoleName),
                    SmartSortRolesSortOption.RoleNameDescending => query.OrderByDescending(r => r.RoleName),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<SmartSort_Roles>> GetSmartSortRolesAsync()
        {
            return await _dbContext.SmartSort_Roles
                .Include(c => c.City)  // Including the City to get CityName
                .ToListAsync();
        }

        public async Task<int> GetTotalSmartSortRoleCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.SmartSort_Roles
               .Include(c => c.City)  // Include City to access CityName
               .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(r =>
                                    r.City.CityName.Contains(searchTerm) ||
                                    //r.UserType.Contains(searchTerm) ||
                                    r.ReqSubType.Contains(searchTerm) ||
                                    r.RoleName.Contains(searchTerm) ||
                                    r.Description.Contains(searchTerm) ||
                                    r.IsActive.ToString().Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(r =>
                                    r.City.CityName.Contains(filterCriteria) ||
                                    //r.UserType.Contains(filterCriteria) ||
                                    r.ReqSubType.Contains(filterCriteria) ||
                                    r.RoleName.Contains(filterCriteria) ||
                                    r.Description.Contains(filterCriteria) ||
                                    r.IsActive.ToString().Contains(filterCriteria));
            }

            return await query.CountAsync();
        }

        public async Task<bool> CheckSmartSortRoleExistsAsync(string? reqSubtype, int cityId)
        {
            // If reqSubtype or cityId is null/empty, return false
            if (string.IsNullOrEmpty(reqSubtype) || cityId <= 0)
            {
                return false;
            }

            // Check if a SmartSortRole with the same reqSubtype and cityId exists
            return await _dbContext.SmartSort_Roles
                .AnyAsync(r => r.ReqSubType == reqSubtype && r.CityId == cityId);
        }


        public async Task<SmartSort_Roles> CreateSmartSortRoleAsync(SmartSort_Roles smartSortRole)
        {
            _dbContext.SmartSort_Roles.Add(smartSortRole);
            await _dbContext.SaveChangesAsync();
            return smartSortRole;
        }

        public async Task UpdateSmartSortRoleAsync(SmartSort_Roles smartSortRole)
        {
            // Find the existing role by its ID
            var existingRole = await _dbContext.SmartSort_Roles.FindAsync(smartSortRole.Id);
            if (existingRole == null)
            {
                throw new KeyNotFoundException("SmartSortRole not found.");
            }

            // Update fields of the existing role
            existingRole.RoleName = smartSortRole.RoleName;
            existingRole.Description = smartSortRole.Description;
            existingRole.Ar_Description = smartSortRole.Ar_Description;  // Arabic Description
            existingRole.RoleKey = smartSortRole.RoleKey;
            existingRole.SavedAddressLimit = smartSortRole.SavedAddressLimit;
            existingRole.CityId = smartSortRole.CityId;  // Ensure CityId is updated
            existingRole.Ar_RoleName = smartSortRole.Ar_RoleName;
            existingRole.UserType = smartSortRole.UserType;  // Updated UserType
            existingRole.ReqSubType = smartSortRole.ReqSubType;  // Updated ReqSubType

            // Mark the role for update in the context
            _dbContext.SmartSort_Roles.Update(existingRole);
            await _dbContext.SaveChangesAsync();
        }


        public async Task DeleteSmartSortRoleAsync(int roleId)
        {
            var smartSortRole = await _dbContext.SmartSort_Roles.FindAsync(roleId);
            if (smartSortRole == null)
            {
                throw new KeyNotFoundException("SmartSortRole not found.");
            }

            _dbContext.SmartSort_Roles.Remove(smartSortRole);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<object> ImportSmartSortRolesFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var smartSortRoles = new List<SmartSort_Roles>();
            var existingRoles = new List<SmartSort_Roles>();
            var newRoles = new List<SmartSort_Roles>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var roleName = worksheet.Cells[row, 1].Text;
                var description = worksheet.Cells[row, 2].Text;
                var arDescription = worksheet.Cells[row, 3].Text;  // Assuming Ar_Description is in column 3
                var arRoleName = worksheet.Cells[row, 4].Text;  // Assuming Ar_RoleName is in column 4
                var savedAddressLimit = int.TryParse(worksheet.Cells[row, 5].Text, out var savedAddress) ? savedAddress : 0;  // Column 5
                var cityId = int.TryParse(worksheet.Cells[row, 6].Text, out var cityIdVal) ? cityIdVal : 0; // Assuming CityId is in column 6
                var userType = worksheet.Cells[row, 7].Text;  // Assuming UserType is in column 7
                var reqSubType = worksheet.Cells[row, 8].Text;  // Assuming ReqSubType is in column 8

                var existingRole = await _dbContext.SmartSort_Roles
                    .FirstOrDefaultAsync(r => r.RoleName == roleName);

                if (existingRole != null)
                {
                    existingRole.RoleName = roleName;
                    existingRole.Description = description;
                    existingRole.Ar_Description = arDescription;
                    existingRole.Ar_RoleName = arRoleName;
                    existingRole.SavedAddressLimit = savedAddressLimit;
                    existingRole.CityId = cityId;
                    existingRole.UserType = userType;
                    existingRole.ReqSubType = reqSubType;

                    existingRoles.Add(existingRole); // Track updated roles
                }
                else
                {
                    var newRole = new SmartSort_Roles
                    {
                        RoleName = roleName,
                        Description = description,
                        Ar_Description = arDescription,
                        Ar_RoleName = arRoleName,
                        SavedAddressLimit = savedAddressLimit,
                        CityId = cityId,
                        UserType = userType,
                        ReqSubType = reqSubType
                    };

                    smartSortRoles.Add(newRole);
                    newRoles.Add(newRole); // Track new roles
                }
            }

            if (smartSortRoles.Any())
            {
                await _dbContext.SmartSort_Roles.AddRangeAsync(smartSortRoles);
                await _dbContext.SaveChangesAsync();
            }

            if (existingRoles.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "SmartSortRoles imported successfully.",
                newRecords = newRoles.Count,
                existingRecords = existingRoles.Count,
                newRoleNames = newRoles.Select(r => r.RoleName).ToList(),
                existingRoleNames = existingRoles.Select(r => r.RoleName).ToList()
            };

            return response;
        }

        public async Task<byte[]> ExportSmartSortRolesToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("SmartSortRoles");

            // Set headers for columns
            worksheet.Cells[1, 1].Value = "RoleName";
            worksheet.Cells[1, 2].Value = "Description";
            worksheet.Cells[1, 3].Value = "Arabic Description";
            worksheet.Cells[1, 4].Value = "Arabic RoleName";
            worksheet.Cells[1, 5].Value = "Saved Address Limit";
            worksheet.Cells[1, 6].Value = "CityId";
            worksheet.Cells[1, 7].Value = "UserType";
            worksheet.Cells[1, 8].Value = "ReqSubType";

            var roles = await _dbContext.SmartSort_Roles.ToListAsync();

            for (int i = 0; i < roles.Count; i++)
            {
                var role = roles[i];

                worksheet.Cells[i + 2, 1].Value = role.RoleName;
                worksheet.Cells[i + 2, 2].Value = role.Description;
                worksheet.Cells[i + 2, 3].Value = role.Ar_Description;
                worksheet.Cells[i + 2, 4].Value = role.Ar_RoleName;
                worksheet.Cells[i + 2, 5].Value = role.SavedAddressLimit;
                worksheet.Cells[i + 2, 6].Value = role.CityId;
                worksheet.Cells[i + 2, 7].Value = role.UserType;  // UserType column
                worksheet.Cells[i + 2, 8].Value = role.ReqSubType;  // ReqSubType column
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            return package.GetAsByteArray();
        }
    }
}
