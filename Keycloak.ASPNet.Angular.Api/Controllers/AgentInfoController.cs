using AutoMapper;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgentInfoController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AgentInfoController> _logger;
        private readonly IMapper _mapper;

        public AgentInfoController(IUnitOfWork unitOfWork, ILogger<AgentInfoController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        [HttpGet("GetAgentInfoPagination")]
        public async Task<ActionResult<IEnumerable<AgentInfoDto>>> GetAgentInfoPaginationAsync(
            int Page = 1,
            int PageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            AgentInfoSortOption? sortOption = null
            )
        {
            _logger.LogInformation($"Fetching AgentInfo with pagination, search, and sorting options.");
            var agentInfos = await _unitOfWork.AgentInfoServices.GetAgentInfoPaginationAsync(Page, PageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.AgentInfoServices.GetAgentInfoCountAsync(searchTerm, filterCriteria);
            //if (totalCount == 0)
            //{
            //    _logger.LogWarning($"No AgentInfo found");
            //    return BadRequest("No AgentInfo found");
            //}
            var agentInfosDto = _mapper.Map<IEnumerable<AgentInfoDto>>(agentInfos);
            return Ok(new
            {
                Page,
                PageSize,
                TotalRecords = totalCount,
                data = agentInfosDto
            });
        }

        [HttpGet("GetAgentInfoByAgentId")]
        public async Task<ActionResult<AgentInfoDto>> GetAgentInfoByAgentIdAsync(long AID)
        {
            _logger.LogInformation($"Fetching AgentInfo data by ID: {AID}");
            var agentInfos = await _unitOfWork.AgentInfoServices.GetAgentInfoByAgentIdAsync(AID);
            if (agentInfos == null)
            {
                _logger.LogWarning($"AgentInfo with ID: {AID} not found.");
                return NotFound($"AgentInfo with ID: {AID} not found.");
            }
            var agentInfosDto = _mapper.Map<AgentInfoDto>(agentInfos);
            return Ok(agentInfosDto);
        }

        [HttpGet("ExportAgentInfoToExcel/export")]
        public async Task<IActionResult> ExportAgentInfoToExcelAsync()
        {
            _logger.LogInformation("Exporting AgentInfo to Excel file.");
            var fileContent = await _unitOfWork.AgentInfoServices.ExportAgentInfoToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "AgentInfo.xlsx");
        }
    }
}
