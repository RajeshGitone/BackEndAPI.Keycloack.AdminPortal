using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class TrackRequestsRepository : ITrackRequestsInterface
    {
        private readonly ApplicationDBContext _dBContext;
        private readonly ILogger<TrackRequestsRepository> _logger;

        public TrackRequestsRepository(ApplicationDBContext dBContext,ILogger<TrackRequestsRepository> logger)
        {
            _dBContext = dBContext;
            _logger = logger;
        }

        public async Task<byte[]> ExportTrackRequestsToExcelAsync()
        {
            // Set the license context for EPPlus
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;  // Use LicenseContext.Commercial if this is for commercial use

            var TrackRequests = await _dBContext.TrackRequests.ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("TrackRequests");

            // Adding header row
            worksheet.Cells[1, 1].Value = "RequestID";
            worksheet.Cells[1, 2].Value = "StatusID";
            worksheet.Cells[1, 3].Value = "ChStatus";
            worksheet.Cells[1, 4].Value = "ChangedDateTime";



            // Adding data rows
            //int row = 2;
            //foreach (var point in RoleRequestType)
            for (int i = 0; i < TrackRequests.Count; i++)
            {
                var point = TrackRequests[i];

                worksheet.Cells[i + 2, 1].Value = point.RequestId;
                worksheet.Cells[i + 2, 2].Value = point.StatusId;
                worksheet.Cells[i + 2, 3].Value = point.statusInfo.ChStatus;
                worksheet.Cells[i + 2, 4].Value = point.ChangedDateTime;

                //row++;
            }

            return package.GetAsByteArray();  // Return the byte array of the Excel file
        }

        public async Task<int> GetTrackRequestsCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dBContext.TrackRequests.AsQueryable();
            // Apply search filter for all fields
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(tr =>
                    (tr.RequestId.HasValue && tr.RequestId.ToString().Contains(searchTerm)) || // Search by RequestId
                    (tr.StatusId.HasValue && tr.StatusId.ToString().Contains(searchTerm)) || // Search by StatusId
                    tr.statusInfo.ChStatus.Contains(searchTerm) || // Search by ChStatus
                    (tr.ChangedDateTime.HasValue && tr.ChangedDateTime.ToString().Contains(searchTerm)) // Search by ChangedDateTime
                );
            }

            // Apply filter criteria (if any)
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(tr =>
                    (tr.RequestId.HasValue && tr.RequestId.ToString().Contains(filterCriteria)) || // Filter by RequestId
                    (tr.StatusId.HasValue && tr.StatusId.ToString().Contains(filterCriteria)) || // Filter by StatusId
                    tr.statusInfo.ChStatus.Contains(filterCriteria) || // Filter by ChStatus
                    (tr.ChangedDateTime.HasValue && tr.ChangedDateTime.ToString().Contains(filterCriteria)) // Filter by ChangedDateTime
                );
            }
            return await query.CountAsync();
        }

        public async Task<IEnumerable<TrackRequests>> GetTrackRequestsPaginationAsync(
       int Page,
       int PageSize,
       string? searchTerm = null,
       string? filterCriteria = null,
       string? sortField = null,
       TrackRequestsSortOption? sortOption = null)
        {
            var query = _dBContext.TrackRequests
                .Include(tr => tr.statusInfo)
                .AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(tr =>
                    (tr.RequestId.HasValue && tr.RequestId.ToString().Contains(searchTerm)) || // Search by RequestId
                    (tr.StatusId.HasValue && tr.StatusId.ToString().Contains(searchTerm)) || // Search by StatusId
                    tr.statusInfo.ChStatus.Contains(searchTerm) || // Search by ChStatus
                    (tr.ChangedDateTime.HasValue && tr.ChangedDateTime.ToString().Contains(searchTerm)) // Search by ChangedDateTime
                );
            }

            // Apply filter criteria if filterCriteria is provided
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(tr =>
                    (tr.RequestId.HasValue && tr.RequestId.ToString().Contains(filterCriteria)) || // Filter by RequestId
                    (tr.StatusId.HasValue && tr.StatusId.ToString().Contains(filterCriteria)) || // Filter by StatusId
                    tr.statusInfo.ChStatus.Contains(filterCriteria) || // Filter by ChStatus
                    (tr.ChangedDateTime.HasValue && tr.ChangedDateTime.ToString().Contains(filterCriteria)) // Filter by ChangedDateTime
                );
            }

            // Apply sorting if provided
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    TrackRequestsSortOption.RequestIdAsc => query.OrderBy(tr => tr.RequestId),
                    TrackRequestsSortOption.RequestIdDesc => query.OrderByDescending(tr => tr.RequestId),
                    TrackRequestsSortOption.StatusIdAsc => query.OrderBy(tr => tr.StatusId),
                    TrackRequestsSortOption.StatusIdDesc => query.OrderByDescending(tr => tr.StatusId),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((Page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }
    }
}
