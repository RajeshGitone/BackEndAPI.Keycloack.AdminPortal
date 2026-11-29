using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using Keycloak.ASPNet.Angular.Api.DTOS;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/")]
    [ApiController]
    public class StatusInfoController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<StatusInfoController> _logger;
        private readonly IMapper _mapper;

        public StatusInfoController(IUnitOfWork unitOfWork, ILogger<StatusInfoController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region StatusInfo Operations

        // GET: api/common/statusinfo/{id}
        [HttpGet("statusinfo/{id}")]
        public async Task<ActionResult<StatusInfoDto>> GetStatusInfoById(long id)
        {
            _logger.LogInformation($"Getting status info by ID: {id}");
            var statusInfo = await _unitOfWork.StatusInfoServices.GetStatusInfoByIdAsync(id);
            if (statusInfo == null)
            {
                _logger.LogWarning($"StatusInfo with ID: {id} not found.");
                return NotFound(new { message = "StatusInfo not found." });
            }

            var statusInfoDto = _mapper.Map<StatusInfoDto>(statusInfo);
            return Ok(statusInfoDto);
        }

        // GET: api/common/statusinfos
        [HttpGet("statusinfos")]
        public async Task<ActionResult<IEnumerable<StatusInfoDto>>> GetStatusInfos(
            int Page = 1,
            int PageSize = 10,
            string? searchTerm = null, 
            string? filterCriteria = null,
            StatusInfoSortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching status info with pagination and search options.");
            var statusInfos = await _unitOfWork.StatusInfoServices.GetAllStatusInfoAsync(Page, PageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.StatusInfoServices.GetTotalStatusInfoCountAsync(searchTerm,filterCriteria);

            var statusInfoDtos = _mapper.Map<IEnumerable<StatusInfoDto>>(statusInfos);

            return Ok(new
            {
                Page,
                PageSize,
                TotalRecords = totalCount,
                data = statusInfoDtos
            });
        }
        // GET: api/common/statusinfos/all
        [HttpGet("statusinfos/all")]
        public async Task<ActionResult<IEnumerable<StatusInfoDto>>> GetAllStatusInfosAsync()
        {
            _logger.LogInformation("Fetching all status info without pagination, search, or sort options.");

            // Get all status info from the service (no pagination, filters, or sorting)
            var statusInfos = await _unitOfWork.StatusInfoServices.GetAllStatusInfoAsync(1, int.MaxValue, null, null, null);

            // Map the StatusInfo entities to StatusInfoDto for the response
            var statusInfoDtos = _mapper.Map<IEnumerable<StatusInfoDto>>(statusInfos);

            return Ok(statusInfoDtos);
        }



        // POST: api/common/statusinfo
        [HttpPost("statusinfo")]
        public async Task<ActionResult<StatusInfoDto>> CreateStatusInfo([FromBody] CreateStatusInfoDto statusInfo)
        {
            _logger.LogInformation("Creating a new status info.");

            if (statusInfo == null)
            {
                _logger.LogError("StatusInfo cannot be null.");
                return BadRequest(new { message = "StatusInfo cannot be null." });
            }

            var statusInfoEntity = _mapper.Map<StatusInfo>(statusInfo);
            await _unitOfWork.StatusInfoServices.CreateStatusInfoAsync(statusInfoEntity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"StatusInfo created successfully with ID: {statusInfoEntity.StatusID}");

            var statusInfoDto = _mapper.Map<StatusInfoDto>(statusInfoEntity);
            return CreatedAtAction(nameof(GetStatusInfoById), new { id = statusInfoEntity.StatusID }, statusInfoDto);
        }

        // PUT: api/common/statusinfo/{id}
        [HttpPut("statusinfo/{id}")]
        public async Task<IActionResult> UpdateStatusInfo(long id, [FromBody] UpdateStatusInfoDto statusInfo)
        {
            _logger.LogInformation($"Updating status info with ID: {id}");

            var existingStatusInfo = await _unitOfWork.StatusInfoServices.GetStatusInfoByIdAsync(id);
            if (existingStatusInfo == null)
            {
                _logger.LogWarning($"StatusInfo with ID: {id} not found.");
                return NotFound(new { message = "StatusInfo not found." });
            }

            _mapper.Map(statusInfo, existingStatusInfo);
            await _unitOfWork.StatusInfoServices.UpdateStatusInfoAsync(existingStatusInfo);
            await _unitOfWork.SaveChangesAsync();

            var statusInfoDto = _mapper.Map<StatusInfoDto>(existingStatusInfo);
            return Ok(new { message = "StatusInfo updated successfully.", statusInfoDto });
        }

        // DELETE: api/common/statusinfo/{id}
        [HttpDelete("statusinfo/{id}")]
        public async Task<IActionResult> DeleteStatusInfo(long id)
        {
            _logger.LogInformation($"Deleting status info with ID: {id}");
            var statusInfo = await _unitOfWork.StatusInfoServices.GetStatusInfoByIdAsync(id);
            if (statusInfo == null)
            {
                _logger.LogWarning($"StatusInfo with ID: {id} not found.");
                return NotFound(new { message = "StatusInfo not found." });
            }

            await _unitOfWork.StatusInfoServices.DeleteStatusInfoAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"StatusInfo with ID: {id} deleted successfully.");
            return Ok(new { message = "StatusInfo deleted successfully." });
        }

        // POST: api/common/statusinfo/import
        [HttpPost("statusinfo/import")]
        public async Task<IActionResult> ImportStatusInfo(IFormFile file)
        {
            _logger.LogInformation("Importing status info from Excel file.");

            if (file == null || file.Length == 0)
            {
                _logger.LogError("No file uploaded.");
                return BadRequest(new { message = "No file uploaded." });
            }

            try
            {
                var response = await _unitOfWork.StatusInfoServices.ImportStatusInfoFromExcelAsync(file);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Status info imported successfully.");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error importing status info: {ex.Message}");
                if (ex.InnerException != null)
                {
                    _logger.LogError($"Inner exception: {ex.InnerException.Message}");
                }
                return StatusCode(500, new { message = "An error occurred while importing status info.", details = ex.Message });
            }
        }

        // GET: api/common/statusinfo/export
        [HttpGet("statusinfo/export")]
        public async Task<IActionResult> ExportStatusInfo()
        {
            _logger.LogInformation("Exporting status info to Excel file.");
            var fileContent = await _unitOfWork.StatusInfoServices.ExportStatusInfoToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "StatusInfo.xlsx");
        }

        #endregion
    }
}
