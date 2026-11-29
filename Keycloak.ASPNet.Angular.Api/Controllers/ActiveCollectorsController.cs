using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActiveCollectorsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ActiveCollectorsController> _logger;
        private readonly IMapper _mapper;

        public ActiveCollectorsController(IUnitOfWork unitOfWork,ILogger<ActiveCollectorsController> logger,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        [HttpGet("GetActiveCollectorsPagination")]
        public async Task<ActionResult<IEnumerable<ActiveCollectorsDto>>> GetActiveCollectorsPaginationAsync(
            int Page=1,
            int PageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            ActiveCollectorsSortOption? sortOption = null)
        {
            _logger.LogInformation($"Fetching ActiveCollectors with pagination, search, and sorting options.");
            var activeCollectors = await _unitOfWork.ActiveCollectorsServices.GetActiveCollectorsPaginationAsync(Page, PageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.ActiveCollectorsServices.GetActiveCollectorsCountAsync(searchTerm, filterCriteria);
            //if (totalCount == 0)
            //{
            //    _logger.LogWarning($"No ActiveCollectors found.");
            //    return NotFound("No ActiveCollectors found.");
            //}
            var activeCollectorsDto = _mapper.Map<IEnumerable<ActiveCollectorsDto>>(activeCollectors);
            return Ok(
                new
                {
                    Page,
                    PageSize,
                    TotalRecords = totalCount,
                    Data = activeCollectorsDto
                });
        }
        [HttpGet("ActiveCollectorsById")]
        public async Task<ActionResult<ActiveCollectorsDto?>> GetActiveCollectorsByIdAsync(int id)
        {
            _logger.LogInformation($"Fetching ActiveCollectors with ID: {id}");
            var activeCollectors = await _unitOfWork.ActiveCollectorsServices.GetActiveCollectorsByIdAsync(id);
            if (activeCollectors == null)
            {
                _logger.LogWarning($"ActiveCollectors with ID: {id} not found.");
                return NotFound($"ActiveCollectors with ID: {id} not found.");
            }
            var activeCollectorsDto = _mapper.Map<ActiveCollectorsDto>(activeCollectors);
            return Ok(activeCollectorsDto);
        }

        [HttpGet("ExportActiveCollectorsToExcel/export")]
        public async Task<IActionResult> ExportActiveCollectorsToExcelAsync()
        {
            _logger.LogInformation("Exporting ActiveCollectors to Excel file.");
            var fileContent = await _unitOfWork.ActiveCollectorsServices.ExportActiveCollectorsToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ActiveCollectors.xlsx");
        }
    }
}
