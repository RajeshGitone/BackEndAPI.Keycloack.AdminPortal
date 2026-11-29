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

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class StatusInfoRepository : IStatusInfoInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<StatusInfoRepository> _logger;

        // Injecting dependencies via constructor
        public StatusInfoRepository(ApplicationDBContext dbContext, ILogger<StatusInfoRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        // Get a StatusInfo by its StatusID
        public async Task<StatusInfo?> GetStatusInfoByIdAsync(long statusId)
        {
            return await _dbContext.StatusInfo
                .FirstOrDefaultAsync(s => s.StatusID == statusId);
        }

        // Get a paginated list of StatusInfos with optional filtering and sorting
        public async Task<IEnumerable<StatusInfo>> GetAllStatusInfoAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null, // Optional filter for StatusType
            StatusInfoSortOption? sortOption = null) // Enum for sorting
        {
            var query = _dbContext.StatusInfo.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(s =>
                                    s.Category.Contains(searchTerm) || 
                                    s.ChStatus.Contains(searchTerm) || 
                                    s.AR_ChStatus.Contains(searchTerm) ||
                                    s.CollStatus.Contains(searchTerm) ||
                                    s.AR_CollStatus.Contains(searchTerm) ||
                                    s.BuyStatus.Contains(searchTerm) ||
                                    s.AR_BuyStatus.Contains(searchTerm) ||
                                    s.StatusType.ToString().Contains(searchTerm) ||
                                    s.UserType.Contains(searchTerm));
            }

            // Apply filter for StatusType if provided
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(s =>
                                   s.Category.Contains(filterCriteria) ||
                                   s.ChStatus.Contains(filterCriteria) ||
                                   s.AR_ChStatus.Contains(filterCriteria) ||
                                   s.CollStatus.Contains(filterCriteria) ||
                                   s.AR_CollStatus.Contains(filterCriteria) ||
                                   s.BuyStatus.Contains(filterCriteria) ||
                                   s.AR_BuyStatus.Contains(filterCriteria) ||
                                   s.StatusType.ToString().Contains(filterCriteria) ||
                                   s.UserType.Contains(filterCriteria));
                //int? filterValue = int.TryParse(filterCriteria, out var statusType) ? statusType : null;
                //if (filterValue.HasValue)
                //{
                //    query = query.Where(s => s.StatusType == filterValue);
                //}
            }

            // Apply sorting based on StatusInfoSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    StatusInfoSortOption.StatusIDAscending => query.OrderBy(s => s.StatusID),
                    StatusInfoSortOption.StatusIDDescending => query.OrderByDescending(s => s.StatusID),
                    StatusInfoSortOption.CategoryAscending => query.OrderBy(s => s.Category),
                    StatusInfoSortOption.CategoryDescending => query.OrderByDescending(s => s.Category),
                    StatusInfoSortOption.ChStatusAscending => query.OrderBy(s => s.ChStatus),
                    StatusInfoSortOption.ChStatusDescending => query.OrderByDescending(s => s.ChStatus),
                    StatusInfoSortOption.AR_ChStatusAscending => query.OrderBy(s => s.AR_ChStatus),
                    StatusInfoSortOption.AR_ChStatusDescending => query.OrderByDescending(s => s.AR_ChStatus),
                    StatusInfoSortOption.CollStatusAscending => query.OrderBy(s => s.CollStatus),
                    StatusInfoSortOption.CollStatusDescending => query.OrderByDescending(s => s.CollStatus),
                    StatusInfoSortOption.AR_CollStatusAscending => query.OrderBy(s => s.AR_CollStatus),
                    StatusInfoSortOption.AR_CollStatusDescending => query.OrderByDescending(s => s.AR_CollStatus),
                    StatusInfoSortOption.BuyStatusAscending => query.OrderBy(s => s.BuyStatus),
                    StatusInfoSortOption.BuyStatusDescending => query.OrderByDescending(s => s.BuyStatus),
                    StatusInfoSortOption.AR_BuyStatusAscending => query.OrderBy(s => s.AR_BuyStatus),
                    StatusInfoSortOption.AR_BuyStatusDescending => query.OrderByDescending(s => s.AR_BuyStatus),
                    StatusInfoSortOption.StatusTypeAscending => query.OrderBy(s => s.StatusType),
                    StatusInfoSortOption.StatusTypeDescending => query.OrderByDescending(s => s.StatusType),
                    StatusInfoSortOption.UserTypeAscending => query.OrderBy(s => s.UserType),
                    StatusInfoSortOption.UserTypeDescending => query.OrderByDescending(s => s.UserType),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // Get all StatusInfo without pagination
        public async Task<IEnumerable<StatusInfo>> GetStatusInfoAsync()
        {
            return await _dbContext.StatusInfo.ToListAsync();
        }

        // Get the total number of StatusInfos for pagination
        public async Task<int> GetTotalStatusInfoCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.StatusInfo.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(s =>
                                    s.Category.Contains(searchTerm) ||
                                    s.ChStatus.Contains(searchTerm) ||
                                    s.AR_ChStatus.Contains(searchTerm) ||
                                    s.CollStatus.Contains(searchTerm) ||
                                    s.AR_CollStatus.Contains(searchTerm) ||
                                    s.BuyStatus.Contains(searchTerm) ||
                                    s.AR_BuyStatus.Contains(searchTerm) ||
                                    s.StatusType.ToString().Contains(searchTerm) ||
                                    s.UserType.Contains(searchTerm));
            }

            // Apply filter for StatusType if provided
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(s =>
                                   s.Category.Contains(filterCriteria) ||
                                   s.ChStatus.Contains(filterCriteria) ||
                                   s.AR_ChStatus.Contains(filterCriteria) ||
                                   s.CollStatus.Contains(filterCriteria) ||
                                   s.AR_CollStatus.Contains(filterCriteria) ||
                                   s.BuyStatus.Contains(filterCriteria) ||
                                   s.AR_BuyStatus.Contains(filterCriteria) ||
                                   s.StatusType.ToString().Contains(filterCriteria) ||
                                   s.UserType.Contains(filterCriteria));
                //int? filterValue = int.TryParse(filterCriteria, out var statusType) ? statusType : null;
                //if (filterValue.HasValue)
                //{
                //    query = query.Where(s => s.StatusType == filterValue);
                //}
            }

            return await query.CountAsync();
        }

        // Check if a StatusInfo with the given Category exists
        public async Task<bool> CheckStatusInfoExistsAsync(string? category)
        {
            if (string.IsNullOrEmpty(category))
            {
                return false;
            }

            return await _dbContext.StatusInfo
                .AnyAsync(s => s.Category == category);
        }

        // Create a new StatusInfo
        public async Task<StatusInfo> CreateStatusInfoAsync(StatusInfo statusInfo)
        {
            _dbContext.StatusInfo.Add(statusInfo);
            await _dbContext.SaveChangesAsync();
            return statusInfo;
        }

        // Update an existing StatusInfo
        public async Task UpdateStatusInfoAsync(StatusInfo statusInfo)
        {
            var existingStatusInfo = await _dbContext.StatusInfo.FindAsync(statusInfo.StatusID);
            if (existingStatusInfo == null)
            {
                throw new KeyNotFoundException("StatusInfo not found.");
            }

            existingStatusInfo.Category = statusInfo.Category;
            existingStatusInfo.ChStatus = statusInfo.ChStatus;
            existingStatusInfo.AR_ChStatus = statusInfo.AR_ChStatus;
            existingStatusInfo.CollStatus = statusInfo.CollStatus;
            existingStatusInfo.AR_CollStatus = statusInfo.AR_CollStatus;
            existingStatusInfo.BuyStatus = statusInfo.BuyStatus;
            existingStatusInfo.AR_BuyStatus = statusInfo.AR_BuyStatus;
            existingStatusInfo.StatusType = statusInfo.StatusType;
            existingStatusInfo.UserType = statusInfo.UserType;

            _dbContext.StatusInfo.Update(existingStatusInfo);
            await _dbContext.SaveChangesAsync();
        }

        // Delete a StatusInfo by its StatusID
        public async Task DeleteStatusInfoAsync(long statusId)
        {
            var statusInfo = await _dbContext.StatusInfo.FindAsync(statusId);
            if (statusInfo == null)
            {
                throw new KeyNotFoundException("StatusInfo not found.");
            }

            _dbContext.StatusInfo.Remove(statusInfo);
            await _dbContext.SaveChangesAsync();
        }

        // Import StatusInfos from an Excel file
        public async Task<object> ImportStatusInfoFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var statusInfos = new List<StatusInfo>();
            var existingStatusInfos = new List<StatusInfo>();
            var newStatusInfos = new List<StatusInfo>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var category = worksheet.Cells[row, 1].Text;
                var chStatus = worksheet.Cells[row, 2].Text;
                var arChStatus = worksheet.Cells[row, 3].Text;
                var collStatus = worksheet.Cells[row, 4].Text;
                var arCollStatus = worksheet.Cells[row, 5].Text;
                var buyStatus = worksheet.Cells[row, 6].Text;
                var arBuyStatus = worksheet.Cells[row, 7].Text;
                var statusType = worksheet.Cells[row, 8].Text;
                var userType = worksheet.Cells[row, 9].Text;

                var existingStatusInfo = await _dbContext.StatusInfo
                    .FirstOrDefaultAsync(s => s.Category == category);

                if (existingStatusInfo != null)
                {
                    existingStatusInfo.Category = category;
                    existingStatusInfo.ChStatus = chStatus;
                    existingStatusInfo.AR_ChStatus = arChStatus;
                    existingStatusInfo.CollStatus = collStatus;
                    existingStatusInfo.AR_CollStatus = arCollStatus;
                    existingStatusInfo.BuyStatus = buyStatus;
                    existingStatusInfo.AR_BuyStatus = arBuyStatus;
                    existingStatusInfo.StatusType = Convert.ToInt32(statusType);
                    existingStatusInfo.UserType = userType;

                    existingStatusInfos.Add(existingStatusInfo); // Track updated records
                }
                else
                {
                    var newStatusInfo = new StatusInfo
                    {
                        Category = category,
                        ChStatus = chStatus,
                        AR_ChStatus = arChStatus,
                        CollStatus = collStatus,
                        AR_CollStatus = arCollStatus,
                        BuyStatus = buyStatus,
                        AR_BuyStatus = arBuyStatus,
                        StatusType = Convert.ToInt32(statusType),
                        UserType = userType
                    };

                    statusInfos.Add(newStatusInfo);
                    newStatusInfos.Add(newStatusInfo); // Track new records
                }
            }

            // Add new StatusInfos to the database
            if (statusInfos.Any())
            {
                await _dbContext.StatusInfo.AddRangeAsync(statusInfos);
                await _dbContext.SaveChangesAsync();
            }

            // Save any updates to existing StatusInfos
            if (existingStatusInfos.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "StatusInfos imported successfully.",
                newRecords = newStatusInfos.Count,
                existingRecords = existingStatusInfos.Count,
                newCategoryNames = newStatusInfos.Select(s => s.Category).ToList(),
                existingCategoryNames = existingStatusInfos.Select(s => s.Category).ToList()
            };

            return response;
        }

        // Export StatusInfos to an Excel file
        public async Task<byte[]> ExportStatusInfoToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("StatusInfos");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "Category";
            worksheet.Cells[1, 2].Value = "ChStatus";
            worksheet.Cells[1, 3].Value = "AR_ChStatus";
            worksheet.Cells[1, 4].Value = "CollStatus";
            worksheet.Cells[1, 5].Value = "AR_CollStatus";
            worksheet.Cells[1, 6].Value = "BuyStatus";
            worksheet.Cells[1, 7].Value = "AR_BuyStatus";
            worksheet.Cells[1, 8].Value = "StatusType";
            worksheet.Cells[1, 9].Value = "UserType";

            // Retrieve the list of StatusInfos from the database
            var statusInfos = await _dbContext.StatusInfo.ToListAsync();

            // Write statusInfo data to the worksheet
            for (int i = 0; i < statusInfos.Count; i++)
            {
                var statusInfo = statusInfos[i];

                worksheet.Cells[i + 2, 1].Value = statusInfo.Category;
                worksheet.Cells[i + 2, 2].Value = statusInfo.ChStatus;
                worksheet.Cells[i + 2, 3].Value = statusInfo.AR_ChStatus;
                worksheet.Cells[i + 2, 4].Value = statusInfo.CollStatus;
                worksheet.Cells[i + 2, 5].Value = statusInfo.AR_CollStatus;
                worksheet.Cells[i + 2, 6].Value = statusInfo.BuyStatus;
                worksheet.Cells[i + 2, 7].Value = statusInfo.AR_BuyStatus;
                worksheet.Cells[i + 2, 8].Value = statusInfo.StatusType;
                worksheet.Cells[i + 2, 9].Value = statusInfo.UserType;
            }

            // Auto-adjust columns width
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return the file as a byte array
            return package.GetAsByteArray();
        }
    }
}
