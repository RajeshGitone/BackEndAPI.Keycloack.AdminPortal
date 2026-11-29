using AutoMapper;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using Keycloak.ASPNet.Angular.Api.DTOS;
using Keycloak.ASPNet.Angular.Api.DTOs.PromotionTypesDTO;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/common")]
    [ApiController]
    public class PromotionTypesController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PromotionTypesController> _logger;
        private readonly IMapper _mapper;

        public PromotionTypesController(IUnitOfWork unitOfWork, ILogger<PromotionTypesController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region PromotionType Operations

        // GET: api/common/promotiontype/{id}
        [HttpGet("promotiontype/{id}")]
        public async Task<ActionResult<PromotionTypeDto>> GetPromotionTypeById(int id)
        {
            _logger.LogInformation($"Getting PromotionType by ID: {id}");
            var promotionType = await _unitOfWork.PromotionTypesServices.GetPromotionTypeByIdAsync(id);
            if (promotionType == null)
            {
                _logger.LogWarning($"PromotionType with ID: {id} not found.");
                return NotFound(new { message = "PromotionType not found." });
            }

            var promotionTypeDto = _mapper.Map<PromotionTypeDto>(promotionType);
            return Ok(promotionTypeDto);
        }

        // GET: api/common/promotiontypes
        [HttpGet("promotiontypes")]
        public async Task<ActionResult<IEnumerable<PromotionTypeDto>>> GetPromotionTypes(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null)
        {
            _logger.LogInformation("Fetching PromotionTypes with pagination and search options.");
            var promotionTypes = await _unitOfWork.PromotionTypesServices.GetAllPromotionTypesAsync(page, pageSize, searchTerm, filterCriteria);
            var totalPromotionTypeCount = await _unitOfWork.PromotionTypesServices.GetTotalPromotionTypeCountAsync(searchTerm,filterCriteria);

            var promotionTypeDtos = _mapper.Map<IEnumerable<PromotionTypeDto>>(promotionTypes);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalPromotionTypeCount,
                data = promotionTypeDtos
            });
        }

        // POST: api/common/promotiontype
        [HttpPost("promotiontype")]
        public async Task<ActionResult<PromotionTypeDto>> CreatePromotionType([FromBody] CreatePromotionTypeDto promotionTypeDto)
        {
            _logger.LogInformation("Creating a new PromotionType.");

            if (promotionTypeDto == null)
            {
                _logger.LogError("PromotionType cannot be null.");
                return BadRequest(new { message = "PromotionType cannot be null." });
            }

            // Check if a PromotionType already exists with the same name or code
            var exists = await _unitOfWork.PromotionTypesServices.CheckPromotionTypeExistsAsync(promotionTypeDto.PromotionName, promotionTypeDto.CityId);
            if (exists)
            {
                _logger.LogWarning("A PromotionType with the same name already exists for the specified city.");
                return Conflict(new { message = "A PromotionType with the same name already exists for the specified city." });
            }

            var promotionTypeEntity = _mapper.Map<PromotionTypes>(promotionTypeDto);

            await _unitOfWork.PromotionTypesServices.CreatePromotionTypeAsync(promotionTypeEntity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"PromotionType created successfully with ID: {promotionTypeEntity.Id}");

            var createdPromotionTypeDto = _mapper.Map<PromotionTypeDto>(promotionTypeEntity);
            return CreatedAtAction(nameof(GetPromotionTypeById), new { id = promotionTypeEntity.Id }, createdPromotionTypeDto);
        }

        // PUT: api/common/promotiontype/{id}
        [HttpPut("promotiontype/{id}")]
        public async Task<IActionResult> UpdatePromotionType(int id, [FromBody] UpdatePromotionTypeDto promotionTypeDto)
        {
            _logger.LogInformation($"Updating PromotionType with ID: {id}");

            // Fetch existing PromotionType from the database
            var existingPromotionType = await _unitOfWork.PromotionTypesServices.GetPromotionTypeByIdAsync(id);
            if (existingPromotionType == null)
            {
                _logger.LogWarning($"PromotionType with ID: {id} not found.");
                return NotFound(new { message = "PromotionType not found." });
            }

            // Check if a PromotionType with the same name already exists for the specified city, excluding the current one
            var exists = await _unitOfWork.PromotionTypesServices.CheckPromotionTypeExistsAsync(promotionTypeDto.PromotionName, promotionTypeDto.CityId);
            if (exists && existingPromotionType.PromotionName != promotionTypeDto.PromotionName)
            {
                _logger.LogWarning($"A PromotionType with the name '{promotionTypeDto.PromotionName}' already exists for the specified city.");
                return Conflict(new { message = "A PromotionType with the same name already exists for the specified city." });
            }

            // Map the updated data to the existing PromotionType
            _mapper.Map(promotionTypeDto, existingPromotionType);

            await _unitOfWork.PromotionTypesServices.UpdatePromotionTypeAsync(existingPromotionType);
            await _unitOfWork.SaveChangesAsync();

            var updatedPromotionTypeDto = _mapper.Map<PromotionTypeDto>(existingPromotionType);
            return Ok(new { message = "PromotionType updated successfully.", promotionType = updatedPromotionTypeDto });
        }

        // DELETE: api/common/promotiontype/{id}
        [HttpDelete("promotiontype/{id}")]
        public async Task<IActionResult> DeletePromotionType(int id)
        {
            _logger.LogInformation($"Deleting PromotionType with ID: {id}");
            var promotionType = await _unitOfWork.PromotionTypesServices.GetPromotionTypeByIdAsync(id);
            if (promotionType == null)
            {
                _logger.LogWarning($"PromotionType with ID: {id} not found.");
                return NotFound(new { message = "PromotionType not found." });
            }

            await _unitOfWork.PromotionTypesServices.DeletePromotionTypeAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"PromotionType with ID: {id} deleted successfully.");
            return Ok(new { message = "PromotionType deleted successfully." });
        }

        #endregion
    }
}
