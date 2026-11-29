using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class RatingRepository : IRatingInterface
    {
        private readonly ApplicationDBContext _dBContext;
        private readonly ILogger<RatingRepository> _logger;

        public RatingRepository(ApplicationDBContext dBContext, ILogger<RatingRepository> logger)
        {
            _dBContext = dBContext;
            _logger = logger;
        }
        public async Task<Rating> GetRatingByIdAsync(int id)
        {
            var rating = await _dBContext.Ratings.FirstOrDefaultAsync(r => r.RatingId == id);
            return rating;
        }

        public async Task<int> GetRatingCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dBContext.Ratings.AsQueryable();
            // Apply search filter for all fields
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(r =>
                    r.RatingId.ToString().Contains(searchTerm) || // Search by RatingId
                    (r.ReqId.HasValue && r.ReqId.ToString().Contains(searchTerm)) || // Search by ReqId
                    (r.CollectorId.HasValue && r.CollectorId.ToString().Contains(searchTerm)) || // Search by CollectorId
                    (r.RatingValue.HasValue && r.RatingValue.ToString().Contains(searchTerm)) || // Search by RatingValue
                   // (r.CreatedDate.HasValue && r.CreatedDate.ToString().Contains(searchTerm)) || // Search by CreatedDate
                    (r.CreatedBy.HasValue && r.CreatedBy.ToString().Contains(searchTerm)) || // Search by CreatedBy
                   // (r.UpdateDate.HasValue && r.UpdateDate.ToString().Contains(searchTerm)) || // Search by UpdateDate
                    (r.UpdatedBy.HasValue && r.UpdatedBy.ToString().Contains(searchTerm)) || // Search by UpdatedBy
                    r.RequestorName_Readonly.Contains(searchTerm) || // Search by RequestorName_Readonly
                    r.Reqseq_Readonly.Contains(searchTerm) || // Search by Reqseq_Readonly
                    r.CollectorName_Readonly.Contains(searchTerm) || // Search by CollectorName_Readonly
                    (r.UserID_Readonly.HasValue && r.UserID_Readonly.ToString().Contains(searchTerm)) || // Search by UserID_Readonly
                    (r.CityID_Readonly.HasValue && r.CityID_Readonly.ToString().Contains(searchTerm)) // Search by CityID_Readonly
                );
            }

            // Apply filter criteria (if any)
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(r =>
                    r.RatingId.ToString().Contains(filterCriteria) || // Filter by RatingId
                    (r.ReqId.HasValue && r.ReqId.ToString().Contains(filterCriteria)) || // Filter by ReqId
                    (r.CollectorId.HasValue && r.CollectorId.ToString().Contains(filterCriteria)) || // Filter by CollectorId
                    (r.RatingValue.HasValue && r.RatingValue.ToString().Contains(filterCriteria)) || // Filter by RatingValue
                    //(r.CreatedDate.HasValue && r.CreatedDate.ToString().Contains(filterCriteria)) || // Filter by CreatedDate
                    (r.CreatedBy.HasValue && r.CreatedBy.ToString().Contains(filterCriteria)) || // Filter by CreatedBy
                   // (r.UpdateDate.HasValue && r.UpdateDate.ToString().Contains(filterCriteria)) || // Filter by UpdateDate
                    (r.UpdatedBy.HasValue && r.UpdatedBy.ToString().Contains(filterCriteria)) || // Filter by UpdatedBy
                    r.RequestorName_Readonly.Contains(filterCriteria) || // Filter by RequestorName_Readonly
                    r.Reqseq_Readonly.Contains(filterCriteria) || // Filter by Reqseq_Readonly
                    r.CollectorName_Readonly.Contains(filterCriteria) || // Filter by CollectorName_Readonly
                    (r.UserID_Readonly.HasValue && r.UserID_Readonly.ToString().Contains(filterCriteria)) || // Filter by UserID_Readonly
                    (r.CityID_Readonly.HasValue && r.CityID_Readonly.ToString().Contains(filterCriteria)) // Filter by CityID_Readonly
                );
            }
            return await query.CountAsync();
        }

        public async Task<IEnumerable<Rating>> GetRatingPaginationAsync(
            int Page,
            int PageSize,
            string searchTerm = null,
            string filterCriteria = null,
            RatingSortOption? sortOption = null)
        {
            var query = _dBContext.Ratings.AsQueryable();

            if (query == null)
            {
                throw new ArgumentNullException(nameof(query));
            }

            // Apply search filter for all fields
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(r =>
                    r.RatingId.ToString().Contains(searchTerm) || // Search by RatingId
                    (r.ReqId.HasValue && r.ReqId.ToString().Contains(searchTerm)) || // Search by ReqId
                    (r.CollectorId.HasValue && r.CollectorId.ToString().Contains(searchTerm)) || // Search by CollectorId
                    (r.RatingValue.HasValue && r.RatingValue.ToString().Contains(searchTerm)) || // Search by RatingValue
                   // (r.CreatedDate.HasValue && r.CreatedDate.ToString().Contains(searchTerm)) || // Search by CreatedDate
                    (r.CreatedBy.HasValue && r.CreatedBy.ToString().Contains(searchTerm)) || // Search by CreatedBy
                   // (r.UpdateDate.HasValue && r.UpdateDate.ToString().Contains(searchTerm)) || // Search by UpdateDate
                    (r.UpdatedBy.HasValue && r.UpdatedBy.ToString().Contains(searchTerm)) || // Search by UpdatedBy
                    r.RequestorName_Readonly.Contains(searchTerm) || // Search by RequestorName_Readonly
                    r.Reqseq_Readonly.Contains(searchTerm) || // Search by Reqseq_Readonly
                    r.CollectorName_Readonly.Contains(searchTerm) || // Search by CollectorName_Readonly
                    (r.UserID_Readonly.HasValue && r.UserID_Readonly.ToString().Contains(searchTerm)) || // Search by UserID_Readonly
                    (r.CityID_Readonly.HasValue && r.CityID_Readonly.ToString().Contains(searchTerm)) // Search by CityID_Readonly
                );
            }

            // Apply filter criteria (if any)
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(r =>
                    r.RatingId.ToString().Contains(filterCriteria) || // Filter by RatingId
                    (r.ReqId.HasValue && r.ReqId.ToString().Contains(filterCriteria)) || // Filter by ReqId
                    (r.CollectorId.HasValue && r.CollectorId.ToString().Contains(filterCriteria)) || // Filter by CollectorId
                    (r.RatingValue.HasValue && r.RatingValue.ToString().Contains(filterCriteria)) || // Filter by RatingValue
                   // (r.CreatedDate.HasValue && r.CreatedDate.ToString().Contains(filterCriteria)) || // Filter by CreatedDate
                    (r.CreatedBy.HasValue && r.CreatedBy.ToString().Contains(filterCriteria)) || // Filter by CreatedBy
                   // (r.UpdateDate.HasValue && r.UpdateDate.ToString().Contains(filterCriteria)) || // Filter by UpdateDate
                    (r.UpdatedBy.HasValue && r.UpdatedBy.ToString().Contains(filterCriteria)) || // Filter by UpdatedBy
                    r.RequestorName_Readonly.Contains(filterCriteria) || // Filter by RequestorName_Readonly
                    r.Reqseq_Readonly.Contains(filterCriteria) || // Filter by Reqseq_Readonly
                    r.CollectorName_Readonly.Contains(filterCriteria) || // Filter by CollectorName_Readonly
                    (r.UserID_Readonly.HasValue && r.UserID_Readonly.ToString().Contains(filterCriteria)) || // Filter by UserID_Readonly
                    (r.CityID_Readonly.HasValue && r.CityID_Readonly.ToString().Contains(filterCriteria)) // Filter by CityID_Readonly
                );
            }

            // Apply sorting if provided
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    RatingSortOption.RatingIdAsc => query.OrderBy(r => r.RatingId),
                    RatingSortOption.RatingIdDesc => query.OrderByDescending(r => r.RatingId),
                    RatingSortOption.ReqIdAsc => query.OrderBy(r => r.ReqId),
                    RatingSortOption.ReqIdDesc => query.OrderByDescending(r => r.ReqId),
                    RatingSortOption.CollectorIdAsc => query.OrderBy(r => r.CollectorId),
                    RatingSortOption.CollectorIdDesc => query.OrderByDescending(r => r.CollectorId),
                    _ => query
                };
            }
            return await query
                .Skip((Page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        public async Task<byte[]> ExportRatingToExcelAsync()
        {
            // Set the license context for EPPlus
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;  // Use LicenseContext.Commercial if this is for commercial use

            var BrandList = await _dBContext.Ratings.ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("BrandList");

            // Adding header row
            worksheet.Cells[1, 1].Value = "ReqId";
            worksheet.Cells[1, 2].Value = "CollectorId";
            worksheet.Cells[1, 3].Value = "RatingValue";
            worksheet.Cells[1, 4].Value = "CreatedDate";
            worksheet.Cells[1, 5].Value = "CreatedBy";
            worksheet.Cells[1, 6].Value = "UpdateDate";
            worksheet.Cells[1, 7].Value = "UpdatedBy";
            worksheet.Cells[1, 8].Value = "RequestorName_Readonly";
            worksheet.Cells[1, 9].Value = "Reqseq_Readonly";
            worksheet.Cells[1, 10].Value = "CollectorName_Readonly";
            worksheet.Cells[1, 11].Value = "UserID_Readonly";
            worksheet.Cells[1, 12].Value = "CityID_Readonly";



            // Adding data rows
            //int row = 2;
            //foreach (var point in RoleRequestType)
            for (int i = 0; i < BrandList.Count; i++)
            {
                var point = BrandList[i];

                worksheet.Cells[i + 2, 1].Value = point.ReqId;
                worksheet.Cells[i + 2, 2].Value = point.CollectorId;
                worksheet.Cells[i + 2, 3].Value = point.RatingValue;
                worksheet.Cells[i + 2, 4].Value = point.CreatedDate;
                worksheet.Cells[i + 2, 5].Value = point.CreatedBy;
                worksheet.Cells[i + 2, 6].Value = point.UpdateDate;
                worksheet.Cells[i + 2, 7].Value = point.UpdatedBy;
                worksheet.Cells[i + 2, 8].Value = point.RequestorName_Readonly;
                worksheet.Cells[i + 2, 9].Value = point.Reqseq_Readonly;
                worksheet.Cells[i + 2, 10].Value = point.CollectorName_Readonly;
                worksheet.Cells[i + 2, 11].Value = point.UserID_Readonly;
                worksheet.Cells[i + 2, 12].Value = point.CityID_Readonly;

                // row++;
            }

            return package.GetAsByteArray();  // Return the byte array of the Excel file
        }
    }
}
