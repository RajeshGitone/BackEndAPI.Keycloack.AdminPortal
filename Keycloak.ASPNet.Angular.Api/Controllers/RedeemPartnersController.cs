using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/common")]
    [ApiController]
    public class RedeemPartnersController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RedeemPartnersController> _logger;
        private readonly IMapper _mapper;

        public RedeemPartnersController(IUnitOfWork unitOfWork, ILogger<RedeemPartnersController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region RedeemPartner Operations

        // GET: api/common/redeempartner/{id}
        [HttpGet("redeempartner/{id}")]
        public async Task<ActionResult<RedeemPartnersDto>> GetRedeemPartnerById(long id)
        {
            _logger.LogInformation($"Getting RedeemPartner by ID: {id}");
            var redeemPartner = await _unitOfWork.RedeemPartnersServices.GetRedeemPartnerByIdAsync(id);
            if (redeemPartner == null)
            {
                _logger.LogWarning($"RedeemPartner with ID: {id} not found.");
                return NotFound(new { message = "RedeemPartner not found." });
            }

            var redeemPartnerDto = _mapper.Map<RedeemPartnersDto>(redeemPartner);
            return Ok(redeemPartnerDto);
        }

        // GET: api/common/redeempartners
        [HttpGet("redeempartnersPagination")]
        public async Task<ActionResult<IEnumerable<RedeemPartnersDto>>> GetRedeemPartners(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            RedeemPartnersSortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching RedeemPartners with pagination and search options.");
            var redeemPartners = await _unitOfWork.RedeemPartnersServices.GetAllRedeemPartnersAsync(page, pageSize, searchTerm, filterCriteria, sortOption);
            var totalRedeemPartnerCount = await _unitOfWork.RedeemPartnersServices.GetTotalRedeemPartnerCountAsync(searchTerm,filterCriteria);

            var redeemPartnerDtos = _mapper.Map<IEnumerable<RedeemPartnersDto>>(redeemPartners);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalRedeemPartnerCount,
                data = redeemPartnerDtos
            });
        }

        // POST: api/common/redeempartner
        // POST: api/common/redeempartner
        [HttpPost("redeempartner")]
        public async Task<ActionResult<RedeemPartnersDto>> CreateRedeemPartner([FromBody] RedeemPartnersDto redeemPartnerDto)
        {
            _logger.LogInformation("Creating a new RedeemPartner.");

            if (redeemPartnerDto == null)
            {
                _logger.LogError("RedeemPartner data is null.");
                return BadRequest(new { message = "RedeemPartner data cannot be null." });
            }

            // Check if a RedeemPartner already exists with the same CityID, ZoneID, and RedeemType
            var exists = await _unitOfWork.RedeemPartnersServices.CheckRedeemPartnerExistsAsync(
                redeemPartnerDto.CityID.Value,
                redeemPartnerDto.ZoneID.Value,
                redeemPartnerDto.RedeemType
            );

            if (exists)
            {
                _logger.LogWarning("A RedeemPartner with the same CityID, ZoneID, and RedeemType already exists.");
                return Conflict(new { message = "A RedeemPartner with the same CityID, ZoneID, and RedeemType already exists." });
            }

            // Map DTO to Entity
            var redeemPartnerEntity = _mapper.Map<RedeemPartners>(redeemPartnerDto);

            try
            {
                // Create the new RedeemPartner entity
                await _unitOfWork.RedeemPartnersServices.CreateRedeemPartnerAsync(redeemPartnerEntity);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation($"RedeemPartner created successfully with ID: {redeemPartnerEntity.ConvID}");

                // Map the newly created entity back to DTO
                var createdRedeemPartnerDto = _mapper.Map<RedeemPartnersDto>(redeemPartnerEntity);

                // Return a Created response with the newly created resource
                return CreatedAtAction(nameof(GetRedeemPartnerById), new { id = redeemPartnerEntity.ConvID }, createdRedeemPartnerDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating RedeemPartner: {ex.Message}");
                return StatusCode(500, new { message = "An error occurred while creating the RedeemPartner." });
            }
        }


        // PUT: api/common/redeempartner/{id}
        [HttpPut("redeempartner/{id}")]
        public async Task<IActionResult> UpdateRedeemPartner(long id, [FromBody] RedeemPartnersDto redeemPartnerDto)
        {
            _logger.LogInformation($"Updating RedeemPartner with ID: {id}");

            // Fetch existing RedeemPartner from the database
            var existingRedeemPartner = await _unitOfWork.RedeemPartnersServices.GetRedeemPartnerByIdAsync(id);
            if (existingRedeemPartner == null)
            {
                _logger.LogWarning($"RedeemPartner with ID: {id} not found.");
                return NotFound(new { message = "RedeemPartner not found." });
            }

            // Map the updated data to the existing RedeemPartner
            _mapper.Map(redeemPartnerDto, existingRedeemPartner);

            await _unitOfWork.RedeemPartnersServices.UpdateRedeemPartnerAsync(existingRedeemPartner);
            await _unitOfWork.SaveChangesAsync();

            var updatedRedeemPartnerDto = _mapper.Map<RedeemPartnersDto>(existingRedeemPartner);
            return Ok(new { message = "RedeemPartner updated successfully.", redeemPartner = updatedRedeemPartnerDto });
        }

        // DELETE: api/common/redeempartner/{id}
        [HttpDelete("redeempartner/{id}")]
        public async Task<IActionResult> DeleteRedeemPartner(long id)
        {
            _logger.LogInformation($"Deleting RedeemPartner with ID: {id}");
            var redeemPartner = await _unitOfWork.RedeemPartnersServices.GetRedeemPartnerByIdAsync(id);
            if (redeemPartner == null)
            {
                _logger.LogWarning($"RedeemPartner with ID: {id} not found.");
                return NotFound(new { message = "RedeemPartner not found." });
            }

            await _unitOfWork.RedeemPartnersServices.DeleteRedeemPartnerAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"RedeemPartner with ID: {id} deleted successfully.");
            return Ok(new { message = "RedeemPartner deleted successfully." });
        }

        #endregion
    }
}
