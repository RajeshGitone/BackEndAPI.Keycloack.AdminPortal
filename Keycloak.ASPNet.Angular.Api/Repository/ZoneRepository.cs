using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using System.Linq;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class ZoneRepository : IZoneInterfaces
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<ZoneRepository> _logger; // Logger for debugging

        // Injecting dependencies via constructor
        public ZoneRepository(ApplicationDBContext dbContext, ILogger<ZoneRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        // Get a Zone by its ID
        public async Task<Zones?> GetZoneByIdAsync(int zoneId)
        {
            return await _dbContext.Zones
                .Include(z => z.City) // Include related City if necessary
                .FirstOrDefaultAsync(z => z.ZoneId == zoneId);
        }



        // Get a paginated list of zones with optional filtering and sorting
        public async Task<IEnumerable<Zones>> GetAllZonesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null, // Optional filter for city
            ZoneSortOption? sortOption = null) // Enum for sorting zones
        {
            var query = _dbContext.Zones
                .Include(z => z.City)
                .AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(z =>
                    z.ZoneName != null && z.ZoneName.Contains(searchTerm) ||
                    z.City != null && z.City.CityName != null && z.City.CityName.Contains(searchTerm) ||
                    z.IsActive != null && z.IsActive.ToString().Contains(searchTerm)); // Search by ZoneName
            }

            // Apply city filter if filterByCity is provided
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(z =>
                    z.ZoneName != null && z.ZoneName.Contains(filterCriteria) ||
                    z.City != null && z.City.CityName != null && z.City.CityName.Contains(filterCriteria) ||
                    z.IsActive != null && z.IsActive.ToString().Contains(filterCriteria)); // Filter by CityName
            }

            // Apply sorting based on ZoneSortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    ZoneSortOption.ZoneNameAscending => query.OrderBy(z => z.ZoneName),
                    ZoneSortOption.ZoneNameDescending => query.OrderByDescending(z => z.ZoneName),
                    ZoneSortOption.IsActiveAscending => query.OrderBy(z => z.IsActive),
                    ZoneSortOption.IsActiveDescending => query.OrderByDescending(z => z.IsActive),
                    ZoneSortOption.CityNameAscending => query.OrderBy(z => z.City.CityName),
                    ZoneSortOption.CityNameDescending => query.OrderByDescending(z => z.City.CityName),
                    ZoneSortOption.ZoneIDAscending => query.OrderBy(z => z.ZoneId),
                    ZoneSortOption.ZoneIDDescending => query.OrderByDescending(z => z.ZoneId),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                //.Include(z => z.City) // Include related City if necessary
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
        public async Task<IEnumerable<Zones>> GetZonesAsync() 
        {
            var query = _dbContext.Zones
                .Include(c => c.City)
                .AsQueryable();

            
            // Apply pagination
            return await query
                .Include(z => z.City) // Include related City if necessary
                .ToListAsync();
        }

        // Get the total number of zones for pagination
        public async Task<int> GetTotalZoneCountAsync(string? searchTerm,string? filterCriteria)
        {
            var query = _dbContext.Zones.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(z =>
                    z.ZoneName != null && z.ZoneName.Contains(searchTerm) ||
                    z.City != null && z.City.CityName != null && z.City.CityName.Contains(searchTerm) ||
                    z.IsActive != null && z.IsActive.ToString().Contains(searchTerm)); // Search by ZoneName
            }

            // Apply city filter if filterByCity is provided
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(z =>
                    z.ZoneName != null && z.ZoneName.Contains(filterCriteria) ||
                    z.City != null && z.City.CityName != null && z.City.CityName.Contains(filterCriteria) ||
                    z.IsActive != null && z.IsActive.ToString().Contains(filterCriteria)); // Filter by CityName
            }

            return await query.CountAsync();
        }
        public async Task<int> GetTotalZoneCountAsync()
        {
            return await _dbContext.Zones.CountAsync();
        }

        // Check if a zone with the given name exists
        //public async Task<bool> CheckZoneExistsAsync(string? zoneName)
        //{
        //    if (string.IsNullOrEmpty(zoneName))
        //    {
        //        return false;
        //    }

        //    return await _dbContext.Zones
        //        .AnyAsync(z => z.ZoneName == zoneName); // Check if the zone exists by name
        //}

        // Check if a zone with the given name exists in a specific city
        public async Task<bool> CheckZoneExistsAsync(string? zoneName, int cityId)
        {
            if (string.IsNullOrEmpty(zoneName))
            {
                return false;
            }

            // Check if a zone with the same name exists in the given city
            return await _dbContext.Zones
                .AnyAsync(z => z.ZoneName == zoneName && z.CityId == cityId); // Check both ZoneName and CityId
        }


        public async Task<IEnumerable<Zones>> GetZonesByCityIdAsync(int cityId)
        {
            // Query the Zones table where the CityId matches the provided cityId
            var zones = await _dbContext.Zones
                                        .Where(z => z.CityId == cityId)
                                        .Include(z => z.City) // Include the related City data if necessary
                                        .ToListAsync();

            return zones;
        }


        // Create a new Zone
        public async Task<Zones> CreateZoneAsync(Zones zone)
        {
            _dbContext.Zones.Add(zone);
            await _dbContext.SaveChangesAsync();
            return zone;
        }

        // Update an existing Zone
        public async Task UpdateZoneAsync(Zones zone)
        {
            var existingZone = await _dbContext.Zones.FindAsync(zone.ZoneId);
            if (existingZone == null)
            {
                throw new KeyNotFoundException("Zone not found.");
            }

            existingZone.ZoneName = zone.ZoneName;
            existingZone.ArZoneName = zone.ArZoneName;
            existingZone.Area = zone.Area;
            existingZone.AreaSize = zone.AreaSize;
            existingZone.Lat = zone.Lat;
            existingZone.Long = zone.Long;
            existingZone.Description = zone.Description;
            existingZone.Starttime = zone.Starttime;
            existingZone.Endtime = zone.Endtime;
            existingZone.IsActive = zone.IsActive;
            existingZone.SchDuration = zone.SchDuration;
            existingZone.PolygonalArea = zone.PolygonalArea;
            existingZone.CityId = zone.CityId;
            existingZone.UserId = zone.UserId;

            _dbContext.Zones.Update(existingZone);
            await _dbContext.SaveChangesAsync();
        }

        // Delete a Zone by its ID
        public async Task DeleteZoneAsync(int zoneId)
        {
            var zone = await _dbContext.Zones.FindAsync(zoneId);
            if (zone == null)
            {
                throw new KeyNotFoundException("Zone not found.");
            }

            _dbContext.Zones.Remove(zone);
            await _dbContext.SaveChangesAsync();
        }

        // Import zones from an Excel file
        public async Task<object> ImportZonesFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var zones = new List<Zones>();
            var existingZones = new List<Zones>();
            var newZones = new List<Zones>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var zoneName = worksheet.Cells[row, 1].Text;
                var area = worksheet.Cells[row, 2].Text;
                var isActive = worksheet.Cells[row, 3].Text;
                var arZoneName = worksheet.Cells[row, 4].Text; // Add corresponding column for ArZoneName
                var areaSize = worksheet.Cells[row, 5].Text;  // Add corresponding column for AreaSize
                var lat = worksheet.Cells[row, 6].Text;       // Add corresponding column for Lat
                var lon = worksheet.Cells[row, 7].Text;       // Add corresponding column for Long
                var description = worksheet.Cells[row, 8].Text; // Add corresponding column for Description
                var startTime = worksheet.Cells[row, 9].Text;  // Add corresponding column for Starttime
                var endTime = worksheet.Cells[row, 10].Text;   // Add corresponding column for Endtime
                var schDuration = worksheet.Cells[row, 11].Text; // Add corresponding column for SchDuration
                var polygonalArea = worksheet.Cells[row, 12].Text; // Add corresponding column for PolygonalArea
                var cityId = worksheet.Cells[row, 13].Text;  // Add corresponding column for CityId
                var userId = worksheet.Cells[row, 14].Text;  // Add corresponding column for UserId

                var existingZone = await _dbContext.Zones
                    .FirstOrDefaultAsync(z => z.ZoneName == zoneName);

                if (existingZone != null)
                {
                    existingZone.ZoneName = zoneName;
                    existingZone.ArZoneName = arZoneName;
                    existingZone.Area = area;
                    existingZone.AreaSize = areaSize;
                    existingZone.Lat = lat;
                    existingZone.Long = lon;
                    existingZone.Description = description;
                    existingZone.Starttime = startTime;
                    existingZone.Endtime = endTime;
                    existingZone.IsActive = Convert.ToInt32(isActive);
                    existingZone.SchDuration = Convert.ToInt32(schDuration);
                    existingZone.PolygonalArea = polygonalArea;
                    existingZone.CityId = Convert.ToInt32(cityId);
                    existingZone.UserId = string.IsNullOrEmpty(userId) ? 0 : Convert.ToInt32(userId);



                    existingZones.Add(existingZone); // Track updated zones
                }
                else
                {
                    var newZone = new Zones
                    {
                        ZoneName = zoneName,
                        ArZoneName = arZoneName,
                        Area = area,
                        AreaSize = areaSize,
                        Lat = lat,
                        Long = lon,
                        Description = description,
                        Starttime = startTime,
                        Endtime = endTime,
                        IsActive = Convert.ToInt32(isActive),
                        SchDuration = Convert.ToInt32(schDuration),
                        PolygonalArea = polygonalArea,
                        CityId = Convert.ToInt32(cityId),
                        UserId = Convert.ToInt32(userId)
                    };

                    zones.Add(newZone);
                    newZones.Add(newZone); // Track new zones separately for response
                }
            }

            // Add new zones to the database
            if (zones.Any())
            {
                await _dbContext.Zones.AddRangeAsync(zones);
                await _dbContext.SaveChangesAsync();
            }

            // Save any updates to existing zones
            if (existingZones.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "Zones imported successfully.",
                newRecords = newZones.Count,
                existingRecords = existingZones.Count,
                newZoneNames = newZones.Select(z => z.ZoneName).ToList(),
                existingZoneNames = existingZones.Select(z => z.ZoneName).ToList()
            };

            return response;
        }


        public async Task<byte[]> ExportZonesToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Zones");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "ZoneName";
            worksheet.Cells[1, 2].Value = "ArZoneName";
            worksheet.Cells[1, 3].Value = "Area";
            worksheet.Cells[1, 4].Value = "AreaSize";
            worksheet.Cells[1, 5].Value = "Lat";
            worksheet.Cells[1, 6].Value = "Long";
            worksheet.Cells[1, 7].Value = "Description";
            worksheet.Cells[1, 8].Value = "Starttime";
            worksheet.Cells[1, 9].Value = "Endtime";
            worksheet.Cells[1, 10].Value = "IsActive";
            worksheet.Cells[1, 11].Value = "SchDuration";
            worksheet.Cells[1, 12].Value = "PolygonalArea";
            worksheet.Cells[1, 13].Value = "CityId";
            worksheet.Cells[1, 14].Value = "UserId";

            // Retrieve the list of zones from the database
            var zones = await _dbContext.Zones.ToListAsync();

            // Write zone data to the worksheet
            for (int i = 0; i < zones.Count; i++)
            {
                var zone = zones[i];

                worksheet.Cells[i + 2, 1].Value = zone.ZoneName;
                worksheet.Cells[i + 2, 2].Value = zone.ArZoneName;
                worksheet.Cells[i + 2, 3].Value = zone.Area;
                worksheet.Cells[i + 2, 4].Value = zone.AreaSize;
                worksheet.Cells[i + 2, 5].Value = zone.Lat;
                worksheet.Cells[i + 2, 6].Value = zone.Long;
                worksheet.Cells[i + 2, 7].Value = zone.Description;
                worksheet.Cells[i + 2, 8].Value = zone.Starttime;
                worksheet.Cells[i + 2, 9].Value = zone.Endtime;
                worksheet.Cells[i + 2, 10].Value = zone.IsActive;
                worksheet.Cells[i + 2, 11].Value = zone.SchDuration;
                worksheet.Cells[i + 2, 12].Value = zone.PolygonalArea;
                worksheet.Cells[i + 2, 13].Value = zone.CityId;
                worksheet.Cells[i + 2, 14].Value = zone.UserId;
            }

            // Return the file as a byte array
            return package.GetAsByteArray();
        }

    }
}
