using AutoMapper;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.DTOs.RequestStagesDTO;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestStagesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RequestStagesController> _logger;
        private readonly IMapper _mapper;


        public RequestStagesController(IUnitOfWork unitOfWork, ILogger<RequestStagesController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }
        // Get all RequestStages
        [HttpGet("SelectAllRequestStage")]
        public async Task<ActionResult<IEnumerable<RequestStagesDto>>> GetAllRequestStages(
            int page = 1, // Page number for pagination
            int pageSize = 15, // Number of items per page
            string? searchTerm = null,  // Optional search term for global search
            string? filterCriteria = null, // Optional filter criteria
            RequestStagesSortOption? sortOption = null
 )
        {
            _logger.LogInformation("Fetching RequestStages with pagination, search, and sorting options.");
            var requestStages = await _unitOfWork.RequestStagesServices.GetAllRequestStagesAsync(page, pageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.RequestStagesServices.GetTotalRequestStageCountAsync(searchTerm,filterCriteria);

            var requestStagesDto = _mapper.Map<IEnumerable<RequestStagesDto>>(requestStages);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalCount,
                data = requestStagesDto
            });
        }

        // Get a RequestStages by ID
        [HttpGet("SelectRequestStage{id}")]
        public async Task<ActionResult<RequestStages>> GetRequestStageById(int id)
        {
            _logger.LogInformation($"Getting RequestStages by ID: {id}");
            var requestStages = await _unitOfWork.RequestStagesServices.GetRequestStageByIdAsync(id);
            if (requestStages == null)
            {
                _logger.LogWarning($"RequestStages with ID: {id} not found.");
                return NotFound(new { message = "RequestStages not found." });
            }

            var requestStagesDto = _mapper.Map<RequestStagesDto>(requestStages);
            return Ok(requestStagesDto);
        }

        //POST : api/common/RequestStages
        [HttpPost("CreateRequestStages")]
        public async Task<ActionResult<RequestStagesDto>> CreateRequestStages([FromBody] CreateRequestStagesDto requestStagesDto)
        {
            _logger.LogInformation($"Creating a new RequestStages");
            if (requestStagesDto == null)
            {
                _logger.LogWarning($"RequestStages cannot be null");
                return BadRequest(new { message = "RequestStages cannot be null." });
            }

            var requstStages = _mapper.Map<RequestStages>(requestStagesDto);
            await _unitOfWork.RequestStagesServices.CreateRequestStagesAsync(requstStages);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"RequestStages created successfully");
            var requestStageDto = _mapper.Map<RequestStagesDto>(requstStages);
            return CreatedAtAction(nameof(GetRequestStageById), new { id = requstStages.Id }, requestStageDto);

        }

        // PUT: api/common/RequestStages/{id}
        [HttpPut("UpdateRequestStages/{id}")]
        public async Task<IActionResult> UpdateRequestStages(int id, [FromBody] UpdateRequestStagesDto requestStagesDto)
        {
            _logger.LogInformation($"Updating RequestStages with ID: {id}");

            var existingRequestStages = await _unitOfWork.RequestStagesServices.GetRequestStageByIdAsync(id);
            if (existingRequestStages == null)
            {
                _logger.LogWarning($"RequestStages with ID: {id} not found.");
                return NotFound(new { message = "RequestStages not found." });
            }

            _mapper.Map(requestStagesDto, existingRequestStages);
            await _unitOfWork.RequestStagesServices.UpdateRequestStagesAsync(existingRequestStages);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<RequestStagesDto>(existingRequestStages);
            return Ok(new { message = "RequestStages updated successfully.", data = resultDto });
        }
        // DELETE: api/common/RequestStages/{id}
        [HttpDelete("DeleteRequestStages/{id}")]
        public async Task<IActionResult> DeleteRequestStages(int id)
        {
            _logger.LogInformation($"Deleting RequestStages with ID: {id}");
            var existingRequestStages = await _unitOfWork.RequestStagesServices.GetRequestStageByIdAsync(id);
            if (existingRequestStages == null)
            {
                _logger.LogWarning($"RequestStages with ID: {id} not found.");
                return NotFound(new { message = "RequestStages not found." });
            }

            await _unitOfWork.RequestStagesServices.DeleteRequestStagesAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"RequestStages with ID: {id} deleted successfully.");
            return Ok(new { message = "RequestStages deleted successfully." });
        }

        // GET: api/common/RequestStages/export
        [HttpGet("ExportRequestStagesToExcel/export")]
        public async Task<IActionResult> ExportRequestStagesToExcel()
        {
            _logger.LogInformation("Exporting RequestStages to Excel file.");
            var fileContent = await _unitOfWork.RequestStagesServices.ExportRequestStagesToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "RequestStages.xlsx");
        }

    }
}