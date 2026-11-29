using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.DTOs.RequestTypeCityDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.RoleRequestTypeMappingDTO;
using Keycloak.ASPNet.Angular.Api.DTOS;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class RoleRequestTypeMappingController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RoleRequestTypeMappingController> _logger;
        private readonly IMapper _mapper;

        public RoleRequestTypeMappingController(IUnitOfWork unitOfWork,ILogger<RoleRequestTypeMappingController> logger,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoleRequestTypeMappingDto>>> GetRoleRequestTypeMappingsPaginationAsync(
            int page=1,
            int pageSize=15,
            string? searchTerm = null,  // Optional search term for global search
            string? filterCriteria = null, // Optional filter criteria
            RoleRequestTypeMappingSortOption? sortOption = null
            )
        {
            _logger.LogInformation($"Fetching RoleRequestTypeMapping with pagination, search, and sorting options.");
            var roleTypeMapping = await _unitOfWork.RoleRequestTypeMappingsServices.GetRoleRequestTypeMappingsPaginationAsync(page,pageSize,searchTerm,filterCriteria,sortOption);
            var totalCount = await _unitOfWork.RoleRequestTypeMappingsServices.GetTotalRoleRequestTypeMappingCountAsync(searchTerm,filterCriteria);

            var resultDto = _mapper.Map<IEnumerable<RoleRequestTypeMappingDto>>(roleTypeMapping);
            return Ok(new
            {
                page,
                pageSize,
                TotalRecords = totalCount,
                data = resultDto
            });
        }

        // Get a RequestTypeCity by ID
        [HttpGet("GetRoleRequestTypeMappingById")]
        public async Task<ActionResult<Role_RequestTypeMappings>> GetRoleRequestTypeMappingById(int Id)
        {
            _logger.LogInformation($"Gettting Role_RequestTypeMappings by Id: {Id}");
            var roleRequestType = await _unitOfWork.RoleRequestTypeMappingsServices.GetRoleRequestTypeMappingByIdAsync(Id);
            if (roleRequestType == null)
            {
                _logger.LogWarning($"Role_RequestTypeMappings with ID: {Id} not found.");
                return NotFound(new { message = "Role_RequestTypeMappings not found" });
            }

            var roleRequestTypeDto = _mapper.Map<RoleRequestTypeMappingDto>(roleRequestType);
            return Ok(roleRequestTypeDto);
        }

        // GET: api/common/RoleRequestTypeMapping (no pagination)
        [HttpGet("RoleRequestTypeMapping/all")]
        public async Task<ActionResult<IEnumerable<RoleRequestTypeMappingDto>>> GetRoleRequestTypeMappings()
        {
            _logger.LogInformation($"Fetching all RoleRequestTypeMapping");
            var roleRequestTypeMapping = await _unitOfWork.RoleRequestTypeMappingsServices.GetRoleRequestTypeMappingsAsync();
            var roleRequestTypeMappingdto = _mapper.Map<IEnumerable<RoleRequestTypeMappingDto>>(roleRequestTypeMapping);
            return Ok(roleRequestTypeMappingdto);
        }

        // POST: api/common/RequestTypeCity
        [HttpPost("CreateRoleRequestTypeMapping")]
        public async Task<ActionResult<RoleRequestTypeMappingDto>> CreateRoleRequestTypeMapping([FromBody] CreateRoleRequestTypeMappingDto roleRequestTypeMappingDto)
        {
            _logger.LogInformation("Creating a new RequestTypeCity.");

            if (roleRequestTypeMappingDto == null)
            {
                _logger.LogError("RoleRequestTypeMapping cannot be null.");
                return BadRequest(new { message = "RoleRequestTypeMapping cannot be null." });
            }

            //Check Smortsort_roles id exit or not
            var existsSmartsortRole = await _unitOfWork.SmartSortRoleServices.GetSmartSortRoleByIdAsync(roleRequestTypeMappingDto.SmartSortRoleId);
            if (existsSmartsortRole == null)
            {
                _logger.LogWarning($"SmartSort_Roles id not exists.");
                return NotFound(new { message = "SmartSort_Roles id not exists." });
            }

            //Check RequestTypeCity id exit or not
            var existsRequestTypeCity = await _unitOfWork.RequestTypeCityServices.GetRequestTypeCityByIdAsync(roleRequestTypeMappingDto.RequestTypeCityId);
            if (existsRequestTypeCity == null)
            {
                _logger.LogWarning($"RequestTypeCity id not exists.");
                return NotFound(new { message = "RequestTypeCity id not exists." });
            }

            var roleRequestTypeMapping = _mapper.Map<Role_RequestTypeMappings>(roleRequestTypeMappingDto);
            await _unitOfWork.RoleRequestTypeMappingsServices.CreateRoleRequestTypeMappingAsync(roleRequestTypeMapping);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"RoleRequestTypeMapping created successfully with ID: {roleRequestTypeMapping.Id}");
            var resultDto = _mapper.Map<RoleRequestTypeMappingDto>(roleRequestTypeMapping);
            return CreatedAtAction(nameof(GetRoleRequestTypeMappingById), new { id = roleRequestTypeMapping.Id }, resultDto);
        }

        //PUT: api/common/RoleRequestTypeMapping/{Id}
        [HttpPut("UpdateRoleRequestTypeMapping/{Id}")]
        public async Task<IActionResult> UpdateRoleRequestTypeMapping(int Id, [FromBody] UpdateRoleRequestTypeMappingDto roleRequestTypeMappingDto)
        {
            _logger.LogInformation($"Updating RoleRequestTypeMapping with id: {Id}");
            var exitingRoleRequestTypeMapping = await _unitOfWork.RoleRequestTypeMappingsServices.GetRoleRequestTypeMappingByIdAsync(Id);
            if (exitingRoleRequestTypeMapping == null)
            {
                _logger.LogInformation($"RoleRequestTypeMapping id not found");
                return BadRequest(new { message = "RoleRequestTypeMapping data not found" });
            }

            //Check Smortsort_roles id exit or not
            var existsSmartsortRole = await _unitOfWork.SmartSortRoleServices.GetSmartSortRoleByIdAsync(roleRequestTypeMappingDto.SmartSortRoleId);
            if (existsSmartsortRole == null)
            {
                _logger.LogWarning($"SmartSort_Roles id not exists.");
                return NotFound(new { message = "SmartSort_Roles id not exists." });
            }

            //Check RequestTypeCity id exit or not
            var existsRequestTypeCity = await _unitOfWork.RequestTypeCityServices.GetRequestTypeCityByIdAsync(roleRequestTypeMappingDto.RequestTypeCityId);
            if (existsRequestTypeCity == null)
            {
                _logger.LogWarning($"RequestTypeCity id not exists.");
                return NotFound(new { message = "RequestTypeCity id not exists." });
            }

            _mapper.Map(roleRequestTypeMappingDto, exitingRoleRequestTypeMapping);
            await _unitOfWork.RoleRequestTypeMappingsServices.UpdateRoleRequestTypeMappingAsync(exitingRoleRequestTypeMapping);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<RoleRequestTypeMappingDto>(exitingRoleRequestTypeMapping);
            return Ok(new { message = "RoleRequestTypeMapping updated successfully", data = resultDto });
        }

        // Delete a RoleRequestTypeMapping
        [HttpDelete]
        [Route("DeleteRoleRequestTypeMapping/{Id}")]
        public async Task<ActionResult> DeleteRoleRequestTypeMapping(int Id)
        {
            var roleRequestTypeMapping = await _unitOfWork.RoleRequestTypeMappingsServices.GetRoleRequestTypeMappingByIdAsync(Id);
            if (roleRequestTypeMapping == null)
            {
                return NotFound();
            }

            await _unitOfWork.RoleRequestTypeMappingsServices.DeleteRoleRequestTypeMappingAsync(roleRequestTypeMapping);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"RoleRequestTypeMapping with ID: {Id} deleted successfully.");
            return Ok(new { message = "RoleRequestTypeMapping deleted successfully." });
        }

        [HttpGet("ExportRoleRequestTypeMappingsToExcel/export")]
        public async Task<IActionResult> ExportRoleRequestTypeMappingsToExcel()
        {
            _logger.LogInformation("Exporting RoleRequestTypeMappings to Excel file.");
            var fileContent = await _unitOfWork.RoleRequestTypeMappingsServices.ExportRoleRequestTypeMappingsToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "RoleRequestTypeMappings.xlsx");
        }
    }
}
