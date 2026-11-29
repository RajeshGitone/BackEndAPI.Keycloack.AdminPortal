using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.DTOS;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.UnitofWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusinessPromoCodesController : ControllerBase
    {
        //private readonly IBusinessPromoCodesInterfaces _businessPromoCodesRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BusinessPromoCodesController> _logger;
        private readonly IMapper _mapper;

        public BusinessPromoCodesController(IUnitOfWork unitOfWork, ILogger<BusinessPromoCodesController> logger,IMapper mapper)
        {
            //_businessPromoCodesRepository = businessPromoCodesRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        // GET: api/common/BusinessPromoCodes/{id}
        [HttpGet("BusinessPromoCodes/{id}")]
        public async Task<ActionResult<BusinessPromoCodesDTO>> GetBusinessPromoCodeById(int id)
        {
            _logger.LogInformation($"Getting BusinessPromoCodes by ID: {id}");
            var BusinessPromoCodes=await _unitOfWork.BusinessPromoCodesServices.GetBusinessPromoCodeByIdAsync(id);
            
            if (BusinessPromoCodes == null)
            {
                _logger.LogWarning($"BusinessPromoCodes with ID: {id} not found.");
                return NotFound(new { message = "BusinessPromoCodes not found." });
            }
            var BusinessPromoCodesDTO=_mapper.Map<BusinessPromoCodesDTO>(BusinessPromoCodes);
            return Ok(BusinessPromoCodesDTO);
        }


        // Get all BusinessPromoCodes with pagination, sorting, and filtering
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BusinessPromoCodes>>> GetAllBusinessPromoCodes(
            int page = 1, 
            int pageSize = 10, 
            string? searchTerm = null, 
            string? filterCriteria = null, 
            BusinessPromoCodesSortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching BusinessPromoCodes with pagination, search, and sorting options.");
            var businessPromoCodes = await _unitOfWork.BusinessPromoCodesServices.GetAllBusinessPromoCodesAsync(page, pageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.BusinessPromoCodesServices.GetTotalBusinessPromoCodeCountAsync(searchTerm, filterCriteria);

            var BusinessPromoCodesDTO = _mapper.Map<IEnumerable<BusinessPromoCodesDTO>>(businessPromoCodes);
            return Ok(new
            {
                page,
                pageSize,
                TotalRecords=totalCount,
                data=BusinessPromoCodesDTO
            });
            //try
            //{
            //    var promoCodes = await _businessPromoCodesRepository.GetAllBusinessPromoCodesAsync(pageNumber, pageSize, searchTerm, filterCriteria, sortOption);
            //    return Ok(promoCodes);
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError($"Error getting business promo codes: {ex.Message}");
            //    return StatusCode(500, "Internal server error");
            //}
        }

        // POST: api/common/CreateBusinessPromoCodes
        [HttpPost("CreateBusinessPromoCodes")]
        public async Task<ActionResult<BusinessPromoCodesDTO>> CreateBusinessPromoCode([FromBody] CreateBusinessPromoCodesDTO businessPromoCodesDTO)
        {
            _logger.LogInformation("Creating a new BusinessPromoCodes.");

            if (businessPromoCodesDTO == null)
            {
                _logger.LogError("BusinessPromoCodes cannot be null.");
                return BadRequest(new { message = "BusinessPromoCodes cannot be null." });
            }

            //Check PromotionTypes id exit or not
            var existsPromotionTypes = await _unitOfWork.PromotionTypesServices.GetPromotionTypeByIdAsync(businessPromoCodesDTO.PromotionId);
            if (existsPromotionTypes == null)
            {
                _logger.LogWarning($"PromotionTypes id not exists.");
                return NotFound(new { message = "PromotionTypes id not exists." });
            }
            else if (existsPromotionTypes.PromotionName != "Sign Up Bonus")
            {
                _logger.LogWarning($"PromotionTypes name only Sign Up Bonus");
                return NotFound(new { message = "PromotionTypes name only Sign Up Bonus" });
            }

            var BusinessPromoCodes =_mapper.Map<BusinessPromoCodes>(businessPromoCodesDTO);
            await _unitOfWork.BusinessPromoCodesServices.CreateBusinessPromoCodeAsync(BusinessPromoCodes);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"BusinessPromoCodes created successfully with ID: {BusinessPromoCodes.Id}");
            var resultDto=_mapper.Map<BusinessPromoCodesDTO>(BusinessPromoCodes);
            return CreatedAtAction(nameof(CreateBusinessPromoCode),new { id =BusinessPromoCodes.Id}, resultDto);
        }

        // PUT: api/common/UpdateBusinessPromoCode/{id}
        [HttpPut("UpdateBusinessPromoCodes/{id}")]
        public async Task<IActionResult> UpdateBusinessPromoCode(int id, [FromBody] UpdateBusinessPromoCodesDTO BusinessPromoCodeDto)
        {
            _logger.LogInformation($"Updating BusinessPromoCode with ID: {id}");

            var existingBusinessPromoCode = await _unitOfWork.BusinessPromoCodesServices.GetBusinessPromoCodeByIdAsync(id);
            if (existingBusinessPromoCode == null)
            {
                _logger.LogWarning($"BusinessPromoCode with ID: {id} not found.");
                return NotFound(new { message = "BusinessPromoCode not found." });
            }

            _mapper.Map(BusinessPromoCodeDto, existingBusinessPromoCode);
            await _unitOfWork.BusinessPromoCodesServices.UpdateBusinessPromoCodeAsync(existingBusinessPromoCode);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<BusinessPromoCodesDTO>(existingBusinessPromoCode);
            return Ok(new { message = "BusinessPromoCode updated successfully.", data = resultDto });
        }

        // DELETE: api/common/DeleteBusinessPromoCode/{id}
        [HttpDelete("DeleteBusinessPromoCode/{id}")]
        public async Task<IActionResult> DeleteBusinessPromoCode(int id)
        {
            _logger.LogInformation($"Deleting BusinessPromoCode with ID: {id}");
            var existingBusinessPromoCode = await _unitOfWork.BusinessPromoCodesServices.GetBusinessPromoCodeByIdAsync(id);
            if (existingBusinessPromoCode == null)
            {
                _logger.LogWarning($"BusinessPromoCode with ID: {id} not found.");
                return NotFound(new { message = "BusinessPromoCode not found." });
            }

            await _unitOfWork.BusinessPromoCodesServices.DeleteBusinessPromoCodeAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"BusinessPromoCode with ID: {id} deleted successfully.");
            return Ok(new { message = "BusinessPromoCode deleted successfully." });
        }

        [HttpGet("ExportBusinessPromoCodes/export")]
        public async Task<IActionResult> ExportBusinessPromoCodesToExcel()
        {
            _logger.LogInformation("Exporting TextTranslations to Excel file.");
            var fileContent = await _unitOfWork.BusinessPromoCodesServices.ExportBusinessPromoCodesToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BusinessPromoCodes.xlsx");
        }

    }
}
