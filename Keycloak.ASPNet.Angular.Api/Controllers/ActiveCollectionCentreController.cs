using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActiveCollectionCentreController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ActiveCollectionCentreController> _logger;
        private readonly IMapper _mapper;

        public ActiveCollectionCentreController(IUnitOfWork unitOfWork,ILogger<ActiveCollectionCentreController> logger,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }
        [HttpGet("GetActiveCollectionCentrePagination")]
        public async Task<ActionResult<IEnumerable<ActiveCollectorsDto>>> GetActiveCollectionCentrePaginationAsync(
            int Page = 1,
            int PageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            ActiveCollectorsSortOption? sortOption = null)
        {
            _logger.LogInformation($"Fetching ActiveCollectionCentre with pagination, search, and sorting options.");
            var CollectionCentre = await _unitOfWork.ActiveCollectionCentreServices.GetActiveCollectionCentrePaginationAsync(Page, PageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.ActiveCollectionCentreServices.GetActiveCollectionCentreCountAsync(searchTerm, filterCriteria);
            if (totalCount == 0)
            {
                _logger.LogWarning($"No ActiveCollectionCentre found.");
                return NotFound("No ActiveCollectionCentre found.");
            }
            var CollectionCentreDto = _mapper.Map<IEnumerable<ActiveCollectorsDto>>(CollectionCentre);
            return Ok(
                new
                {
                    Page,
                    PageSize,
                    TotalRecords = totalCount,
                    Data = CollectionCentreDto
                });
        }
        [HttpGet("ActiveCollectionCentreById")]
        public async Task<ActionResult<ActiveCollectorsDto?>> GetActiveCollectionCentreByIdAsync(int id)
        {
            _logger.LogInformation($"Fetching ActiveCollectionCentre with ID: {id}");
            var CollectionCentre = await _unitOfWork.ActiveCollectionCentreServices.GetActiveCollectionCentreByIdAsync(id);
            if (CollectionCentre == null)
            {
                _logger.LogWarning($"ActiveCollectionCentre with ID: {id} not found.");
                return NotFound($"ActiveCollectionCentre with ID: {id} not found.");
            }
            var CollectionCentreDto = _mapper.Map<ActiveCollectorsDto>(CollectionCentre);
            return Ok(CollectionCentreDto);
        }

        [HttpGet("ExportActiveCollectionCentreToExcel/export")]
        public async Task<IActionResult> ExportActiveCollectionCentreToExcelAsync()
        {
            _logger.LogInformation("Exporting ActiveCollectionCentre to Excel file.");
            var fileContent = await _unitOfWork.ActiveCollectionCentreServices.ExportActiveCollectionCentreToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CollectionCentre.xlsx");
        }
    }
}
