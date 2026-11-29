using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class VehiclesRepository : IVehiclesInterface
    {
        private readonly ApplicationDBContext _dBContext;
        private readonly ILogger<VehiclesRepository> _logger;

        public VehiclesRepository(ApplicationDBContext dBContext, ILogger<VehiclesRepository> logger)
        {
            _dBContext = dBContext;
            _logger = logger;
        }
        public async Task<Vehicles?> GetVehiclesByIdAsync(int id)
        {
            return await _dBContext.Vehicles
                .Include(u => u.User)
                .Include(z => z.Zone)
                .FirstOrDefaultAsync(x => x.UserId == id);
        }

        public async Task<int> GetVehiclesCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dBContext.Vehicles
                .Include(u => u.User)
                .Include(z => z.Zone)
                .AsQueryable();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(v => v.VehNo.Contains(searchTerm) ||
                        v.VehID.ToString().Contains(searchTerm) ||
                        v.UserId.ToString().Contains(searchTerm) ||
                        v.User.FullName.ToString().Contains(searchTerm) ||
                        v.User.ReqSubType.Contains(searchTerm) ||
                        v.ZoneID.ToString().Contains(searchTerm) ||
                        v.Zone.ZoneName.Contains(searchTerm) ||
                        v.Mobile.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(v => v.VehNo.Contains(filterCriteria) ||
                        v.UserId.ToString().Contains(filterCriteria) ||
                        v.User.FullName.ToString().Contains(filterCriteria) ||
                         v.VehID.ToString().Contains(filterCriteria) ||
                        v.User.ReqSubType.Contains(filterCriteria) ||
                        v.ZoneID.ToString().Contains(filterCriteria) ||
                        v.Zone.ZoneName.Contains(filterCriteria) ||
                        v.Mobile.Contains(filterCriteria));
            }

            return await query.CountAsync();
        }

        public async Task<IEnumerable<Vehicles>> GetVehiclesPaginationAsync(
            int Page, 
            int PageSize, 
            string? searchTerm = null, 
            string? filterCriteria = null, 
            VehiclesSortOption? sortOption = null)
        {
            var query = _dBContext.Vehicles
                .Include(u => u.User)
                .Include(z => z.Zone)
                .AsQueryable();
            if(!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(v => v.VehNo.Contains(searchTerm) ||
                        v.UserId.ToString().Contains(searchTerm) ||
                          v.User.FullName.ToString().Contains(searchTerm) ||
                          v.VehID.ToString().Contains(searchTerm) ||
                        v.User.ReqSubType.Contains(searchTerm) ||
                        v.ZoneID.ToString().Contains(searchTerm) ||
                        v.Zone.ZoneName.Contains(searchTerm) ||
                        v.Mobile.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(v => v.VehNo.Contains(filterCriteria) ||
                        v.UserId.ToString().Contains(filterCriteria) ||
                         v.User.FullName.ToString().Contains(filterCriteria) ||
                          v.VehID.ToString().Contains(filterCriteria) ||
                        v.User.ReqSubType.Contains(filterCriteria) ||
                        v.ZoneID.ToString().Contains(filterCriteria) ||
                        v.Zone.ZoneName.Contains(filterCriteria) ||
                        v.Mobile.Contains(filterCriteria));
            }

            if(sortOption.HasValue)
            {
                query = sortOption switch
                {
                    VehiclesSortOption.VehIDAsc => query.OrderBy(v => v.VehID),
                    VehiclesSortOption.VehIDDesc => query.OrderByDescending(v => v.VehID),
                    VehiclesSortOption.VehNoAsc => query.OrderBy(v => v.VehNo),
                    VehiclesSortOption.VehNoDesc => query.OrderByDescending(v => v.VehNo),
                    VehiclesSortOption.UserIdAsc => query.OrderBy(v => v.UserId),
                    VehiclesSortOption.UserIdDesc => query.OrderByDescending(v => v.UserId),
                    VehiclesSortOption.ReqSubTypeAsc => query.OrderBy(v => v.User.ReqSubType),
                    VehiclesSortOption.ReqSubTypeDesc => query.OrderByDescending(v => v.User.ReqSubType),
                    VehiclesSortOption.ZoneIDAsc => query.OrderBy(v => v.ZoneID),
                    VehiclesSortOption.ZoneIDDesc => query.OrderByDescending(v => v.ZoneID),
                    VehiclesSortOption.ZonenameAsc => query.OrderBy(v => v.Zone.ZoneName),
                    VehiclesSortOption.ZonenameDesc => query.OrderByDescending(v => v.Zone.ZoneName),
                    VehiclesSortOption.MobileAsc => query.OrderBy(v => v.Mobile),
                    VehiclesSortOption.MobileDesc => query.OrderByDescending(v => v.Mobile),
                    _ => query.OrderBy(v => v.VehNo)
                };
            }

            return await query
                .Skip((Page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        public async Task<byte[]> ExportVehiclesToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Vehicles");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "UserId";
            worksheet.Cells[1, 2].Value = "Name";
            worksheet.Cells[1, 3].Value = "ZoneId";
            worksheet.Cells[1, 4].Value = "Zone Name";
            worksheet.Cells[1, 5].Value = "Vehicle Number";
            worksheet.Cells[1, 6].Value = "Collector Type";
            worksheet.Cells[1, 7].Value = "Mobile";


            // Retrieve the list of categories from the database
            var vehicles = await _dBContext.Vehicles
                .Include(u => u.User)
                .Include(z => z.Zone)
                .ToListAsync();

            // Write category data to the worksheet
            for (int i = 0; i < vehicles.Count; i++)
            {
                var vehicles1 = vehicles[i];

                worksheet.Cells[i + 2, 1].Value = vehicles1.UserId;
                worksheet.Cells[i + 2, 2].Value = vehicles1.User.FullName;
                worksheet.Cells[i + 2, 3].Value = vehicles1.ZoneID;
                worksheet.Cells[i + 2, 4].Value = vehicles1.Zone.ZoneName;
                worksheet.Cells[i + 2, 5].Value = vehicles1.VehNo;
                worksheet.Cells[i + 2, 6].Value = vehicles1.User.ReqSubType;
                worksheet.Cells[i + 2, 7].Value = vehicles1.Mobile;

            }
            // Auto-adjust columns width
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Return the file as a byte array
            return package.GetAsByteArray();
        }
    }
}
