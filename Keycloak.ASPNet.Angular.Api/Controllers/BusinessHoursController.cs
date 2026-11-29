using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.DTOs.BusinessHoursDTO;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusinessHoursController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BusinessHoursController> _logger;
        private readonly IMapper _mapper;

        public BusinessHoursController(IUnitOfWork unitOfWork, ILogger<BusinessHoursController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }
        #region BusinessHours Operations

        // GET: api/common/businesshour/{id}
        [HttpGet("businesshour/{id}")]
        public async Task<ActionResult<BusinessHoursDto>> GetBusinessHourById(long id)
        {
            _logger.LogInformation($"Getting BusinessHour by ID: {id}");
            var businessHour = await _unitOfWork.BusinessHoursServices.GetBusinessHourByIdAsync(id);
            if (businessHour == null)
            {
                _logger.LogWarning($"BusinessHour with ID: {id} not found.");
                return NotFound(new { message = "BusinessHour not found." });
            }

            var businessHourDto = _mapper.Map<BusinessHoursDto>(businessHour);
            return Ok(businessHourDto);
        }

        // GET: api/common/businesshours
        [HttpGet("businesshours")]
        public async Task<ActionResult<IEnumerable<BusinessHoursDto>>> GetBusinessHours(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null)
        {
            _logger.LogInformation("Fetching BusinessHours with pagination and search options.");
            var businessHours = await _unitOfWork.BusinessHoursServices.GetAllBusinessHoursAsync(page, pageSize, searchTerm, filterCriteria);
            var totalBusinessHoursCount = await _unitOfWork.BusinessHoursServices.GetTotalBusinessHoursCountAsync(searchTerm,filterCriteria);

            var businessHoursDtos = _mapper.Map<IEnumerable<BusinessHoursDto>>(businessHours);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalBusinessHoursCount,
                data = businessHoursDtos
            });
        }
        // PUT: api/common/businesshour/{id}
        [HttpPut("businesshour/{id}")]
        public async Task<IActionResult> UpdateBusinessHour(long id, [FromBody] UpdateBusinessHoursDto businessHoursDto)
        {
            _logger.LogInformation($"Updating BusinessHour with ID: {id}");

            // Fetch existing BusinessHour from the database
            var existingBusinessHour = await _unitOfWork.BusinessHoursServices.GetBusinessHourByIdAsync(id);
            if (existingBusinessHour == null)
            {
                _logger.LogWarning($"BusinessHour with ID: {id} not found.");
                return NotFound(new { message = "BusinessHour not found." });
            }

            // Check if BusinessHour with same UserId and DayOfWeek exists, excluding the current record
            var businessHoursExists = await _unitOfWork.BusinessHoursServices.CheckBusinessHourExistsAsync(
                businessHoursDto.UserId,
                businessHoursDto.DayOfWeek,
                businessHoursDto.Id

            );

            if (businessHoursExists)
            {
                _logger.LogWarning($"BusinessHour with same UserId and DayOfWeek already exists.");
                return BadRequest(new { message = "A BusinessHour with the same UserId and DayOfWeek already exists." });
            }

            // Map the updated data to the existing BusinessHour
            _mapper.Map(businessHoursDto, existingBusinessHour);

            // Update the business hour in the database
            await _unitOfWork.BusinessHoursServices.UpdateBusinessHourAsync(existingBusinessHour);
            await _unitOfWork.SaveChangesAsync();

            // Map and return the updated business hour
            var updatedBusinessHoursDto = _mapper.Map<BusinessHoursDto>(existingBusinessHour);
            return Ok(new { message = "BusinessHour updated successfully.", businessHour = updatedBusinessHoursDto });
        }
        // DELETE: api/common/businesshour/{id}
        [HttpDelete("businesshour/{id}")]
        public async Task<IActionResult> DeleteBusinessHour(long id)
        {
            _logger.LogInformation($"Deleting BusinessHour with ID: {id}");
            var businessHour = await _unitOfWork.BusinessHoursServices.GetBusinessHourByIdAsync(id);
            if (businessHour == null)
            {
                _logger.LogWarning($"BusinessHour with ID: {id} not found.");
                return NotFound(new { message = "BusinessHour not found." });
            }

            await _unitOfWork.BusinessHoursServices.DeleteBusinessHourAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"BusinessHour with ID: {id} deleted successfully.");
            return Ok(new { message = "BusinessHour deleted successfully." });
        }

        //// POST: api/common/businesshour/import
        //[HttpPost("businesshour/import")]
        //public async Task<ActionResult> ImportBusinessHours([FromForm] IFormFile file)
        //{
        //    _logger.LogInformation("Importing BusinessHours from Excel.");

        //    if (file == null)
        //    {
        //        return BadRequest(new { message = "No file uploaded." });
        //    }

        //    var result = await _unitOfWork.BusinessHoursServices.ImportBusinessHoursFromExcelAsync(file);
        //    return Ok(result);






        //}
        #endregion
    }
}