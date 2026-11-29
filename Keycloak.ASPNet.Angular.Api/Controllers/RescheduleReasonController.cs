using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Keycloak.ASPNet.Angular.Api.DTOs.RescheduleReasonDTO;
using Keycloak.ASPNet.Angular.Api.Models.DTOs;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    public class RescheduleReasonController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RescheduleReasonController> _logger;
        private readonly IMapper _mapper;

        public RescheduleReasonController(IUnitOfWork unitOfWork, ILogger<RescheduleReasonController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region RescheduleReason Operations

        // GET: api/common/reschedulereason/{id}
        [HttpGet("reschedulereason/{id}")]
        public async Task<ActionResult<RescheduleReasonDto>> GetRescheduleReasonById(int id)
        {
            _logger.LogInformation($"Getting reschedule reason by ID: {id}");
            var rescheduleReason = await _unitOfWork.RescheduleReasonServices.GetRescheduleReasonByIdAsync(id);
            if (rescheduleReason == null)
            {
                _logger.LogWarning($"RescheduleReason with ID: {id} not found.");
                return NotFound(new { message = "RescheduleReason not found." });
            }

            var rescheduleReasonDto = _mapper.Map<RescheduleReasonDto>(rescheduleReason);
            return Ok(rescheduleReasonDto);
        }

        // GET: api/common/reschedulereasons
        [HttpGet("GetAllRescheduleReasons")]
        public async Task<ActionResult<IEnumerable<RescheduleReasonDto>>> GetRescheduleReasons(
            int pageNumber = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null)
        {
            _logger.LogInformation("Fetching reschedule reasons with pagination and search options.");
            var rescheduleReasons = await _unitOfWork.RescheduleReasonServices.GetAllRescheduleReasonsAsync(pageNumber, pageSize, searchTerm, filterCriteria);
            var totalRescheduleReasonCount = await _unitOfWork.RescheduleReasonServices.GetTotalRescheduleReasonCountAsync(searchTerm,filterCriteria);

            var rescheduleReasonDtos = _mapper.Map<IEnumerable<RescheduleReasonDto>>(rescheduleReasons);

            return Ok(new
            {
                pageNumber,
                pageSize,
                TotalRecords = totalRescheduleReasonCount,
                data = rescheduleReasonDtos
            });
        }

        // GET: api/common/reschedulereasons (no pagination)
        [HttpGet("RescheduleReasons")]
        public async Task<ActionResult<IEnumerable<RescheduleReasonDto>>> GetRescheduleReasons()
        {
            _logger.LogInformation("Fetching all reschedule reasons.");
            var rescheduleReasons = await _unitOfWork.RescheduleReasonServices.GetRescheduleReasonsAsync();
            var rescheduleReasonDtos = _mapper.Map<IEnumerable<RescheduleReasonDto>>(rescheduleReasons);

            return Ok(new
            {
                data = rescheduleReasonDtos
            });
        }

        // POST: api/common/reschedulereason
        [HttpPost("reschedulereason")]
        public async Task<ActionResult<RescheduleReasonDto>> CreateRescheduleReason([FromBody] CreateRescheduleReasonDto rescheduleReasonDto)
        {
            _logger.LogInformation("Creating a new reschedule reason.");

            if (rescheduleReasonDto == null)
            {
                _logger.LogError("RescheduleReason cannot be null.");
                return BadRequest(new { message = "RescheduleReason cannot be null." });
            }

            // Use a dummy value for excludedId as we are creating a new record
            int excludedId = 0; // Default value, as there is no existing record to exclude

            // Check if a reschedule reason already exists with the same description
            var exists = await _unitOfWork.RescheduleReasonServices.CheckRescheduleReasonExistsAsync(rescheduleReasonDto.Description, excludedId);
            if (exists)
            {
                _logger.LogWarning("A reschedule reason with the same description already exists.");
                return Conflict(new { message = "A reschedule reason with the same description already exists." });
            }

            var rescheduleReasonEntity = _mapper.Map<RescheduleReason>(rescheduleReasonDto);

            await _unitOfWork.RescheduleReasonServices.CreateRescheduleReasonAsync(rescheduleReasonEntity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"RescheduleReason created successfully with ID: {rescheduleReasonEntity.LineId}");

            var createdRescheduleReasonDto = _mapper.Map<RescheduleReasonDto>(rescheduleReasonEntity);
            return CreatedAtAction(nameof(GetRescheduleReasonById), new { id = rescheduleReasonEntity.LineId }, createdRescheduleReasonDto);
        }

        // PUT: api/common/reschedulereason/{id}
        [HttpPut("reschedulereason/{id}")]
        public async Task<IActionResult> UpdateRescheduleReason(int id, [FromBody] UpdateRescheduleReasonDto rescheduleReasonDto)
        {
            _logger.LogInformation($"Updating reschedule reason with ID: {id}");

            var existingRescheduleReason = await _unitOfWork.RescheduleReasonServices.GetRescheduleReasonByIdAsync(id);
            if (existingRescheduleReason == null)
            {
                _logger.LogWarning($"RescheduleReason with ID: {id} not found.");
                return NotFound(new { message = "RescheduleReason not found." });
            }

            _mapper.Map(rescheduleReasonDto, existingRescheduleReason);

            await _unitOfWork.RescheduleReasonServices.UpdateRescheduleReasonAsync(existingRescheduleReason);
            await _unitOfWork.SaveChangesAsync();

            var updatedRescheduleReasonDto = _mapper.Map<RescheduleReasonDto>(existingRescheduleReason);
            return Ok(new { message = "RescheduleReason updated successfully.", rescheduleReasonDto = updatedRescheduleReasonDto });
        }

        // DELETE: api/common/reschedulereason/{id}
        [HttpDelete("reschedulereason/{id}")]
        public async Task<IActionResult> DeleteRescheduleReason(int id)
        {
            _logger.LogInformation($"Deleting reschedule reason with ID: {id}");
            var rescheduleReason = await _unitOfWork.RescheduleReasonServices.GetRescheduleReasonByIdAsync(id);
            if (rescheduleReason == null)
            {
                _logger.LogWarning($"RescheduleReason with ID: {id} not found.");
                return NotFound(new { message = "RescheduleReason not found." });
            }

            await _unitOfWork.RescheduleReasonServices.DeleteRescheduleReasonAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"RescheduleReason with ID: {id} deleted successfully.");
            return Ok(new { message = "RescheduleReason deleted successfully." });
        }

        // POST: api/common/reschedulereason/import
        [HttpPost("reschedulereason/import")]
        public async Task<IActionResult> ImportRescheduleReasons(IFormFile file)
        {
            _logger.LogInformation("Importing reschedule reasons from Excel file.");

            if (file == null || file.Length == 0)
            {
                _logger.LogError("No file uploaded.");
                return BadRequest(new { message = "No file uploaded." });
            }

            try
            {
                var response = await _unitOfWork.RescheduleReasonServices.ImportRescheduleReasonsFromExcelAsync(file);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("RescheduleReasons imported successfully.");
                return Ok(response); // Return detailed import response
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error importing reschedule reasons: {ex.Message}");
                if (ex.InnerException != null)
                {
                    _logger.LogError($"Inner exception: {ex.InnerException.Message}");
                }
                return StatusCode(500, new { message = "An error occurred while importing reschedule reasons.", details = ex.Message });
            }
        }

        // GET: api/common/reschedulereason/export
        [HttpGet("reschedulereason/export")]
        public async Task<IActionResult> ExportRescheduleReasons()
        {
            _logger.LogInformation("Exporting reschedule reasons to Excel file.");
            var fileContent = await _unitOfWork.RescheduleReasonServices.ExportRescheduleReasonsToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "RescheduleReasons.xlsx");
        }

        #endregion
    }
}
