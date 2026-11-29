using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RejectedreasonsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RejectedreasonsController> _logger;
        private readonly IMapper _mapper;

        public RejectedreasonsController(IUnitOfWork unitOfWork, ILogger<RejectedreasonsController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region Rejected Reasons Operations

        // GET: api/common/rejectedreasons/{id}
        [HttpGet("Rejectedreasons/{id}")]
        public async Task<ActionResult<Rejectedreasons>> GetRejectedReasonById(int id)
        {
            _logger.LogInformation($"Getting rejected reason by ID: {id}");
            var rejectedReason = await _unitOfWork.RejectedReasonsServices.GetRejectedReasonByIdAsync(id);
            if (rejectedReason == null)
            {
                _logger.LogWarning($"Rejected reason with ID: {id} not found.");
                return NotFound(new { message = "Rejected reason not found." });
            }

            var rejectedReasonsDto = _mapper.Map<Rejectedreasons>(rejectedReason);
            return Ok(rejectedReasonsDto);
        }

        // GET: api/common/rejectedreasons
        [HttpGet("RejectedreasonsPagination")]
        public async Task<ActionResult<IEnumerable<Rejectedreasons>>> GetRejectedReasons(
            int pageNumber = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null)
        {
            _logger.LogInformation("Fetching rejected reasons with pagination and search options.");
            var rejectedReasons = await _unitOfWork.RejectedReasonsServices.GetAllRejectedReasonsAsync(pageNumber, pageSize, searchTerm, filterCriteria);
            var totalRejectedReasonCount = await _unitOfWork.RejectedReasonsServices.GetTotalRejectedReasonCountAsync(searchTerm,filterCriteria);

            var rejectedReasonsDtos = _mapper.Map<IEnumerable<Rejectedreasons>>(rejectedReasons);

            return Ok(new
            {
                pageNumber,
                pageSize,
                totalRecords = totalRejectedReasonCount,
                data = rejectedReasonsDtos
            });
        }

        // POST: api/common/rejectedreason
        [HttpPost("Rejectedreasons")]
        public async Task<ActionResult<Rejectedreasons>> CreateRejectedReason([FromBody] CreateRejectedReasonsDto rejectedReasonDto)
        {
            _logger.LogInformation("Creating a new rejected reason.");

            if (rejectedReasonDto == null)
            {
                _logger.LogError("Rejected reason cannot be null.");
                return BadRequest(new { message = "Rejected reason cannot be null." });
            }

            // Check if a rejected reason already exists with the same category and description
            var exists = await _unitOfWork.RejectedReasonsServices.CheckRejectedReasonExistsAsync(rejectedReasonDto.Category, rejectedReasonDto.Description);
            if (exists)
            {
                _logger.LogWarning("A rejected reason with the same category and description already exists.");
                return Conflict(new { message = "A rejected reason with the same category and description already exists." });
            }

            // Map the DTO to the entity
            var rejectedReasonEntity = _mapper.Map<Rejectedreasons>(rejectedReasonDto);

            // Don't set the LineID as it should be auto-generated
            rejectedReasonEntity.LineID = 0;  // Ensure that LineID is 0 or null for the database to auto-generate it

            // Save the new rejected reason to the database
            await _unitOfWork.RejectedReasonsServices.CreateRejectedReasonAsync(rejectedReasonEntity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Rejected reason created successfully with ID: {rejectedReasonEntity.LineID}");

            // Map the created entity back to a DTO for the response
            var createdRejectedReasonDto = _mapper.Map<Rejectedreasons>(rejectedReasonEntity);
            return CreatedAtAction(nameof(GetRejectedReasonById), new { id = rejectedReasonEntity.LineID }, createdRejectedReasonDto);
        }

        // PUT: api/common/rejectedreason/{id}
        [HttpPut("Rejectedreasons/{id}")]
        public async Task<IActionResult> UpdateRejectedReason(int id, [FromBody] UpdateRejectedReasonsDto rejectedReasonDto)
        {
            _logger.LogInformation($"Updating rejected reason with ID: {id}");

            // Fetch existing rejected reason from the database
            var existingRejectedReason = await _unitOfWork.RejectedReasonsServices.GetRejectedReasonByIdAsync(id);
            if (existingRejectedReason == null)
            {
                _logger.LogWarning($"Rejected reason with ID: {id} not found.");
                return NotFound(new { message = "Rejected reason not found." });
            }

            // Check for duplicates (same category and description)
            var duplicateExists = await _unitOfWork.RejectedReasonsServices.CheckRejectedReasonExistsAsync(rejectedReasonDto.Category, rejectedReasonDto.Description);
            if (duplicateExists && existingRejectedReason.LineID != id) // Ignore the current record being updated
            {
                _logger.LogWarning("A rejected reason with the same category and description already exists.");
                return Conflict(new { message = "A rejected reason with the same category and description already exists." });
            }

            // Map the updated data to the existing rejected reason
            _mapper.Map(rejectedReasonDto, existingRejectedReason);

            // Ensure the primary key (LineID) is not modified
            existingRejectedReason.LineID = id;

            await _unitOfWork.RejectedReasonsServices.UpdateRejectedReasonAsync(existingRejectedReason);
            await _unitOfWork.SaveChangesAsync();

            var rejectedReasonDtoResult = _mapper.Map<Rejectedreasons>(existingRejectedReason);
            return Ok(new { message = "Rejected reason updated successfully.", rejectedReasonDto = rejectedReasonDtoResult });
        }

        // DELETE: api/common/rejectedreason/{id}
        [HttpDelete("Rejectedreasons/{id}")]
        public async Task<IActionResult> DeleteRejectedReason(int id)
        {
            _logger.LogInformation($"Deleting rejected reason with ID: {id}");

            var rejectedReason = await _unitOfWork.RejectedReasonsServices.GetRejectedReasonByIdAsync(id);
            if (rejectedReason == null)
            {
                _logger.LogWarning($"Rejected reason with ID: {id} not found.");
                return NotFound(new { message = "Rejected reason not found." });
            }

            await _unitOfWork.RejectedReasonsServices.DeleteRejectedReasonAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Rejected reason with ID: {id} deleted successfully.");
            return Ok(new { message = "Rejected reason deleted successfully." });
        }

        #endregion
    }
}
