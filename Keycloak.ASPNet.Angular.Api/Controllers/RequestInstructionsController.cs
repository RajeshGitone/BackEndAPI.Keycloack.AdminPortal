using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOS;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/common")]
    [ApiController]
    public class RequestInstructionsController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RequestInstructionsController> _logger;
        private readonly IMapper _mapper;

        public RequestInstructionsController(IUnitOfWork unitOfWork, ILogger<RequestInstructionsController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region RequestInstructions Operations

        // GET: api/common/requestinstruction/{id}
        [HttpGet("requestinstruction/{id}")]
        public async Task<ActionResult<RequestInstructionsDto>> GetRequestInstructionById(int id)
        {
            _logger.LogInformation($"Getting RequestInstruction by ID: {id}");
            var requestInstruction = await _unitOfWork.RequestInstructionsServices.GetRequestInstructionByIdAsync(id);
            if (requestInstruction == null)
            {
                _logger.LogWarning($"RequestInstruction with ID: {id} not found.");
                return NotFound(new { message = "RequestInstruction not found." });
            }

            var requestInstructionDto = _mapper.Map<RequestInstructionsDto>(requestInstruction);
            return Ok(requestInstructionDto);
        }

        // GET: api/common/requestinstructions
        [HttpGet("requestinstructions")]
        public async Task<ActionResult<IEnumerable<RequestInstructionsDto>>> GetRequestInstructions(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null)
        {
            _logger.LogInformation("Fetching RequestInstructions with pagination and search options.");
            var requestInstructions = await _unitOfWork.RequestInstructionsServices.GetAllRequestInstructionsAsync(page, pageSize, searchTerm, filterCriteria);
            var totalRequestInstructionCount = await _unitOfWork.RequestInstructionsServices.GetTotalRequestInstructionCountAsync(searchTerm,filterCriteria);

            var requestInstructionDtos = _mapper.Map<IEnumerable<RequestInstructionsDto>>(requestInstructions);

            return Ok(new
            {
                page,
                pageSize,
                TotalRecords = totalRequestInstructionCount,
                data = requestInstructionDtos
            });
        }

        // POST: api/common/requestinstruction
        [HttpPost("requestinstruction")]
        public async Task<ActionResult<RequestInstructionsDto>> CreateRequestInstruction([FromBody] CreateRequestInstructionsDto requestInstructionDto)
        {
            _logger.LogInformation("Creating a new RequestInstruction.");

            if (requestInstructionDto == null)
            {
                _logger.LogError("RequestInstruction cannot be null.");
                return BadRequest(new { message = "RequestInstruction cannot be null." });
            }

            // Check if a RequestInstruction already exists with the same description
            var exists = await _unitOfWork.RequestInstructionsServices.CheckRequestInstructionExistsAsync(requestInstructionDto.Description);
            if (exists)
            {
                _logger.LogWarning("A RequestInstruction with the same description already exists.");
                return Conflict(new { message = "A RequestInstruction with the same description already exists." });
            }

            var requestInstructionEntity = _mapper.Map<RequestInstructions>(requestInstructionDto);

            await _unitOfWork.RequestInstructionsServices.CreateRequestInstructionAsync(requestInstructionEntity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"RequestInstruction created successfully with ID: {requestInstructionEntity.Id}");

            var createdRequestInstructionDto = _mapper.Map<RequestInstructionsDto>(requestInstructionEntity);
            return CreatedAtAction(nameof(GetRequestInstructionById), new { id = requestInstructionEntity.Id }, createdRequestInstructionDto);
        }

        // PUT: api/common/requestinstruction/{id}
        [HttpPut("requestinstruction/{id}")]
        public async Task<IActionResult> UpdateRequestInstruction(int id, [FromBody] UpdateRequestInstructionsDto requestInstructionDto)
        {
            _logger.LogInformation($"Updating RequestInstruction with ID: {id}");

            // Fetch existing RequestInstruction from the database
            var existingRequestInstruction = await _unitOfWork.RequestInstructionsServices.GetRequestInstructionByIdAsync(id);
            if (existingRequestInstruction == null)
            {
                _logger.LogWarning($"RequestInstruction with ID: {id} not found.");
                return NotFound(new { message = "RequestInstruction not found." });
            }

            // Map the updated data to the existing RequestInstruction
            _mapper.Map(requestInstructionDto, existingRequestInstruction);

            await _unitOfWork.RequestInstructionsServices.UpdateRequestInstructionAsync(existingRequestInstruction);
            await _unitOfWork.SaveChangesAsync();

            var updatedRequestInstructionDto = _mapper.Map<RequestInstructionsDto>(existingRequestInstruction);
            return Ok(new { message = "RequestInstruction updated successfully.", requestInstruction = updatedRequestInstructionDto });
        }

        // DELETE: api/common/requestinstruction/{id}
        [HttpDelete("requestinstruction/{id}")]
        public async Task<IActionResult> DeleteRequestInstruction(int id)
        {
            _logger.LogInformation($"Deleting RequestInstruction with ID: {id}");
            var requestInstruction = await _unitOfWork.RequestInstructionsServices.GetRequestInstructionByIdAsync(id);
            if (requestInstruction == null)
            {
                _logger.LogWarning($"RequestInstruction with ID: {id} not found.");
                return NotFound(new { message = "RequestInstruction not found." });
            }

            await _unitOfWork.RequestInstructionsServices.DeleteRequestInstructionAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"RequestInstruction with ID: {id} deleted successfully.");
            return Ok(new { message = "RequestInstruction deleted successfully." });
        }

        #endregion
    }
}
