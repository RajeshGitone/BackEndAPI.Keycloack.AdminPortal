using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.Extensions.Logging;
using Keycloak.ASPNet.Angular.Api.DTOS;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/common")]
    [ApiController]
    public class SmartSortRoleController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<SmartSortRoleController> _logger;
        private readonly IMapper _mapper;

        public SmartSortRoleController(IUnitOfWork unitOfWork, ILogger<SmartSortRoleController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region SmartSortRole Operations

        // GET: api/common/smartsortrole/{id}
        [HttpGet("smartsortrole/{id}")]
        public async Task<ActionResult<SmartSortRolesDto>> GetSmartSortRoleById(int id)
        {
            _logger.LogInformation($"Getting SmartSortRole by ID: {id}");
            var smartSortRole = await _unitOfWork.SmartSortRoleServices.GetSmartSortRoleByIdAsync(id);
            if (smartSortRole == null)
            {
                _logger.LogWarning($"SmartSortRole with ID: {id} not found.");
                return NotFound(new { message = "SmartSortRole not found." });
            }

            var smartSortRoleDto = _mapper.Map<SmartSortRolesDto>(smartSortRole);
            return Ok(smartSortRoleDto);
        }

        // GET: api/common/smartsortroles
        [HttpGet("smartsortroles")]
        public async Task<ActionResult<IEnumerable<SmartSortRolesDto>>> GetSmartSortRoles(
            int Page = 1,
            int PageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null)
        {
            _logger.LogInformation("Fetching SmartSortRoles with pagination and search options.");
            var smartSortRoles = await _unitOfWork.SmartSortRoleServices.GetAllSmartSortRolesAsync(Page, PageSize, searchTerm, filterCriteria);
            var totalSmartSortRoleCount = await _unitOfWork.SmartSortRoleServices.GetTotalSmartSortRoleCountAsync(searchTerm,filterCriteria);

            var smartSortRoleDtos = _mapper.Map<IEnumerable<SmartSortRolesDto>>(smartSortRoles);

            return Ok(new
            {
                Page,
                PageSize,
                TotalRecords = totalSmartSortRoleCount,
                data = smartSortRoleDtos
            });
        }

        // GET: api/common/smartsortroles/all
        [HttpGet("smartsortroles/all")]
        public async Task<ActionResult<IEnumerable<SmartSortRolesDto>>> GetAllSmartSortRolesAsync()
        {
            _logger.LogInformation("Fetching all SmartSortRoles without pagination, search, or sort options.");

            // Get all SmartSortRoles from the service (no pagination, filters, or sorting)
            var smartSortRoles = await _unitOfWork.SmartSortRoleServices.GetAllSmartSortRolesAsync(1, int.MaxValue, null, null);

            // Map the SmartSortRoles entities to SmartSortRolesDto for the response
            var smartSortRolesDtos = _mapper.Map<IEnumerable<SmartSortRolesDto>>(smartSortRoles);

            return Ok(smartSortRolesDtos);
        }


        // POST: api/common/smartsortrole
        [HttpPost("smartsortrole")]
        public async Task<ActionResult<SmartSortRolesDto>> CreateSmartSortRole([FromBody] CreateSmartSortRoleDto smartSortRoleDto)
        {
            _logger.LogInformation("Creating a new SmartSortRole.");

            if (smartSortRoleDto == null)
            {
                _logger.LogError("SmartSortRole cannot be null.");
                return BadRequest(new { message = "SmartSortRole cannot be null." });
            }

            // Check if a SmartSortRole already exists with the same RoleName
            var exists = await _unitOfWork.SmartSortRoleServices.CheckSmartSortRoleExistsAsync(smartSortRoleDto.ReqSubType, smartSortRoleDto.CityId);
            if (exists)
            {
                _logger.LogWarning("A SmartSortRole with the same role name already exists.");
                return Conflict(new { message = "A SmartSortRole with the same role name already exists." });
            }

            var smartSortRoleEntity = _mapper.Map<SmartSort_Roles>(smartSortRoleDto);

            await _unitOfWork.SmartSortRoleServices.CreateSmartSortRoleAsync(smartSortRoleEntity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"SmartSortRole created successfully with ID: {smartSortRoleEntity.Id}");

            var createdSmartSortRoleDto = _mapper.Map<SmartSortRolesDto>(smartSortRoleEntity);
            return CreatedAtAction(nameof(GetSmartSortRoleById), new { id = smartSortRoleEntity.Id }, createdSmartSortRoleDto);
        }

        // PUT: api/common/smartsortrole/{id}
[HttpPut("smartsortrole/{id}")]
public async Task<IActionResult> UpdateSmartSortRole(int id, [FromBody] UpdateSmartSortRoleDto smartSortRoleDto)
{
    _logger.LogInformation($"Updating SmartSortRole with ID: {id}");

    // Check if the role already exists with the same ReqSubType and CityId, but skip if updating the same role
    var existingRole = await _unitOfWork.SmartSortRoleServices.GetSmartSortRoleByIdAsync(id);

    if (existingRole != null)
    {
        // Check if another role with the same ReqSubType and CityId already exists, but not the one being updated
        var exists = await _unitOfWork.SmartSortRoleServices.CheckSmartSortRoleExistsAsync(
            smartSortRoleDto.ReqSubType, 
            smartSortRoleDto.CityId);

        // If a conflict exists, return Conflict
        if (exists && existingRole.ReqSubType != smartSortRoleDto.ReqSubType && existingRole.CityId != smartSortRoleDto.CityId)
        {
            _logger.LogWarning("A SmartSortRole with the same ReqSubType and CityId already exists.");
            return Conflict(new { message = "A SmartSortRole with the same ReqSubType and CityId already exists." });
        }
    }

    // Map the DTO to the existing role entity
    _mapper.Map(smartSortRoleDto, existingRole);

    // Update the existing role
    await _unitOfWork.SmartSortRoleServices.UpdateSmartSortRoleAsync(existingRole);
    await _unitOfWork.SaveChangesAsync();

    _logger.LogInformation($"SmartSortRole updated successfully with ID: {existingRole.Id}");

    // Return OK response with the updated SmartSortRole data
    var updatedSmartSortRoleDto = _mapper.Map<SmartSortRolesDto>(existingRole);
    return Ok(updatedSmartSortRoleDto);
}




        // DELETE: api/common/smartsortrole/{id}
        [HttpDelete("smartsortrole/{id}")]
        public async Task<IActionResult> DeleteSmartSortRole(int id)
        {
            _logger.LogInformation($"Deleting SmartSortRole with ID: {id}");
            var smartSortRole = await _unitOfWork.SmartSortRoleServices.GetSmartSortRoleByIdAsync(id);
            if (smartSortRole == null)
            {
                _logger.LogWarning($"SmartSortRole with ID: {id} not found.");
                return NotFound(new { message = "SmartSortRole not found." });
            }

            await _unitOfWork.SmartSortRoleServices.DeleteSmartSortRoleAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"SmartSortRole with ID: {id} deleted successfully.");
            return Ok(new { message = "SmartSortRole deleted successfully." });
        }

        #endregion
    }
}
