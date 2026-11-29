using AutoMapper;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using Keycloak.ASPNet.Angular.Api.Controllers;
using Keycloak.ASPNet.Angular.Api.DTOs.IssueTrackTypesDTO;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;

namespace YourNamespace.Api.Controllers
{
    [Route("api/common")]
    [ApiController]
    public class IssueTrackTypesController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<IssueTrackTypesController> _logger;
        private readonly IMapper _mapper;

        public IssueTrackTypesController(IUnitOfWork unitOfWork, ILogger<IssueTrackTypesController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region IssueTrackType Operations

        // GET: api/common/issuetracktype/{id}
        [HttpGet("issuetracktype/{id}")]
        public async Task<ActionResult<IssueTrackTypesDto>> GetIssueTrackTypeById(int id)
        {
            _logger.LogInformation($"Getting IssueTrackType by ID: {id}");
            var issueTrackType = await _unitOfWork.IssueTrackTypesServices.GetIssueTrackTypeByIdAsync(id);
            if (issueTrackType == null)
            {
                _logger.LogWarning($"IssueTrackType with ID: {id} not found.");
                return NotFound(new { message = "IssueTrackType not found." });
            }

            var issueTrackTypeDto = _mapper.Map<IssueTrackTypesDto>(issueTrackType);
            return Ok(issueTrackTypeDto);
        }

        // GET: api/common/issuetracktypes
        [HttpGet("issuetracktypes")]
        public async Task<ActionResult<IEnumerable<IssueTrackTypesDto>>> GetIssueTrackTypes(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null)
        {
            _logger.LogInformation("Fetching IssueTrackTypes with pagination and search options.");
            var issueTrackTypes = await _unitOfWork.IssueTrackTypesServices.GetAllIssueTrackTypesAsync(page, pageSize, searchTerm, filterCriteria);
            var totalIssueTrackTypeCount = await _unitOfWork.IssueTrackTypesServices.GetTotalIssueTrackTypeCountAsync(searchTerm,filterCriteria);

            var issueTrackTypeDtos = _mapper.Map<IEnumerable<IssueTrackTypesDto>>(issueTrackTypes);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalIssueTrackTypeCount,
                data = issueTrackTypeDtos
            });
        }

        // POST: api/common/issuetracktype
        [HttpPost("issuetracktype")]
        public async Task<ActionResult<IssueTrackTypesDto>> CreateIssueTrackType([FromBody] CreateIssueTrackTypesDto issueTrackTypeDto)
        {
            _logger.LogInformation("Creating a new IssueTrackType.");

            if (issueTrackTypeDto == null)
            {
                _logger.LogError("IssueTrackType cannot be null.");
                return BadRequest(new { message = "IssueTrackType cannot be null." });
            }

            // Check if an IssueTrackType already exists with the same name or code
            var exists = await _unitOfWork.IssueTrackTypesServices.CheckIssueTrackTypeExistsAsync(issueTrackTypeDto.Name);
            if (exists)
            {
                _logger.LogWarning("An IssueTrackType with the same name already exists.");
                return Conflict(new { message = "An IssueTrackType with the same name already exists." });
            }

            var issueTrackTypeEntity = _mapper.Map<IssueTrackTypes>(issueTrackTypeDto);

            await _unitOfWork.IssueTrackTypesServices.CreateIssueTrackTypeAsync(issueTrackTypeEntity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"IssueTrackType created successfully with ID: {issueTrackTypeEntity.Id}");

            var createdIssueTrackTypeDto = _mapper.Map<IssueTrackTypesDto>(issueTrackTypeEntity);
            return CreatedAtAction(nameof(GetIssueTrackTypeById), new { id = issueTrackTypeEntity.Id }, createdIssueTrackTypeDto);
        }

        // PUT: api/common/issuetracktype/{id}
        [HttpPut("issuetracktype/{id}")]
        public async Task<IActionResult> UpdateIssueTrackType(int id, [FromBody] UpdateIssueTrackTypesDto issueTrackTypeDto)
        {
            _logger.LogInformation($"Updating IssueTrackType with ID: {id}");

            // Fetch existing IssueTrackType from the database
            var existingIssueTrackType = await _unitOfWork.IssueTrackTypesServices.GetIssueTrackTypeByIdAsync(id);
            if (existingIssueTrackType == null)
            {
                _logger.LogWarning($"IssueTrackType with ID: {id} not found.");
                return NotFound(new { message = "IssueTrackType not found." });
            }

            // Map the updated data to the existing IssueTrackType
            _mapper.Map(issueTrackTypeDto, existingIssueTrackType);

            await _unitOfWork.IssueTrackTypesServices.UpdateIssueTrackTypeAsync(existingIssueTrackType);
            await _unitOfWork.SaveChangesAsync();

            var updatedIssueTrackTypeDto = _mapper.Map<IssueTrackTypesDto>(existingIssueTrackType);
            return Ok(new { message = "IssueTrackType updated successfully.", issueTrackType = updatedIssueTrackTypeDto });
        }

        // DELETE: api/common/issuetracktype/{id}
        [HttpDelete("issuetracktype/{id}")]
        public async Task<IActionResult> DeleteIssueTrackType(int id)
        {
            _logger.LogInformation($"Deleting IssueTrackType with ID: {id}");
            var issueTrackType = await _unitOfWork.IssueTrackTypesServices.GetIssueTrackTypeByIdAsync(id);
            if (issueTrackType == null)
            {
                _logger.LogWarning($"IssueTrackType with ID: {id} not found.");
                return NotFound(new { message = "IssueTrackType not found." });
            }

            await _unitOfWork.IssueTrackTypesServices.DeleteIssueTrackTypeAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"IssueTrackType with ID: {id} deleted successfully.");
            return Ok(new { message = "IssueTrackType deleted successfully." });
        }

        #endregion
    }
}
