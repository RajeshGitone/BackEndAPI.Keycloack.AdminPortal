using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class RecycleCollectionCentersRepository : IRecycleCollectionCenterInterface
    {
        private readonly ApplicationDBContext _dBContext;
        private readonly ILogger<RecycleCollectionCentersRepository> _logger;

        public RecycleCollectionCentersRepository(ApplicationDBContext dBContext, ILogger<RecycleCollectionCentersRepository> logger)
        {
            _dBContext = dBContext;
            _logger = logger;
        }

        public async Task<RecycleCollectionCenter?> GetRecycleCollectionCenterByIDAsync(long No)
        {
            return await _dBContext.RecycleCollectionCenters
                .FirstOrDefaultAsync(x => x.No == No); // Use 'No' for the primary key
        }

        public async Task<int> GetRecycleCollectionCentersCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dBContext.RecycleCollectionCenters.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(r => r.District.Contains(searchTerm) ||
                                          r.UserID.ToString().Contains(searchTerm) ||
                                          r.FullName.Contains(searchTerm) ||
                                          r.ReqType.Contains(searchTerm) ||
                                          r.ReqSubType.Contains(searchTerm) ||
                                          r.CityName.Contains(searchTerm) ||
                                          r.Country.Contains(searchTerm) ||
                                          r.Phone.Contains(searchTerm) ||
                                          r.Email.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(r => r.District.Contains(filterCriteria) ||
                                          r.UserID.ToString().Contains(filterCriteria) ||
                                          r.FullName.Contains(filterCriteria) ||
                                          r.ReqType.Contains(filterCriteria) ||
                                          r.ReqSubType.Contains(filterCriteria) ||
                                          r.CityName.Contains(filterCriteria) ||
                                          r.Country.Contains(filterCriteria) ||
                                          r.Phone.Contains(filterCriteria) ||
                                          r.Email.Contains(filterCriteria));
            }

            return await query.CountAsync();
        }

        public async Task<IEnumerable<RecycleCollectionCenter>> GetRecycleCollectionCentersPaginationAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            RecycleCollectionCenterSortOption? sortOption = null)
        {
            var query = _dBContext.RecycleCollectionCenters.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(r => r.District.Contains(searchTerm) ||
                                          r.UserID.ToString().Contains(searchTerm) ||
                                          r.FullName.Contains(searchTerm) ||
                                          r.ReqType.Contains(searchTerm) ||
                                          r.ReqSubType.Contains(searchTerm) ||
                                          r.CityName.Contains(searchTerm) ||
                                          r.Country.Contains(searchTerm) ||
                                          r.Phone.Contains(searchTerm) ||
                                          r.Email.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(r => r.District.Contains(filterCriteria) ||
                                          r.UserID.ToString().Contains(filterCriteria) ||
                                          r.FullName.Contains(filterCriteria) ||
                                          r.ReqType.Contains(filterCriteria) ||
                                          r.ReqSubType.Contains(filterCriteria) ||
                                          r.CityName.Contains(filterCriteria) ||
                                          r.Country.Contains(filterCriteria) ||
                                          r.Phone.Contains(filterCriteria) ||
                                          r.Email.Contains(filterCriteria));
            }

            if (sortOption.HasValue)
            {
                query = sortOption switch
                {
                    RecycleCollectionCenterSortOption.UserIdAsc => query.OrderBy(r => r.UserID),
                    RecycleCollectionCenterSortOption.UserIdDesc => query.OrderByDescending(r => r.UserID),
                    RecycleCollectionCenterSortOption.FullNameAsc => query.OrderBy(r => r.FullName),
                    RecycleCollectionCenterSortOption.FullNameDesc => query.OrderByDescending(r => r.FullName),
                    RecycleCollectionCenterSortOption.DistrictAsc => query.OrderBy(r => r.District),
                    RecycleCollectionCenterSortOption.DistrictDesc => query.OrderByDescending(r => r.District),
                    RecycleCollectionCenterSortOption.CityNameAsc => query.OrderBy(r => r.CityName),
                    RecycleCollectionCenterSortOption.CityNameDesc => query.OrderByDescending(r => r.CityName),
                    _ => query.OrderBy(r => r.UserID)
                };
            }

            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<byte[]> ExportRecycleCollectionCentersToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("RecycleCollectionCenters");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "UserID";
            worksheet.Cells[1, 2].Value = "Full Name";
            worksheet.Cells[1, 3].Value = "District";
            worksheet.Cells[1, 4].Value = "Address1";
            worksheet.Cells[1, 5].Value = "ReqType";
            worksheet.Cells[1, 6].Value = "ReqSubType";
            worksheet.Cells[1, 7].Value = "Email";
            worksheet.Cells[1, 8].Value = "Phone";
            worksheet.Cells[1, 9].Value = "CityName";
            worksheet.Cells[1, 10].Value = "Country";
            worksheet.Cells[1, 11].Value = "Photo1";
            worksheet.Cells[1, 12].Value = "Latitude";
            worksheet.Cells[1, 13].Value = "Longitude";

            // Retrieve the list of recycle collection centers from the database
            var recycleCollectionCenters = await _dBContext.RecycleCollectionCenters.ToListAsync();

            // Write recycle collection centers data to the worksheet
            for (int i = 0; i < recycleCollectionCenters.Count; i++)
            {
                var center = recycleCollectionCenters[i];

                worksheet.Cells[i + 2, 1].Value = center.UserID;
                worksheet.Cells[i + 2, 2].Value = center.FullName;
                worksheet.Cells[i + 2, 3].Value = center.District;
                worksheet.Cells[i + 2, 4].Value = center.Address1;
                worksheet.Cells[i + 2, 5].Value = center.ReqType;
                worksheet.Cells[i + 2, 6].Value = center.ReqSubType;
                worksheet.Cells[i + 2, 7].Value = center.Email;
                worksheet.Cells[i + 2, 8].Value = center.Phone;
                worksheet.Cells[i + 2, 9].Value = center.CityName;
                worksheet.Cells[i + 2, 10].Value = center.Country;
                worksheet.Cells[i + 2, 11].Value = center.Photo1; // File path or base64 encoded image data
                worksheet.Cells[i + 2, 12].Value = center.Latitude;
                worksheet.Cells[i + 2, 13].Value = center.Longitude;
            }

            // Auto-adjust columns width
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return the file as a byte array
            return package.GetAsByteArray();
        }
    }
}
