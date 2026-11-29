using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class BusinessHourLogsRepository : IBusinessHourLogsInterface
    {
        private readonly ApplicationDBContext _dBContext;
        private readonly ILogger<BusinessHourLogsRepository> _logger;

        public BusinessHourLogsRepository(ApplicationDBContext dBContext, ILogger<BusinessHourLogsRepository> logger)
        {
            _dBContext = dBContext;
            _logger = logger;
        }
        public async Task<byte[]> ExportBusinessHourLogsToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Vehicles");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "Name";
            worksheet.Cells[1, 2].Value = "Day Of Week";
            worksheet.Cells[1, 3].Value = "Action";
            worksheet.Cells[1, 4].Value = "Start Time (Old Value)";
            worksheet.Cells[1, 5].Value = "Start Time (New Value)";
            worksheet.Cells[1, 6].Value = "End Time (Old Value)";
            worksheet.Cells[1, 7].Value = "End Time (New Value)";
            worksheet.Cells[1, 8].Value = "Is Working Day (Old Value)";
            worksheet.Cells[1, 9].Value = "Is Working Day (New Value)";
            worksheet.Cells[1, 10].Value = "Created Date Time";


            // Retrieve the list of categories from the database
            var businessHourLogs = await _dBContext.BusinessHourLogs.ToListAsync();

            // Write category data to the worksheet
            for (int i = 0; i < businessHourLogs.Count; i++)
            {
                var businessHourLogs1 = businessHourLogs[i];

                worksheet.Cells[i + 2, 1].Value = businessHourLogs1.ReqSubType_Readonly;
                worksheet.Cells[i + 2, 2].Value = businessHourLogs1.DayOfWeek;
                worksheet.Cells[i + 2, 3].Value = businessHourLogs1.Action;
                worksheet.Cells[i + 2, 4].Value = businessHourLogs1.StartTime_OldVal;
                worksheet.Cells[i + 2, 5].Value = businessHourLogs1.StartTime_NewVal;
                worksheet.Cells[i + 2, 6].Value = businessHourLogs1.EndTime_OldVal;
                worksheet.Cells[i + 2, 7].Value = businessHourLogs1.EndTime_NewVal;
                worksheet.Cells[i + 2, 8].Value = businessHourLogs1.IsWorkingDay_OldVal;
                worksheet.Cells[i + 2, 9].Value = businessHourLogs1.IsWorkingDay_NewVal;
                worksheet.Cells[i + 2, 10].Value = businessHourLogs1.CreatedDateTime;

            }
            // Auto-adjust columns width
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return the file as a byte array
            return package.GetAsByteArray();
        }

        public async Task<int> GetBusinessHourLogssCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dBContext.BusinessHourLogs.AsQueryable();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(b => b.ReqSubType_Readonly.Contains(searchTerm) ||
                                    b.DayOfWeek.Contains(searchTerm) ||
                                    b.Action.Contains(searchTerm));
            }
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(b => b.ReqSubType_Readonly.Contains(searchTerm) ||
                                    b.DayOfWeek.Contains(searchTerm) ||
                                    b.Action.Contains(searchTerm));
            }
            return await query.CountAsync();
        }

        public async Task<BusinessHourLogs> GetBusinessHourLogsByIdAsync(int id)
        {
            return await _dBContext.BusinessHourLogs.FirstOrDefaultAsync(b => b.UserID == id);
        }

        public async Task<IEnumerable<BusinessHourLogs>> GetBusinessHourLogsPaginationAsync(
            int Page, 
            int PageSize, 
            string? searchTerm = null, 
            string? filterCriteria = null, 
            BusinessHourLogsSortOption? sortOption = null)
        {
            var query  = _dBContext.BusinessHourLogs.AsQueryable();
            if(!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(b => b.ReqSubType_Readonly.Contains(searchTerm) ||
                                    b.DayOfWeek.Contains(searchTerm) ||
                                    b.Action.Contains(searchTerm));
            }
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(b => b.ReqSubType_Readonly.Contains(searchTerm) ||
                                    b.DayOfWeek.Contains(searchTerm) ||
                                    b.Action.Contains(searchTerm));
            }
            if (sortOption != null)
            {
                query = sortOption switch
                {
                    BusinessHourLogsSortOption.DayOfWeekAsc => query.OrderBy(b => b.DayOfWeek),
                    BusinessHourLogsSortOption.DayOfWeekDesc => query.OrderByDescending(b => b.DayOfWeek),
                    _ => query
                };
            }
            return await query
                .Skip((Page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<BusinessHourLogs>> GetAllBusinessHourLogsByIdAsync(int id)
        {
            return await _dBContext.BusinessHourLogs.Where(b => b.UserID == id).ToListAsync();
        }
    }
}
