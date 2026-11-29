using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusinessHourLogsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BusinessHourLogsController> _logger;
        private readonly IMapper _mapper;

        public BusinessHourLogsController(IUnitOfWork unitOfWork,ILogger<BusinessHourLogsController> logger,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }
        [HttpGet("GetBusinessHourLogsPagination")]
        public async Task<ActionResult<IEnumerable<BusinessHourLogsDto>>> GetBusinessHourLogsPaginationAsync(
             int Page = 1,
             int PageSize = 10,
             string? searchTerm = null,
             string? filterCriteria = null,
             BusinessHourLogsSortOption? sortOption = null)
        {
            _logger.LogInformation($"Fetching BusinessHourLogs with pagination, search, and sorting options.");
            var businessHourLogs = await _unitOfWork.BusinessHourLogsServices.GetBusinessHourLogsPaginationAsync(Page, PageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.BusinessHourLogsServices.GetBusinessHourLogssCountAsync(searchTerm, filterCriteria);
            if (totalCount == 0)
            {
                _logger.LogWarning($"No BusinessHourLogs found.");
                return NotFound("No BusinessHourLogs found.");
            }
            var businessHourLogsDto = _mapper.Map<IEnumerable<BusinessHourLogsDto>>(businessHourLogs);
            return Ok(
                new
                {
                    Page,
                    PageSize,
                    TotalRecords = totalCount,
                    Data = businessHourLogsDto
                });

        }
        [HttpGet("GetBusinessHourLogsById")]
        public async Task<ActionResult<BusinessHourLogsDto?>> GetBusinessHourLogsByIdAsync(int id)
        {
            _logger.LogInformation($"Fetching BusinessHourLogs with ID: {id}");
            var businessHourLogs = await _unitOfWork.BusinessHourLogsServices.GetBusinessHourLogsByIdAsync(id);
            if (businessHourLogs == null)
            {
                _logger.LogWarning($"BusinessHourLogs with ID: {id} not found.");
                return NotFound($"BusinessHourLogs with ID: {id} not found.");
            }
            var businessHourLogsDto = _mapper.Map<BusinessHourLogsDto>(businessHourLogs);
            return Ok(businessHourLogsDto);
        }

        [HttpGet("GetAllBusinessHourLogsById")]
        public async Task<ActionResult<IEnumerable<BusinessHourLogs>>> GetAllBusinessHourLogsByIdAsync(int id)
        {
            _logger.LogInformation($"Fetching BusinessHourLogs with ID: {id}");
            var businessHourLogs = await _unitOfWork.BusinessHourLogsServices.GetAllBusinessHourLogsByIdAsync(id);
            if (businessHourLogs == null)
            {
                _logger.LogWarning($"BusinessHourLogs with ID: {id} not found.");
                return NotFound($"BusinessHourLogs with ID: {id} not found.");
            }
            var businessHourLogsDto = _mapper.Map<IEnumerable<BusinessHourLogsDto>>(businessHourLogs);
            return Ok(businessHourLogsDto);
        }

        [HttpGet("ExportBusinessHourLogsToExcel/Export")]
        public async Task<IActionResult> ExportBusinessHourLogsToExcelAsync()
        {
            _logger.LogInformation("Exporting BusinessHourLogs to Excel file.");
            var fileContent = await _unitOfWork.BusinessHourLogsServices.ExportBusinessHourLogsToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BusinessHourLogs.xlsx");
        }
    }
}
