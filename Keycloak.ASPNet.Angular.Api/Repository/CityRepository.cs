using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;


namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class CityRepository : ICityInterfaces
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<CityRepository> _logger; // Logger for debugging

        // Injecting dependencies via constructor
        public CityRepository(ApplicationDBContext dbContext, ILogger<CityRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        // Get a City by its ID
        public async Task<City?> GetCityByIdAsync(int cityId)
        {
            return await _dbContext.City
                .FirstOrDefaultAsync(c => c.CityId == cityId); // Assuming no related entities for simplicity
        }

        // Get a paginated list of cities with optional filtering and sorting
        public async Task<IEnumerable<City>> GetCitiesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterByRegion = null, // Optional filter for region
            CitySortOption? sortOption = null) // Enum for sorting cities
        {
            var query = _dbContext.City.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(c =>
                    c.CityName != null && c.CityName.Contains(searchTerm) ||
                    c.IsActive != null && c.IsActive.ToString().Contains(searchTerm)); // Search by CityName
            }

            // Apply region filter if filterByRegion is provided
            if (!string.IsNullOrEmpty(filterByRegion))
            {
                query = query.Where(c =>
                    c.SubAdministrativeArea != null && c.SubAdministrativeArea.Contains(filterByRegion) ||
                    c.IsActive != null && c.IsActive.ToString().Contains(filterByRegion)); // Filter by SubAdministrativeArea
            }

            // Apply sorting based on CitySortOption enum
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    CitySortOption.CityNameAsc => query.OrderBy(c => c.CityName),
                    CitySortOption.CityNameDesc => query.OrderByDescending(c => c.CityName),
                    CitySortOption.CityIdAsc => query.OrderBy(c => c.CityId),
                    CitySortOption.CityIdDesc => query.OrderByDescending(c => c.CityId),
                    _ => query
                };
            }

            // Apply pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // Get the total number of cities for pagination
        public async Task<int> GetTotalCityCountAsync(string? searchTerm,string? filterByRegion)
        {
            var query = _dbContext.City.AsQueryable();
            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(c =>
                    c.CityName != null && c.CityName.Contains(searchTerm) ||
                    c.IsActive != null && c.IsActive.ToString().Contains(searchTerm)); // Search by CityName
            }

            // Apply region filter if filterByRegion is provided
            if (!string.IsNullOrEmpty(filterByRegion))
            {
                query = query.Where(c =>
                    c.CityName != null && c.CityName.Contains(filterByRegion) ||
                    c.IsActive != null && c.IsActive.ToString().Contains(filterByRegion)); // Filter by SubAdministrativeArea
            }

            return await query.CountAsync();
        }

        // Check if a city with the given name exists
        public async Task<bool> CheckCityExistsAsync(string? cityName)
        {
            if (string.IsNullOrEmpty(cityName))
            {
                return false;
            }

            return await _dbContext.City
                .AnyAsync(c => c.CityName == cityName); // Check if the city exists by name
        }

        // Create a new City
        public async Task<City> CreateCityAsync(City city)
        {
            _dbContext.City.Add(city);
            await _dbContext.SaveChangesAsync();
            return city;
        }

        // Update an existing City
        public async Task UpdateCityAsync(City city)
        {
            var existingCity = await _dbContext.City.FindAsync(city.CityId);
            if (existingCity == null)
            {
                throw new KeyNotFoundException("City not found.");
            }

            existingCity.CityName = city.CityName;
            existingCity.ArCityName = city.ArCityName;
            existingCity.SubAdministrativeArea = city.SubAdministrativeArea;
            existingCity.ArSubAdministrativeArea = city.ArSubAdministrativeArea;
            existingCity.IsActive = city.IsActive;
            existingCity.Latitude = city.Latitude;
            existingCity.Longitude = city.Longitude;
            existingCity.PolygonalArea = city.PolygonalArea;
            existingCity.ReqFormat_RCPrefix = city.ReqFormat_RCPrefix;
            existingCity.INVFormat_INVPrefix = city.INVFormat_INVPrefix;
            existingCity.OTPExpireLimitInMinutes = city.OTPExpireLimitInMinutes;

            _dbContext.City.Update(existingCity);
            await _dbContext.SaveChangesAsync();
        }

        // Delete a City by its ID
        public async Task DeleteCityAsync(int cityId)
        {
            var city = await _dbContext.City.FindAsync(cityId);
            if (city == null)
            {
                throw new KeyNotFoundException("City not found.");
            }

            _dbContext.City.Remove(city);
            await _dbContext.SaveChangesAsync();
        }

        // Import cities from an Excel file
        public async Task<object> ImportCitiesFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var cities = new List<City>();
            var existingCities = new List<City>();
            var newCities = new List<City>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                if (worksheet.Cells[row, 1].Text == "" && worksheet.Cells[row, 2].Text == "")
                {
                    continue; // Skip empty rows
                }

                var cityName = worksheet.Cells[row, 1].Text;
                var subAdministrativeArea = worksheet.Cells[row, 2].Text;
                var isActive = worksheet.Cells[row, 3].Text;

                var existingCity = await _dbContext.City
                    .FirstOrDefaultAsync(c => c.CityName == cityName);

                if (existingCity != null)
                {
                    existingCity.SubAdministrativeArea = subAdministrativeArea;
                    existingCity.IsActive = Convert.ToInt32(isActive);

                    existingCities.Add(existingCity); // Track updated cities
                }
                else
                {
                    var newCity = new City
                    {
                        CityName = cityName,
                        SubAdministrativeArea = subAdministrativeArea,
                        IsActive = Convert.ToInt32(isActive)
                    };

                    cities.Add(newCity);
                    newCities.Add(newCity); // Track new cities separately for response
                }
            }

            // Add new cities to the database
            if (cities.Any())
            {
                await _dbContext.City.AddRangeAsync(cities);
                await _dbContext.SaveChangesAsync();
            }

            // Save any updates to existing cities
            if (existingCities.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "Cities imported successfully.",
                newRecords = newCities.Count,
                existingRecords = existingCities.Count,
                newCityNames = newCities.Select(c => c.CityName).ToList(),
                existingCityNames = existingCities.Select(c => c.CityName).ToList()
            };

            return response;
        }

        // Export cities to an Excel file
        public async Task<byte[]> ExportCitiesToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Cities");

            worksheet.Cells[1, 1].Value = "CityName";
            worksheet.Cells[1, 2].Value = "SubAdministrativeArea";
            worksheet.Cells[1, 3].Value = "IsActive";

            var cities = await _dbContext.City.ToListAsync();
            for (int i = 0; i < cities.Count; i++)
            {
                worksheet.Cells[i + 2, 1].Value = cities[i].CityName;
                worksheet.Cells[i + 2, 2].Value = cities[i].SubAdministrativeArea;
                worksheet.Cells[i + 2, 3].Value = cities[i].IsActive;
            }

            return package.GetAsByteArray();
        }
    }
}
