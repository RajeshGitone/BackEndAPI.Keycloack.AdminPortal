using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehiclesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<VehiclesController> _logger;
        private readonly IMapper _mapper;

        public VehiclesController(IUnitOfWork unitOfWork, ILogger<VehiclesController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        [HttpGet("GetVehiclesPagination")]
        public async Task<ActionResult<IEnumerable<VehiclesDto>>> GetVehiclesPaginationAsync(
            int Page = 1,
            int PageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            VehiclesSortOption? sortOption = null)
        {
            _logger.LogInformation($"Fetching Vehicles with pagination, search, and sorting options.");
            var vehicles = await _unitOfWork.VehiclesServices.GetVehiclesPaginationAsync(Page, PageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.VehiclesServices.GetVehiclesCountAsync(searchTerm, filterCriteria);
            //if (totalCount == 0)
            //{
            //    _logger.LogWarning($"No Vehicles found.");
            //    return NotFound("No Vehicles found.");
            //}
            var vehiclesDto = _mapper.Map<IEnumerable<VehiclesDto>>(vehicles);
            return Ok(
                new
                {
                    Page,
                    PageSize,
                    TotalRecords = totalCount,
                    Data = vehiclesDto
                });

        }
        [HttpGet("VehiclesById")]
        public async Task<ActionResult<VehiclesDto?>> GetVehiclesByIdAsync(int id)
        {
            _logger.LogInformation($"Fetching Vehicle with ID: {id}");
            var vehicle = await _unitOfWork.VehiclesServices.GetVehiclesByIdAsync(id);
            if (vehicle == null)
            {
                _logger.LogWarning($"Vehicle with ID: {id} not found.");
                return NotFound($"Vehicle with ID: {id} not found.");
            }
            var vehicleDto = _mapper.Map<VehiclesDto>(vehicle);
            return Ok(vehicleDto);
        }

        [HttpGet("ExportVehiclesToExcel/export")]
        public async Task<IActionResult> ExportVehiclesToExcelAsync()
        {
            _logger.LogInformation("Exporting Vehicles to Excel file.");
            var fileContent = await _unitOfWork.VehiclesServices.ExportVehiclesToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Vehicles.xlsx");
        }
    }
}
