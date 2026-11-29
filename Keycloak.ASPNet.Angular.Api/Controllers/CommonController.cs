using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOS;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.DTOs.CityDTO;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.DTOs.ZoneDTO;
using System.Drawing.Printing;

namespace Keycloak.ASPNet.Angular.Api.Controllers


{
    public class CommonController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CommonController> _logger;
        private readonly IMapper _mapper;

        public CommonController(IUnitOfWork unitOfWork, ILogger<CommonController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region City Operations

        // GET: api/common/city/{id}
        [HttpGet("city/{id}")]
        public async Task<ActionResult<CityDto>> GetCityById(int id)
        {
            _logger.LogInformation($"Getting city by ID: {id}");
            var city = await _unitOfWork.CityServices.GetCityByIdAsync(id);
            if (city == null)
            {
                _logger.LogWarning($"City with ID: {id} not found.");
                return NotFound(new { message = "City not found." });
            }

            var cityDto = _mapper.Map<CityDto>(city);
            return Ok(cityDto);
        }

        // GET: api/common/city
        [HttpGet("cities")]
        public async Task<ActionResult<IEnumerable<CityDto>>> GetCities(
            int pageNumber = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            CitySortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching cities with pagination, search, and sort options.");
            var cities = await _unitOfWork.CityServices.GetCitiesAsync(pageNumber, pageSize, searchTerm, filterCriteria, sortOption);
            var totalCityCount = await _unitOfWork.CityServices.GetTotalCityCountAsync(searchTerm,filterCriteria);

            var cityDtos = _mapper.Map<IEnumerable<CityDto>>(cities);

            return Ok(new 
            { 
                pageNumber, 
                pageSize, 
                count = totalCityCount, 
                data = cityDtos 
            });
        }
        // GET: api/common/cities/all
        [HttpGet("cities/all")]
        public async Task<ActionResult<IEnumerable<CityDto>>> GetAllCities()
        {
            _logger.LogInformation("Fetching all cities without pagination, search, or sort options.");

            // Get all cities from the service (no pagination or filters)
            var cities = await _unitOfWork.CityServices.GetCitiesAsync(1, int.MaxValue, null, null, null);

            // Map the City entities to CityDto for the response
            var cityDtos = _mapper.Map<IEnumerable<CityDto>>(cities);

            return Ok(cityDtos);
        }
        // POST: api/common/city
        [HttpPost("city")]
        public async Task<ActionResult<CityDto>> CreateCity([FromBody] CreateCityDto city)
        {
            _logger.LogInformation("Creating a new city.");

            if (city == null)
            {
                _logger.LogError("City cannot be null.");
                return BadRequest(new { message = "City cannot be null." });
            }

            // Check if a city already exists with the same name
            var exists = await _unitOfWork.CityServices.CheckCityExistsAsync(city.CityName);
            if (exists)
            {
                _logger.LogWarning("A city with the same name already exists.");
                return Conflict(new { message = "A city with the same name already exists." });
            }

            var cityEntity = _mapper.Map<City>(city);

            await _unitOfWork.CityServices.CreateCityAsync(cityEntity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"City created successfully with ID: {cityEntity.CityId}");

            var cityDto = _mapper.Map<CityDto>(cityEntity);
            return CreatedAtAction(nameof(GetCityById), new { id = cityEntity.CityId }, cityDto);
        }

        // PUT: api/common/city/{id}
        [HttpPut("city/{id}")]
        public async Task<IActionResult> UpdateCity(int id, [FromBody] UpdateCityDto city)
        {
            _logger.LogInformation($"Updating city with ID: {id}");

            // Fetch existing city from the database
            var existingCity = await _unitOfWork.CityServices.GetCityByIdAsync(id);
            if (existingCity == null)
            {
                _logger.LogWarning($"City with ID: {id} not found.");
                return NotFound(new { message = "City not found." });
            }

            // Map the updated data to the existing city
            _mapper.Map(city, existingCity);

            // Handle nullable file parameter explicitly
            //if (cityImage != null)
            //{
            //    _logger.LogInformation("Updating city with new image.");
            //}
            //else
            //{
            //    _logger.LogWarning("City image is null. No image to update.");
            //}

            // Pass the city image to the service, with null values handled
            await _unitOfWork.CityServices.UpdateCityAsync(existingCity);
            await _unitOfWork.SaveChangesAsync();

            var cityDto = _mapper.Map<CityDto>(existingCity);
            return Ok(new { message = "City updated successfully.", cityDto });
        }

        // DELETE: api/common/city/{id}
        [HttpDelete("city/{id}")]
        public async Task<IActionResult> DeleteCity(int id)
        {
            _logger.LogInformation($"Deleting city with ID: {id}");
            var city = await _unitOfWork.CityServices.GetCityByIdAsync(id);
            if (city == null)
            {
                _logger.LogWarning($"City with ID: {id} not found.");
                return NotFound(new { message = "City not found." });
            }

            await _unitOfWork.CityServices.DeleteCityAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"City with ID: {id} deleted successfully.");
            return Ok(new { message = "City deleted successfully." });
        }

        // POST: api/common/city/import
        [HttpPost("city/import")]
        public async Task<IActionResult> ImportCities(IFormFile file)
        {
            _logger.LogInformation("Importing cities from Excel file.");

            // Validate if the file is provided
            if (file == null || file.Length == 0)
            {
                _logger.LogError("No file uploaded.");
                return BadRequest(new { message = "No file uploaded." });
            }

            try
            {
                // Call the import method and pass the file
                var response = await _unitOfWork.CityServices.ImportCitiesFromExcelAsync(file);

                // Save any changes after importing cities
                await _unitOfWork.SaveChangesAsync();

                // Log the success and return response
                _logger.LogInformation("Cities imported successfully.");
                return Ok(response); // Return the detailed response from the import method
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error importing cities: {ex.Message}");
                if (ex.InnerException != null)
                {
                    _logger.LogError($"Inner exception: {ex.InnerException.Message}");
                }
                return StatusCode(500, new { message = "An error occurred while importing cities.", details = ex.Message });
            }
        }

        // GET: api/common/city/export
        [HttpGet("city/export")]
        public async Task<IActionResult> ExportCities()
        {
            _logger.LogInformation("Exporting cities to Excel file.");
            var fileContent = await _unitOfWork.CityServices.ExportCitiesToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Cities.xlsx");
        }

        #endregion

        #region Zone Operations

        // GET: api/common/zone/{id}
        [HttpGet("zone/{id}")]
        public async Task<ActionResult<ZoneDto>> GetZoneById(int id)
        {
            _logger.LogInformation($"Getting zone by ID: {id}");
            var zone = await _unitOfWork.ZoneServices.GetZoneByIdAsync(id);
            if (zone == null)
            {
                _logger.LogWarning($"Zone with ID: {id} not found.");
                return NotFound(new { message = "Zone not found." });
            }

            var zoneDto = _mapper.Map<ZoneDto>(zone);
            return Ok(zoneDto);
        }

        // GET: api/common/zones
        [HttpGet("GetAllZones")]
        public async Task<ActionResult<IEnumerable<ZoneDto>>> GetZones(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            ZoneSortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching zones with pagination, search, and sort options.");
            var zones = await _unitOfWork.ZoneServices.GetAllZonesAsync(page, pageSize, searchTerm, filterCriteria, sortOption);
            var totalZoneCount = await _unitOfWork.ZoneServices.GetTotalZoneCountAsync(searchTerm,filterCriteria);

            var zoneDtos = _mapper.Map<IEnumerable<ZoneDto>>(zones);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalZoneCount,
                data = zoneDtos
            });
        }

        // GET: api/common/zones
        [HttpGet("Zones")]
        public async Task<ActionResult<IEnumerable<ZoneDto>>> GetZones()
        {
            _logger.LogInformation("Fetching zones");
            var zones = await _unitOfWork.ZoneServices.GetZonesAsync();
            var totalZoneCount = await _unitOfWork.ZoneServices.GetTotalZoneCountAsync();

            var zoneDtos = _mapper.Map<IEnumerable<ZoneDto>>(zones);

            return Ok(new 
            {
                data = zoneDtos
            });
        }

        // GET: api/common/cities/all
        [HttpGet("Zones/ZoneAll")]
        public async Task<ActionResult<IEnumerable<ZoneDto>>> GetAllZones()
        {
            _logger.LogInformation("Fetching all cities without pagination, search, or sort options.");

            // Get all cities from the service (no pagination or filters)
            var zones = await _unitOfWork.ZoneServices.GetAllZonesAsync(1, int.MaxValue, null, null, null);

            // Map the City entities to CityDto for the response
            var zoneDtos = _mapper.Map<IEnumerable<ZoneDto>>(zones);

            return Ok(zoneDtos);
        }

        [HttpGet("getZonesByCityId/{cityId}")]
        public async Task<IActionResult> GetZonesByCityID(int cityId)
        {
            // Get the zones by city ID
            var zones = await _unitOfWork.ZoneServices.GetZonesByCityIdAsync(cityId);

            // Check if zones exist
            if (zones == null || !zones.Any())
            {
                return NotFound("No zones found for the specified city.");
            }

            // Project the zones to only include zoneId and zoneName
            var zoneList = zones.Select(zone => new
            {
                zoneId = zone.ZoneId,
                zoneName = zone.ZoneName
            }).ToList();

            return Ok(zoneList);
        }


        // POST: api/common/zone
        [HttpPost("zone")]
        public async Task<ActionResult<ZoneDto>> CreateZone([FromBody] CreateZoneDto zone)
        {
            _logger.LogInformation("Creating a new zone.");

            if (zone == null)
            {
                _logger.LogError("Zone cannot be null.");
                return BadRequest(new { message = "Zone cannot be null." });
            }

            // Check if a zone already exists with the same name in the same city
            var exists = await _unitOfWork.ZoneServices.CheckZoneExistsAsync(zone.ZoneName, zone.CityId);

            if (exists)
            {
                _logger.LogWarning("A zone with the same name already exists.");
                return Conflict(new { message = "A zone with the same name already exists." });
            }

            var zoneEntity = _mapper.Map<Zones>(zone);

            await _unitOfWork.ZoneServices.CreateZoneAsync(zoneEntity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Zone created successfully with ID: {zoneEntity.ZoneId}");

            var zoneDto = _mapper.Map<ZoneDto>(zoneEntity);
            return CreatedAtAction(nameof(GetZoneById), new { id = zoneEntity.ZoneId }, zoneDto);
        }

        // PUT: api/common/zone/{id}
        [HttpPut("zone/{id}")]
        public async Task<IActionResult> UpdateZone(int id, [FromBody] UpdateZoneDto zone)
        {
            _logger.LogInformation($"Updating zone with ID: {id}");

            // Fetch existing zone from the database
            var existingZone = await _unitOfWork.ZoneServices.GetZoneByIdAsync(id);
            if (existingZone == null)
            {
                _logger.LogWarning($"Zone with ID: {id} not found.");
                return NotFound(new { message = "Zone not found." });
            }

            // Map the updated data to the existing zone
            _mapper.Map(zone, existingZone);

            // Handle nullable file parameter explicitly
            //if (zoneImage != null)
            //{
            //    _logger.LogInformation("Updating zone with new image.");
            //}
            //else
            //{
            //    _logger.LogWarning("Zone image is null. No image to update.");
            //}

            // Pass the zone image to the service, with null values handled
            await _unitOfWork.ZoneServices.UpdateZoneAsync(existingZone);
            await _unitOfWork.SaveChangesAsync();

            var zoneDto = _mapper.Map<ZoneDto>(existingZone);
            return Ok(new { message = "Zone updated successfully.", zoneDto });
        }

        // DELETE: api/common/zone/{id}
        [HttpDelete("zone/{id}")]
        public async Task<IActionResult> DeleteZone(int id)
        {
            _logger.LogInformation($"Deleting zone with ID: {id}");
            var zone = await _unitOfWork.ZoneServices.GetZoneByIdAsync(id);
            if (zone == null)
            {
                _logger.LogWarning($"Zone with ID: {id} not found.");
                return NotFound(new { message = "Zone not found." });
            }

            await _unitOfWork.ZoneServices.DeleteZoneAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Zone with ID: {id} deleted successfully.");
            return Ok(new { message = "Zone deleted successfully." });
        }

        // POST: api/common/zone/import
        [HttpPost("zone/import")]
        public async Task<IActionResult> ImportZones(IFormFile file)
        {
            _logger.LogInformation("Importing zones from Excel file.");

            // Validate if the file is provided
            if (file == null || file.Length == 0)
            {
                _logger.LogError("No file uploaded.");
                return BadRequest(new { message = "No file uploaded." });
            }

            try
            {
                // Call the import method and pass the file
                var response = await _unitOfWork.ZoneServices.ImportZonesFromExcelAsync(file);

                // Save any changes after importing zones
                await _unitOfWork.SaveChangesAsync();

                // Log the success and return response
                _logger.LogInformation("Zones imported successfully.");
                return Ok(response); // Return the detailed response from the import method
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error importing zones: {ex.Message}");
                if (ex.InnerException != null)
                {
                    _logger.LogError($"Inner exception: {ex.InnerException.Message}");
                }
                return StatusCode(500, new { message = "An error occurred while importing zones.", details = ex.Message });
            }
        }

        // GET: api/common/zone/export
        [HttpGet("zone/export")]
        public async Task<IActionResult> ExportZones()
        {
            _logger.LogInformation("Exporting zones to Excel file.");
            var fileContent = await _unitOfWork.ZoneServices.ExportZonesToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Zones.xlsx");
        }

        #endregion
    }
}
