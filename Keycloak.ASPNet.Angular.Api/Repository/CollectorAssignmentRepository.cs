using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class CollectorAssignmentRepository : ICollectorAssignmentInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<CollectorAssignmentRepository> _logger;

        public CollectorAssignmentRepository(ApplicationDBContext dBContext,ILogger<CollectorAssignmentRepository> logger)
        {
            _dbContext = dBContext;
            _logger = logger;
        }
        public async Task<byte[]> ExportCollectorAssignmentToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("CollectorAssignment");

            worksheet.Cells[1, 1, 1, 8].Merge = true;
            worksheet.Cells[1, 1].Value = "Collector Assignment";
            worksheet.Cells[1, 1].Style.Font.Size = 18;
            worksheet.Cells[1, 1].Style.Font.Name = "Arial";
            worksheet.Cells[1, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

            worksheet.Cells[2, 1].Value = "RequestID";
            worksheet.Cells[2, 2].Value = "ZoneID";
            worksheet.Cells[2, 3].Value = "Zone Name";
            worksheet.Cells[2, 4].Value = "Scheduled Date";
            worksheet.Cells[2, 5].Value = "Scheduled Time";
            worksheet.Cells[2, 6].Value = "Collector ID";
            worksheet.Cells[2, 7].Value = "Collector Name";
            worksheet.Cells[2, 8].Value = "Is Submitted?";

            worksheet.Cells[2, 1, 2, 8].Style.Font.Bold = true;
            worksheet.Cells[2, 1, 2, 8].Style.Font.Size = 10;
            worksheet.Cells[2, 1, 2, 8].Style.Font.Name = "Arial";

            var query = await _dbContext.CollectorAssignments.ToListAsync();

            for(int i = 0;i<query.Count;i++)
            {
               var collectorAssignment = query[i];

                worksheet.Cells[i + 3, 1].Value = collectorAssignment.ReqID;
                worksheet.Cells[i + 3, 2].Value = collectorAssignment.ZoneID;
                worksheet.Cells[i + 3, 3].Value = collectorAssignment.Zones?.ZoneName;
                worksheet.Cells[i + 3, 4].Value = collectorAssignment.Sch_Date;
                worksheet.Cells[i + 3, 5].Value = collectorAssignment.Sch_Time;
                worksheet.Cells[i + 3, 6].Value = collectorAssignment.CollectorID;
                worksheet.Cells[i + 3, 7].Value = collectorAssignment.Collector?.FullName;
                worksheet.Cells[i + 3, 8].Value = collectorAssignment.isSubmitted;

                worksheet.Cells[i + 3, 1, i + 3, 8].Style.Font.Size = 8;
                worksheet.Cells[i + 3, 1, i + 3, 8].Style.Font.Name = "Arial";
            }
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            return await package.GetAsByteArrayAsync();
        }

        public async Task<CollectorAssignment?> GetCollectorAssignmentByAgentIdAsync(long Id)
        {
            return await _dbContext.CollectorAssignments.FirstOrDefaultAsync(ca => ca.AssignID == Id);
        }

        public async Task<int?> GetCollectorAssignmentCountAsync(string? searchTerm, string? filterCriteria)
        {
            var query = _dbContext.CollectorAssignments.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(ca => ca.ReqID.ToString().Contains(searchTerm) ||
                                    ca.ZoneID.ToString().Contains(searchTerm) ||
                                    ca.Zones.ZoneName.Contains(searchTerm) ||
                                    ca.CollectorID.ToString().Contains(searchTerm) ||
                                    ca.Collector.FullName.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(ca => ca.ReqID.ToString().Contains(filterCriteria) ||
                                    ca.ZoneID.ToString().Contains(filterCriteria) ||
                                    ca.Zones.ZoneName.Contains(filterCriteria) ||
                                    ca.CollectorID.ToString().Contains(filterCriteria) ||
                                    ca.Collector.FullName.Contains(filterCriteria));
            }
            return query.Count();
        }

        public async Task<IEnumerable<CollectorAssignment?>> GetCollectorAssignmentPaginationAsync(
            int Page, 
            int PageSize, 
            string? searchTerm = null, 
            string? filterCriteria = null, 
            CollectorAssignmentSortOption? sortOption = null)
        {
            var query = _dbContext.CollectorAssignments
                 .Include(u => u.Collector)
                 .Include(z => z.Zones)
                 .AsQueryable();
            

            //if (!string.IsNullOrEmpty(searchTerm))
            //{
            //    long searchLong;
            //    query = query.Where(ca =>
            //        (long.TryParse(searchTerm, out searchLong) &&
            //        (ca.ReqID == searchLong ||
            //         ca.ZoneID == searchLong ||
            //         ca.CollectorID == searchLong)) ||
            //        ca.Zones.ZoneName.Contains(searchTerm) ||
            //        ca.Collector.FullName.Contains(searchTerm)
            //    );
            //}

            //if (!string.IsNullOrEmpty(filterCriteria))
            //{
            //    long filterLong;
            //    query = query.Where(ca =>
            //        (long.TryParse(filterCriteria, out filterLong) &&
            //        (ca.ReqID == filterLong ||
            //         ca.ZoneID == filterLong ||
            //         ca.CollectorID == filterLong)) ||
            //        ca.Zones.ZoneName.Contains(filterCriteria) ||
            //        ca.Collector.FullName.Contains(filterCriteria)
            //    );
            //}

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(ca => ca.ReqID.ToString().Contains(searchTerm) ||
                                    ca.ZoneID.ToString().Contains(searchTerm) ||
                                    ca.Zones.ZoneName.Contains(searchTerm) ||
                                    ca.CollectorID.ToString().Contains(searchTerm) ||
                                    ca.Collector.FullName.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(ca => ca.ReqID.ToString().Contains(filterCriteria) ||
                                    ca.ZoneID.ToString().Contains(filterCriteria) ||
                                    ca.Zones.ZoneName.Contains(filterCriteria) ||
                                    ca.CollectorID.ToString().Contains(filterCriteria) ||
                                    ca.Collector.FullName.Contains(filterCriteria));
            }

            if (sortOption != null)
            {
                query = sortOption.Value switch
                {
                    CollectorAssignmentSortOption.ReqIDAsc => query.OrderBy(ca => ca.ReqID),
                    CollectorAssignmentSortOption.ReqIDDesc => query.OrderByDescending(ca => ca.ReqID),
                    CollectorAssignmentSortOption.ZoneIDAsc => query.OrderBy(ca => ca.ZoneID),
                    CollectorAssignmentSortOption.ZoneIDDesc => query.OrderByDescending(ca => ca.ZoneID),
                    CollectorAssignmentSortOption.ZoneNameAsc => query.OrderBy(ca => ca.Zones.ZoneName),
                    CollectorAssignmentSortOption.ZoneNameDesc => query.OrderByDescending(ca => ca.Zones.ZoneName),
                    CollectorAssignmentSortOption.CollectorIDAsc => query.OrderBy(ca => ca.CollectorID),
                    CollectorAssignmentSortOption.CollectorIDDesc => query.OrderByDescending(ca => ca.CollectorID),
                    CollectorAssignmentSortOption.FullNameAsc => query.OrderBy(ca => ca.Collector.FullName),
                    CollectorAssignmentSortOption.FullNameDesc => query.OrderByDescending(ca => ca.Collector.FullName),
                };
            }

            return await query
                .Skip((Page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }
    }
}
