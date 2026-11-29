using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class RecycleCollectorsRepository : IRecycleCollectorInterface
    {
        private readonly ApplicationDBContext _dBContext;
        private readonly ILogger<RecycleCollectorsRepository> _logger;

        public RecycleCollectorsRepository(ApplicationDBContext dBContext, ILogger<RecycleCollectorsRepository> logger)
        {
            _dBContext = dBContext;
            _logger = logger;
        }

        public async Task<RecycleCollector?> GetRecycleCollectorByIDAsync(long No) // Correct method name here
        {
            return await _dBContext.RecycleCollectors
                .FirstOrDefaultAsync(x => x.No == No); // Use 'No' instead of 'id'
        }

        public async Task<int> GetRecycleCollectorsCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dBContext.RecycleCollectors.AsQueryable();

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

        public async Task<IEnumerable<RecycleCollector>> GetRecycleCollectorsPaginationAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            RecycleCollectorSortOption? sortOption = null)
        {
            var query = _dBContext.RecycleCollectors.AsQueryable();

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
                    RecycleCollectorSortOption.UserIdAsc => query.OrderBy(r => r.UserID),
                    RecycleCollectorSortOption.UserIdDesc => query.OrderByDescending(r => r.UserID),
                    RecycleCollectorSortOption.FullNameAsc => query.OrderBy(r => r.FullName),
                    RecycleCollectorSortOption.FullNameDesc => query.OrderByDescending(r => r.FullName),
                    RecycleCollectorSortOption.DistrictAsc => query.OrderBy(r => r.District),
                    RecycleCollectorSortOption.DistrictDesc => query.OrderByDescending(r => r.District),
                    RecycleCollectorSortOption.CityNameAsc => query.OrderBy(r => r.CityName),
                    RecycleCollectorSortOption.CityNameDesc => query.OrderByDescending(r => r.CityName),
                    _ => query.OrderBy(r => r.UserID)
                };
            }

            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<byte[]> ExportRecycleCollectorsToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("RecycleCollectors");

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

            // Retrieve the list of recycle collectors from the database
            var recycleCollectors = await _dBContext.RecycleCollectors.ToListAsync();

            // Write recycle collectors data to the worksheet
            for (int i = 0; i < recycleCollectors.Count; i++)
            {
                var collector = recycleCollectors[i];

                worksheet.Cells[i + 2, 1].Value = collector.UserID;
                worksheet.Cells[i + 2, 2].Value = collector.FullName;
                worksheet.Cells[i + 2, 3].Value = collector.District;
                worksheet.Cells[i + 2, 4].Value = collector.Address1;
                worksheet.Cells[i + 2, 5].Value = collector.ReqType;
                worksheet.Cells[i + 2, 6].Value = collector.ReqSubType;
                worksheet.Cells[i + 2, 7].Value = collector.Email;
                worksheet.Cells[i + 2, 8].Value = collector.Phone;
                worksheet.Cells[i + 2, 9].Value = collector.CityName;
                worksheet.Cells[i + 2, 10].Value = collector.Country;
                worksheet.Cells[i + 2, 11].Value = collector.Photo1; // File path or base64 encoded image data
                worksheet.Cells[i + 2, 12].Value = collector.Latitude;
                worksheet.Cells[i + 2, 13].Value = collector.Longitude;
            }

            // Auto-adjust columns width
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return the file as a byte array
            return package.GetAsByteArray();
        }
    }
}
