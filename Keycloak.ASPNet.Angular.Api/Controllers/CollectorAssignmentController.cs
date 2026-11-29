using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CollectorAssignmentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CollectorAssignmentController> _logger;
        private readonly IMapper _mapper;

        public CollectorAssignmentController(IUnitOfWork unitOfWork,ILogger<CollectorAssignmentController> logger,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }
        [HttpGet("GetCollectorAssignmentPagination")]
        public async Task<ActionResult<IEnumerable<CollectorAssignmentDto>>> GetCollectorAssignmentPaginationAsync(
            int Page = 1,
            int PageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            CollectorAssignmentSortOption? sortOption = null
            )
        {
            _logger.LogInformation($"Fetching CollectorAssignment searching and sorting data");
            var collectorAssignment = await _unitOfWork.CollectorAssignmentServices.GetCollectorAssignmentPaginationAsync(Page,PageSize,searchTerm,filterCriteria,sortOption);
            var TotalCount = await _unitOfWork.CollectorAssignmentServices.GetCollectorAssignmentCountAsync(searchTerm,filterCriteria);
            //if(TotalCount == 0)
            //{
            //    _logger.LogWarning($"No data found");
            //    return NotFound("No data found");
            //}
            var collectorAssignmentDto = _mapper.Map<IEnumerable<CollectorAssignmentDto>>(collectorAssignment);
            return Ok(new
                    {
                        Page,
                        PageSize,
                        TotalRecords = TotalCount,
                        data = collectorAssignmentDto
                    });
        }
        [HttpGet("GetCollectorAssignmentByAgentId")]
        public async Task<ActionResult<CollectorAssignmentDto>> GetCollectorAssignmentByAgentIdAsync(long id)
        {
            _logger.LogInformation($"{id}");
            var collectorAssignment = await _unitOfWork.CollectorAssignmentServices.GetCollectorAssignmentByAgentIdAsync(id);
            if (collectorAssignment == null)
            {
                _logger.LogWarning($"Data not found");
                return NotFound("Data not found");
            }
            var collectorAssignmentDto = _mapper.Map<CollectorAssignmentDto>(collectorAssignment);
            return Ok(collectorAssignmentDto);
        }
        [HttpGet("ExportCollectorAssignment")]
        public async Task<IActionResult> ExportCollectorAssignmentToExcelAsync()
        {
            _logger.LogInformation("Exporting AgentInfo to Excel file.");
            var fileContent = await _unitOfWork.CollectorAssignmentServices.ExportCollectorAssignmentToExcelAsync();
            return File(fileContent,"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CollectorAssignment.xlsx");
        }
    }
}
