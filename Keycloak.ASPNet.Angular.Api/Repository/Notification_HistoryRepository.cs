using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class Notification_HistoryRepository : INotification_HistoryInterface
    {
        private readonly ApplicationDBContext _dBContext;
        private readonly ILogger<Notification_HistoryRepository> _logger;

        public Notification_HistoryRepository(ApplicationDBContext dBContext,ILogger<Notification_HistoryRepository> logger)
        {
            _dBContext = dBContext;
            _logger = logger;
        }
        public async Task<IEnumerable<Notification_History>> GetNotification_HistoriesAsync()
        {
            return await _dBContext.Notification_Histories
                .Include(u => u.User)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification_History>> GetNotification_HistoriesPaginationAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            Notification_HistorySortOption? sortOption = null //,
            //String? ReqSubType = null
            )
        {
            var query = _dBContext.Notification_Histories
                .Include(u => u.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(n =>
                    n.NTC_ID.ToString().Contains(searchTerm) ||  // Search by NTC_ID
                    n.UserId.ToString().Contains(searchTerm) ||  // Search by UserId
                    n.User.FullName.Contains(searchTerm) ||      // Search by User FullName
                    n.Description.Contains(searchTerm) ||       // Search by Description
                    n.AR_Description.Contains(searchTerm)||
                    n.User.ReqSubType.Contains(searchTerm)       // Search by ReqSubType
                );
            }

            // Apply filter criteria if filterCriteria is provided
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(nh =>
                    nh.NTC_ID.ToString().Contains(filterCriteria) ||  // Filter by NTC_ID
                    nh.UserId.ToString().Contains(filterCriteria) ||  // Filter by UserId
                    nh.User.FullName.Contains(filterCriteria) ||      // Filter by User FullName
                    nh.Description.Contains(filterCriteria) ||        // Filter by Description
                     nh.AR_Description.Contains(filterCriteria) ||
                    nh.User.ReqSubType.Contains(filterCriteria)       // Filter by ReqSubType
                );
            }

            // Apply sorting if sortOption is provided
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    Notification_HistorySortOption.NTC_IDAsc => query.OrderBy(x => x.NTC_ID),
                    Notification_HistorySortOption.NTC_IDDesc => query.OrderByDescending(x => x.NTC_ID),
                    Notification_HistorySortOption.UserIdAsc => query.OrderBy(x => x.UserId),
                    Notification_HistorySortOption.UserIdDesc => query.OrderByDescending(x => x.UserId),
                    Notification_HistorySortOption.FullNameAsc => query.OrderBy(x => x.User.FullName),  // Assuming sorting by FullName
                    Notification_HistorySortOption.FullNameDesc => query.OrderByDescending(x => x.User.FullName),
                    Notification_HistorySortOption.ReqSubTypeAsc => query.OrderBy(x => x.User.ReqSubType),
                    Notification_HistorySortOption.ReqSubTypeDesc => query.OrderByDescending(x => x.User.ReqSubType),
                    _ => query
                };
            }
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        //private IQueryable<Notification_HistoryDto> ApplySortOption(
        //    IQueryable<Notification_HistoryDto> query,
        //    string sortField, string sortOrder)
        //{
        //    sortOrder = sortOrder.ToLower();
        //    return sortField switch
        //    {
        //        "RequestorType" => sortOrder == "asc" ? query.OrderBy(r => r.ReqSubType) : query.OrderByDescending(r => r.ReqSubType),
        //        _ => query
        //    };
        //}

        public async Task<Notification_History?> GetNotification_HistoryByNotificatoinIdAsync(long id)
        {
            return await _dBContext.Notification_Histories
                 .Include(u => u.User)
                .FirstOrDefaultAsync(x => x.NTC_ID == id);
        }
        public async Task<Notification_History?> GetNotification_HistoryByUserIdAsync(int id)
        {
            return await _dBContext.Notification_Histories
                 .Include(u => u.User)
                .FirstOrDefaultAsync(x => x.UserId == id);
        }

        public async Task<int> GetNotification_HistoryCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dBContext.Notification_Histories.AsQueryable();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(n =>
                    n.NTC_ID.ToString().Contains(searchTerm) ||  // Search by NTC_ID
                    n.UserId.ToString().Contains(searchTerm) ||  // Search by UserId
                    n.User.FullName.Contains(searchTerm) ||      // Search by User FullName
                    n.Description.Contains(searchTerm) ||       // Search by Description
                    n.AR_Description.Contains(searchTerm) ||
                    n.User.ReqSubType.Contains(searchTerm)       // Search by ReqSubType
                );
            }

            // Apply filter criteria if filterCriteria is provided
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(nh =>
                    nh.NTC_ID.ToString().Contains(filterCriteria) ||  // Filter by NTC_ID
                    nh.UserId.ToString().Contains(filterCriteria) ||  // Filter by UserId
                    nh.User.FullName.Contains(filterCriteria) ||      // Filter by User FullName
                    nh.Description.Contains(filterCriteria) ||        // Filter by Description
                     nh.AR_Description.Contains(filterCriteria) ||
                    nh.User.ReqSubType.Contains(filterCriteria)       // Filter by ReqSubType
                );
            }
            return await query.CountAsync();
        }

        public async Task<byte[]> ExportNotification_HistoryToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Notification_History");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "Requestor ID";
            worksheet.Cells[1, 2].Value = "Requestor Name";
            worksheet.Cells[1, 3].Value = "Requestor Type";
            worksheet.Cells[1, 4].Value = "Request Date";
            worksheet.Cells[1, 5].Value = "Description";
            worksheet.Cells[1, 6].Value = "AR Description";
            worksheet.Cells[1, 7].Value = "ID";


            // Retrieve the list of categories from the database
            var notificationHistory = await _dBContext.Notification_Histories
                .Include(u => u.User)
                .ToListAsync();

            // Write category data to the worksheet
            for (int i = 0; i < notificationHistory.Count; i++)
            {
                var notificationHistory1 = notificationHistory[i];

                worksheet.Cells[i + 2, 1].Value = notificationHistory1.UserId;
                worksheet.Cells[i + 2, 2].Value = notificationHistory1.User.FullName;
                worksheet.Cells[i + 2, 3].Value = notificationHistory1.User.ReqSubType;
                worksheet.Cells[i + 2, 4].Value = notificationHistory1.ReqDate;
                worksheet.Cells[i + 2, 5].Value = notificationHistory1.Description;
                worksheet.Cells[i + 2, 6].Value = notificationHistory1.AR_Description;
                worksheet.Cells[i + 2, 7].Value = notificationHistory1.NTC_ID;

            }
            // Auto-adjust columns width
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return the file as a byte array
            return package.GetAsByteArray();
        }
    }
}
