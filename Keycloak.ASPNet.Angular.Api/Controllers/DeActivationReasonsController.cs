using AutoMapper;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using Keycloak.ASPNet.Angular.Api.DTOS;
using Keycloak.ASPNet.Angular.Api.DTOs.DeActivationReasonDTO;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/common")]
    [ApiController]
    public class DeActivationReasonsController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeActivationReasonsController> _logger;
        private readonly IMapper _mapper;

        public DeActivationReasonsController(IUnitOfWork unitOfWork, ILogger<DeActivationReasonsController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region DeActivationReason Operations

        // GET: api/common/deactivationreason/{id}
        [HttpGet("deactivationreason/{id}")]
        public async Task<ActionResult<DeActivationReasonDto>> GetDeActivationReasonById(int id)
        {
            _logger.LogInformation($"Getting DeActivationReason by ID: {id}");
            var deActivationReason = await _unitOfWork.DeActivationReasonsServices.GetDeActivationReasonByIdAsync(id);
            if (deActivationReason == null)
            {
                _logger.LogWarning($"DeActivationReason with ID: {id} not found.");
                return NotFound(new { message = "DeActivationReason not found." });
            }

            var deActivationReasonDto = _mapper.Map<DeActivationReasonDto>(deActivationReason);
            return Ok(deActivationReasonDto);
        }

        // GET: api/common/deactivationreasons
        [HttpGet("deactivationreasons")]
        public async Task<ActionResult<IEnumerable<DeActivationReasonDto>>> GetDeActivationReasons(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null)
        {
            _logger.LogInformation("Fetching DeActivationReasons with pagination and search options.");
            var deActivationReasons = await _unitOfWork.DeActivationReasonsServices.GetAllDeActivationReasonsAsync(page, pageSize, searchTerm, filterCriteria);
            var totalDeActivationReasonCount = await _unitOfWork.DeActivationReasonsServices.GetTotalDeActivationReasonCountAsync(searchTerm,filterCriteria);

            var deActivationReasonDtos = _mapper.Map<IEnumerable<DeActivationReasonDto>>(deActivationReasons);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalDeActivationReasonCount,
                data = deActivationReasonDtos
            });
        }

        // POST: api/common/deactivationreason
        [HttpPost("deactivationreason")]
        public async Task<ActionResult<DeActivationReasonDto>> CreateDeActivationReason([FromBody] CreateDeActivationReasonDto deActivationReasonDto)
        {
            _logger.LogInformation("Creating a new DeActivationReason.");

            if (deActivationReasonDto == null)
            {
                _logger.LogError("DeActivationReason cannot be null.");
                return BadRequest(new { message = "DeActivationReason cannot be null." });
            }

            // Check if a DeActivationReason already exists with the same description
            var exists = await _unitOfWork.DeActivationReasonsServices.CheckDeActivationReasonExistsAsync(deActivationReasonDto.Description, deActivationReasonDto.CityId);
            if (exists)
            {
                _logger.LogWarning("A DeActivationReason with the same description and CityId already exists.");
                return Conflict(new { message = "A DeActivationReason with the same description and CityId already exists." });
            }

            var deActivationReasonEntity = _mapper.Map<DeActivationReasons>(deActivationReasonDto);

            await _unitOfWork.DeActivationReasonsServices.CreateDeActivationReasonAsync(deActivationReasonEntity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"DeActivationReason created successfully with ID: {deActivationReasonEntity.Id}");

            var createdDeActivationReasonDto = _mapper.Map<DeActivationReasonDto>(deActivationReasonEntity);
            return CreatedAtAction(nameof(GetDeActivationReasonById), new { id = deActivationReasonEntity.Id }, createdDeActivationReasonDto);
        }

        // PUT: api/common/deactivationreason/{id}
        [HttpPut("deactivationreason/{id}")]
        public async Task<IActionResult> UpdateDeActivationReason(int id, [FromBody] UpdateDeActivationReasonDto deActivationReasonDto)
        {
            _logger.LogInformation($"Updating DeActivationReason with ID: {id}");

            // Fetch existing DeActivationReason from the database
            var existingDeActivationReason = await _unitOfWork.DeActivationReasonsServices.GetDeActivationReasonByIdAsync(id);
            if (existingDeActivationReason == null)
            {
                _logger.LogWarning($"DeActivationReason with ID: {id} not found.");
                return NotFound(new { message = "DeActivationReason not found." });
            }

            // Map the updated data to the existing DeActivationReason
            _mapper.Map(deActivationReasonDto, existingDeActivationReason);

            await _unitOfWork.DeActivationReasonsServices.UpdateDeActivationReasonAsync(existingDeActivationReason);
            await _unitOfWork.SaveChangesAsync();

            var updatedDeActivationReasonDto = _mapper.Map<DeActivationReasonDto>(existingDeActivationReason);
            return Ok(new { message = "DeActivationReason updated successfully.", deActivationReason = updatedDeActivationReasonDto });
        }

        // DELETE: api/common/deactivationreason/{id}
        [HttpDelete("deactivationreason/{id}")]
        public async Task<IActionResult> DeleteDeActivationReason(int id)
        {
            _logger.LogInformation($"Deleting DeActivationReason with ID: {id}");
            var deActivationReason = await _unitOfWork.DeActivationReasonsServices.GetDeActivationReasonByIdAsync(id);
            if (deActivationReason == null)
            {
                _logger.LogWarning($"DeActivationReason with ID: {id} not found.");
                return NotFound(new { message = "DeActivationReason not found." });
            }

            await _unitOfWork.DeActivationReasonsServices.DeleteDeActivationReasonAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"DeActivationReason with ID: {id} deleted successfully.");
            return Ok(new { message = "DeActivationReason deleted successfully." });
        }

        #endregion
    }
}
