using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class RoleRequestTypeMappingRepository : IRoleRequestTypeMappingInterfaces
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<RoleRequestTypeMappingRepository> _logger;

        public RoleRequestTypeMappingRepository(ApplicationDBContext dBContext,ILogger<RoleRequestTypeMappingRepository> logger)
        {
            _dbContext = dBContext;
            _logger = logger;
        }
        public Task<bool> CheckRoleRequestTypeMappingExistsAsync(int? smartsortRoleId, int? requestTypeRoleId)
        {
            throw new NotImplementedException();
        }

        public async Task<Role_RequestTypeMappings> CreateRoleRequestTypeMappingAsync(Role_RequestTypeMappings roleRequestTypeMapping)
        {
            // Check if the RoleRequestTypeMapping already exists
            var existingMapping = await _dbContext.Role_RequestTypeMappings
                .FirstOrDefaultAsync(r => r.SmartSortRoleId == roleRequestTypeMapping.SmartSortRoleId &&
                                          r.RequestTypeCityId == roleRequestTypeMapping.RequestTypeCityId);

            if (existingMapping != null)
            {
                throw new InvalidOperationException("RoleRequestTypeMapping with the same SmartSortRoleId and RequestTypeCityId already exists.");
            }

            await _dbContext.Role_RequestTypeMappings.AddAsync(roleRequestTypeMapping);
            await _dbContext.SaveChangesAsync();
            return roleRequestTypeMapping;
        }


        public async Task DeleteRoleRequestTypeMappingAsync(Role_RequestTypeMappings role_RequestTypeMappings)
        {
            _dbContext.Role_RequestTypeMappings.Remove(role_RequestTypeMappings);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<byte[]> ExportRoleRequestTypeMappingsToExcelAsync()
        {
            // Set the license context for EPPlus
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;  // Use LicenseContext.Commercial if this is for commercial use

            var RoleRequestType = await _dbContext.Role_RequestTypeMappings.ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("RequestTypeCity");

            // Adding header row
            worksheet.Cells[1, 1].Value = "SmartSortRoleId";
            worksheet.Cells[1, 2].Value = "RequestTypeCityId";
            worksheet.Cells[1, 3].Value = "CreatedDateTime";
            worksheet.Cells[1, 4].Value = "ModifiedDateTime";
           


            // Adding data rows
            int row = 2;
            foreach (var point in RoleRequestType)
            {
                worksheet.Cells[row, 1].Value = point.SmartSortRoleId;
                worksheet.Cells[row, 2].Value = point.RequestTypeCityId;
                //worksheet.Cells[row, 3].Value = point.CreatedDateTime;
                //worksheet.Cells[row, 4].Value = point.ModifiedDateTime;
                worksheet.Cells[row, 3].Value = point.CreatedDateTime.HasValue
                                                ? point.CreatedDateTime.Value.ToString("yyyy-MM-dd HH:mm:ss")
                                                : (object)"";

                worksheet.Cells[row, 4].Value = point.ModifiedDateTime.HasValue
                                                ? point.ModifiedDateTime.Value.ToString("yyyy-MM-dd HH:mm:ss")
                                                : (object)"";

                row++;
            }

            return package.GetAsByteArray();  // Return the byte array of the Excel file
        }

        public async Task<IEnumerable<Role_RequestTypeMappings>> GetRoleRequestTypeMappingsPaginationAsync(
            int pageNumber, 
            int pageSize, 
            string? searchTerm = null, 
            string? filterCriteria = null, 
            RoleRequestTypeMappingSortOption? sortOption = null)
        {
            var query = _dbContext.Role_RequestTypeMappings
                            .Include(sr => sr.SmartSort_Roles)
                            .Include(rt => rt.RequestTypeCity)
                            .Include(c => c.SmartSort_Roles.City)
                            .AsQueryable();

            if(!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(rr => 
                                    rr.SmartSortRoleId.ToString().Contains(searchTerm) ||
                                    rr.RequestTypeCityId.ToString().Contains(searchTerm) ||
                                    rr.SmartSort_Roles.ReqSubType.Contains(searchTerm) ||
                                    rr.RequestTypeCity.RequestType.Contains(searchTerm) ||
                                    rr.SmartSort_Roles.City.CityName.Contains(searchTerm));
            }

            if(!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(rr =>
                                    rr.SmartSortRoleId.ToString().Contains(filterCriteria) ||
                                    rr.RequestTypeCityId.ToString().Contains(filterCriteria) ||
                                    rr.SmartSort_Roles.ReqSubType.Contains(filterCriteria) ||
                                    rr.RequestTypeCity.RequestType.Contains(filterCriteria) ||
                                    rr.SmartSort_Roles.City.CityName.Contains(filterCriteria));
            }

            if(sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    RoleRequestTypeMappingSortOption.IdAscending => query.OrderBy(r => r.Id),
                    RoleRequestTypeMappingSortOption.IdDescending => query.OrderByDescending(r => r.Id),
                    RoleRequestTypeMappingSortOption.RoleNameAscending => query.OrderBy(r => r.SmartSort_Roles.ReqSubType),
                    RoleRequestTypeMappingSortOption.RoleNameDescending => query.OrderByDescending(r => r.SmartSort_Roles.ReqSubType),
                    RoleRequestTypeMappingSortOption.RequestTypeCityNameAscending => query.OrderBy(r => r.SmartSort_Roles.City.CityName),
                    RoleRequestTypeMappingSortOption.RequestTypeCityNameDescending => query.OrderByDescending(r => r.SmartSort_Roles.City.CityName),

                    _ => query
                };
            }
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToArrayAsync();
        }

        public async Task<Role_RequestTypeMappings?> GetRoleRequestTypeMappingByIdAsync(int Id)
        {
            return await _dbContext.Role_RequestTypeMappings
                .Include(s => s.SmartSort_Roles)
                .Include(r => r.RequestTypeCity)
                .Include(c => c.SmartSort_Roles.City)
                .FirstOrDefaultAsync(r => r.Id == Id);
        }

        public async Task<IEnumerable<Role_RequestTypeMappings>> GetRoleRequestTypeMappingsAsync()
        {
            return await _dbContext.Role_RequestTypeMappings
                .Include (s => s.SmartSort_Roles) 
                .Include(r => r.RequestTypeCity)
                .Include(c => c.SmartSort_Roles.City)
                .ToListAsync();
        }

        public async Task<int> GetTotalRoleRequestTypeMappingCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.Role_RequestTypeMappings
                            .Include(sr => sr.SmartSort_Roles)
                            .Include(rt => rt.RequestTypeCity)
                            .Include(c => c.SmartSort_Roles.City)
                            .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(rr =>
                                    rr.SmartSortRoleId.ToString().Contains(searchTerm) ||
                                    rr.RequestTypeCityId.ToString().Contains(searchTerm) ||
                                    rr.SmartSort_Roles.ReqSubType.Contains(searchTerm) ||
                                    rr.RequestTypeCity.RequestType.Contains(searchTerm) ||
                                    rr.SmartSort_Roles.City.CityName.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(rr =>
                                    rr.SmartSortRoleId.ToString().Contains(filterCriteria) ||
                                    rr.RequestTypeCityId.ToString().Contains(filterCriteria) ||
                                    rr.SmartSort_Roles.ReqSubType.Contains(filterCriteria) ||
                                    rr.RequestTypeCity.RequestType.Contains(filterCriteria) ||
                                    rr.SmartSort_Roles.City.CityName.Contains(filterCriteria));
            }

            return await query.CountAsync();
        }

        public async Task<object> ImportRoleRequestTypeMappingsFromExcelAsync(IFormFile file)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateRoleRequestTypeMappingAsync(Role_RequestTypeMappings roleRequestTypeMapping)
        {
            // Fetch the existing Role_RequestTypeMappings from the database using the provided ID
            var existingMapping = await _dbContext.Role_RequestTypeMappings
                .FirstOrDefaultAsync(r => r.Id == roleRequestTypeMapping.Id);

            // If no matching record is found, throw an exception
            if (existingMapping == null)
            {
                throw new KeyNotFoundException("Role_RequestTypeMappings not found");
            }

            // Check if the associated SmartSort_Roles exists
            var smartSortRole = await _dbContext.SmartSort_Roles
                .FirstOrDefaultAsync(r => r.Id == roleRequestTypeMapping.SmartSortRoleId);

            if (smartSortRole == null)
            {
                throw new KeyNotFoundException("SmartSort_Roles not found");
            }

            // Check if the associated RequestTypeCity exists
            var requestTypeCity = await _dbContext.RequestTypeCity
                .FirstOrDefaultAsync(c => c.Id == roleRequestTypeMapping.RequestTypeCityId);

            if (requestTypeCity == null)
            {
                throw new KeyNotFoundException("RequestTypeCity not found");
            }

            // Check if a different Role_RequestTypeMappings with the same SmartSortRoleId and RequestTypeCityId already exists (excluding current one)
            var duplicateMapping = await _dbContext.Role_RequestTypeMappings
                .FirstOrDefaultAsync(r => r.SmartSortRoleId == roleRequestTypeMapping.SmartSortRoleId &&
                                          r.RequestTypeCityId == roleRequestTypeMapping.RequestTypeCityId &&
                                          r.Id != roleRequestTypeMapping.Id);

            if (duplicateMapping != null)
            {
                throw new InvalidOperationException("A RoleRequestTypeMapping with the same SmartSortRoleId and RequestTypeCityId already exists.");
            }

            // Update the existing mapping
            existingMapping.SmartSortRoleId = roleRequestTypeMapping.SmartSortRoleId;
            existingMapping.RequestTypeCityId = roleRequestTypeMapping.RequestTypeCityId;
            existingMapping.SmartSort_Roles = smartSortRole;
            existingMapping.RequestTypeCity = requestTypeCity;

            _dbContext.Role_RequestTypeMappings.Update(existingMapping);
            await _dbContext.SaveChangesAsync();
        }


    }
}
