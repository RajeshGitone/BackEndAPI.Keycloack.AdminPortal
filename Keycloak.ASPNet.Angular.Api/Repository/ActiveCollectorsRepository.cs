using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class ActiveCollectorsRepository : IActiveCollectorsInterface
    {
        private readonly ApplicationDBContext _dBContext;
        private readonly ILogger<ActiveCollectorsRepository> _logger;

        public ActiveCollectorsRepository(ApplicationDBContext dBContext,ILogger<ActiveCollectorsRepository> logger)
        {
            _dBContext = dBContext;
            _logger = logger;
        }
        public async Task<byte[]> ExportActiveCollectorsToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Vehicles");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "Collector ID";
            worksheet.Cells[1, 2].Value = "Full Name";
            worksheet.Cells[1, 3].Value = "Email";
            worksheet.Cells[1, 4].Value = "Phone";
            worksheet.Cells[1, 5].Value = "City";
            worksheet.Cells[1, 6].Value = "Available Status";


            // Retrieve the list of categories from the database
            var activeCollectors = await _dBContext.ActiveCollectors
                .Where(x => x.ReqSubType == "Collector" || x.ReqSubType == "Corporate Collector")
                .ToListAsync();

            // Write category data to the worksheet
            for (int i = 0; i < activeCollectors.Count; i++)
            {
                var activeCollectors1 = activeCollectors[i];

                worksheet.Cells[i + 2, 1].Value = activeCollectors1.UserID;
                worksheet.Cells[i + 2, 2].Value = activeCollectors1.FullName;
                worksheet.Cells[i + 2, 3].Value = activeCollectors1.Email;
                worksheet.Cells[i + 2, 4].Value = activeCollectors1.Phone;
                worksheet.Cells[i + 2, 5].Value = activeCollectors1.CityName;
                worksheet.Cells[i + 2, 6].Value = activeCollectors1.AvailableStatus;

            }
            // Auto-adjust columns width
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return the file as a byte array
            return package.GetAsByteArray();
        }

        public async Task<ActiveCollectors?> GetActiveCollectorsByIdAsync(int id)
        {
            return await _dBContext.ActiveCollectors
                .FirstOrDefaultAsync(x => x.UserID == id && (x.ReqSubType == "Collector" || x.ReqSubType == "Corporate Collector"));
        }

        public async Task<int> GetActiveCollectorsCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dBContext.ActiveCollectors
                .Where(x => x.ReqSubType == "Collector" || x.ReqSubType == "Corporate Collector")
                .AsQueryable();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(ac => ac.UserID.ToString().Contains(searchTerm) ||
                        ac.FullName.Contains(searchTerm) ||
                        ac.Email.Contains(searchTerm) ||
                        ac.Phone.Contains(searchTerm) ||
                         ac.District.Contains(searchTerm) ||
                           ac.CityName.Contains(searchTerm) ||
                           ac.UserStatus.Contains(searchTerm) ||
                        ac.AvailableStatus.Contains(searchTerm));
            }
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(ac => ac.UserID.ToString().Contains(filterCriteria) ||
                        ac.FullName.Contains(filterCriteria) ||
                        ac.Email.Contains(filterCriteria) ||
                        ac.Phone.Contains(filterCriteria) ||
                         ac.District.Contains(filterCriteria) ||
                          ac.CityName.Contains(filterCriteria) ||
                           ac.UserStatus.Contains(filterCriteria) ||
                        ac.AvailableStatus.Contains(filterCriteria));
            }
            return await query.CountAsync();
        }

        public async Task<IEnumerable<ActiveCollectors?>> GetActiveCollectorsPaginationAsync(
            int Page, 
            int PageSize, 
            string? searchTerm = null, 
            string? filterCriteria = null, 
            ActiveCollectorsSortOption? sortOption = null)
        {
            var query = _dBContext.ActiveCollectors
                .Where(x => x.ReqSubType == "Collector" || x.ReqSubType == "Corporate Collector")
                .AsQueryable();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(ac => ac.UserID.ToString().Contains(searchTerm) ||
                        ac.FullName.Contains(searchTerm) ||
                        ac.Email.Contains(searchTerm) ||
                        ac.Phone.Contains(searchTerm) ||
                        ac.District.Contains(searchTerm) ||
                        ac.CityName.Contains(searchTerm) ||
                          ac.UserStatus.Contains(searchTerm) ||
                        ac.AvailableStatus.Contains(searchTerm));
            }
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(ac => ac.UserID.ToString().Contains(filterCriteria) ||
                        ac.FullName.Contains(filterCriteria) ||
                        ac.Email.Contains(filterCriteria) ||
                        ac.Phone.Contains(filterCriteria) ||
                         ac.District.Contains(filterCriteria) ||
                         ac.CityName.Contains(filterCriteria) ||
                           ac.UserStatus.Contains(filterCriteria) ||
                        ac.AvailableStatus.Contains(filterCriteria));
            }
            if (sortOption != null)
            {
                query = sortOption switch
                {
                    ActiveCollectorsSortOption.UserIDAsc => query.OrderBy(ac => ac.UserID),
                    ActiveCollectorsSortOption.UserIDDesc => query.OrderByDescending(ac => ac.UserID),
                    ActiveCollectorsSortOption.EmailAsc => query.OrderBy(ac => ac.Email),
                    ActiveCollectorsSortOption.EmailDesc => query.OrderByDescending(ac => ac.Email),
                    ActiveCollectorsSortOption.CityIDAsc => query.OrderBy(ac => ac.CityID),
                    ActiveCollectorsSortOption.CityIDDesc => query.OrderByDescending(ac => ac.CityID),
                    ActiveCollectorsSortOption.PhoneAsc => query.OrderBy(ac => ac.Phone),
                    ActiveCollectorsSortOption.PhoneDesc => query.OrderByDescending(ac => ac.Phone),
                    ActiveCollectorsSortOption.AvailableStatusAsc => query.OrderBy(ac => ac.AvailableStatus),
                    ActiveCollectorsSortOption.AvailableStatusDesc => query.OrderByDescending(ac => ac.AvailableStatus),
                    _ => query
                };
            }
            return await query
                .Skip((Page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }
    }
}
