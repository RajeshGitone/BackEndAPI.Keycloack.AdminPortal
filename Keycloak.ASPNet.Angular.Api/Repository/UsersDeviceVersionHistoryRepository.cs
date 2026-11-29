using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class UsersDeviceVersionHistoryRepository : IUsersDeviceVersionHistoryInterface
    {
        private readonly ApplicationDBContext _dBContext;
        private readonly ILogger<UsersDeviceVersionHistoryRepository> _logger;

        public UsersDeviceVersionHistoryRepository(ApplicationDBContext dBContext,ILogger<UsersDeviceVersionHistoryRepository> logger)
        {
            _dBContext = dBContext;
            _logger = logger;
        }
        public async Task<IEnumerable<UsersDeviceVersionHistory>> GetUsersDeviceVersionHistory(string device)
        {
            return await _dBContext.UsersDeviceVersionHistories.Where(x => x.device == device).ToListAsync();
        }
        public async Task<UsersDeviceVersionHistory?> GetUsersDeviceVersionHistoryByVersion(string appversion)
        {
            return await _dBContext.UsersDeviceVersionHistories.FirstOrDefaultAsync(x => x.appversion == appversion);
        }
        public async Task<IEnumerable<Users?>> GetAllUsersDeviceVersionHistoryById(string appversion)
        {

            return await _dBContext.Users.Where(x => x.AppVersion == appversion).ToListAsync();
        }

        public async Task<byte[]> Export_Android_VersionHistoryToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Vehicles");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "App Version";
            worksheet.Cells[1, 2].Value = "Device";
            worksheet.Cells[1, 3].Value = "No Of Users";


            // Retrieve the list of categories from the database
            var versionHistories = await _dBContext.UsersDeviceVersionHistories
                .Where(x => x.device == "Android")
                .ToListAsync();

            // Write category data to the worksheet
            for (int i = 0; i < versionHistories.Count; i++)
            {
                var versionHistories1 = versionHistories[i];

                worksheet.Cells[i + 2, 1].Value = versionHistories1.appversion;
                worksheet.Cells[i + 2, 2].Value = versionHistories1.device;
                worksheet.Cells[i + 2, 3].Value = versionHistories1.No_Of_Users;

            }
            // Auto-adjust columns width
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return the file as a byte array
            return package.GetAsByteArray();
        }

        public async Task<byte[]> Export_IOS_VersionHistoryToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Vehicles");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "App Version";
            worksheet.Cells[1, 2].Value = "Device";
            worksheet.Cells[1, 3].Value = "No Of Users";


            // Retrieve the list of categories from the database
            var versionHistories = await _dBContext.UsersDeviceVersionHistories
                .Where(x => x.device == "iOS")
                .ToListAsync();

            // Write category data to the worksheet
            for (int i = 0; i < versionHistories.Count; i++)
            {
                var versionHistories1 = versionHistories[i];

                worksheet.Cells[i + 2, 1].Value = versionHistories1.appversion;
                worksheet.Cells[i + 2, 2].Value = versionHistories1.device;
                worksheet.Cells[i + 2, 3].Value = versionHistories1.No_Of_Users;

            }
            // Auto-adjust columns width
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return the file as a byte array
            return package.GetAsByteArray();
        }

        public async Task<byte[]> Export_NotYetUpdated_VersionHistoryToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Vehicles");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "App Version";
            worksheet.Cells[1, 2].Value = "Device";
            worksheet.Cells[1, 3].Value = "No Of Users";


            // Retrieve the list of categories from the database
            var versionHistories = await _dBContext.UsersDeviceVersionHistories
                .Where(x => x.device == "Not Yet Updated")
                .ToListAsync();

            // Write category data to the worksheet
            for (int i = 0; i < versionHistories.Count; i++)
            {
                var versionHistories1 = versionHistories[i];

                worksheet.Cells[i + 2, 1].Value = versionHistories1.appversion;
                worksheet.Cells[i + 2, 2].Value = versionHistories1.device;
                worksheet.Cells[i + 2, 3].Value = versionHistories1.No_Of_Users;

            }
            // Auto-adjust columns width
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return the file as a byte array
            return package.GetAsByteArray();
        }

        public async Task<IEnumerable<UsersDeviceVersionHistory>> GetUsersDeviceVersionHistoryPagination(
            int Page, 
            int PageSize, string? searchTerm = null, 
            string? filterCriteria = null, 
            DeviceVersionHistorySortOption? sortOption = null)
        {
            var query = _dBContext.UsersDeviceVersionHistories.AsQueryable();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(x => x.appversion.Contains(searchTerm) ||
                                    x.device.Contains(searchTerm));
            }
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(x => x.appversion.Contains(filterCriteria) || 
                                    x.device == filterCriteria);
            }
            if (sortOption != null)
            {
                query = sortOption switch
                {
                    DeviceVersionHistorySortOption.AppVersionAsc => query.OrderBy(x => x.appversion),
                    DeviceVersionHistorySortOption.AppVersionDesc => query.OrderByDescending(x => x.appversion),
                    DeviceVersionHistorySortOption.DeviceAsc => query.OrderBy(x => x.device),
                    DeviceVersionHistorySortOption.DeviceDesc => query.OrderByDescending(x => x.device),
                    _ => query
                };
            }
            return await query
                .Skip((Page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        public async Task<int> GetUsersDeviceVersionCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dBContext.UsersDeviceVersionHistories.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(x =>
                    x.appversion.Contains(searchTerm) ||
                    x.device.Contains(searchTerm)
                );
            }

            // Apply filter criteria
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(x =>
                    x.appversion.Contains(filterCriteria) ||
                    x.device == filterCriteria
                );
            }

            // Return the count of the filtered records
            return await query.CountAsync();
        }

    }
}
