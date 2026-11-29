using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusinessHoursListController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BusinessHoursListController> _logger;
        private readonly IMapper _mapper;

        public BusinessHoursListController(IUnitOfWork unitOfWork, ILogger<BusinessHoursListController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region BusinessHoursList Operations

        // GET: api/businesshourslist/{userId}/{dayOfWeek}
        [HttpGet("businesshourslist/{userId}/{dayOfWeek}")]
        public async Task<ActionResult<BusinessHoursListDto>> GetBusinessHourByUserIdAndDay(int userId, string dayOfWeek)
        {
            _logger.LogInformation($"Getting BusinessHour by UserId: {userId} and DayOfWeek: {dayOfWeek}");
            var businessHour = await _unitOfWork.BusinessHoursListServices.GetBusinessHourByUserIdAndDayAsync(userId, dayOfWeek);
            if (businessHour == null)
            {
                _logger.LogWarning($"BusinessHour with UserId: {userId} and DayOfWeek: {dayOfWeek} not found.");
                return NotFound(new { message = "BusinessHour not found." });
            }

            var businessHourDto = _mapper.Map<BusinessHoursListDto>(businessHour);
            return Ok(businessHourDto);
        }

        // GET: api/businesshourslist
        [HttpGet("businesshourslist")]
        public async Task<ActionResult<IEnumerable<BusinessHoursListDto>>> GetBusinessHours(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            BusinessHoursSortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching BusinessHours with pagination and search options.");
            var businessHours = await _unitOfWork.BusinessHoursListServices.GetAllBusinessHoursAsync(page, pageSize, searchTerm, filterCriteria, sortOption);
            var totalBusinessHoursCount = await _unitOfWork.BusinessHoursListServices.GetTotalBusinessHoursCountAsync(searchTerm,filterCriteria);

            var businessHoursDtos = _mapper.Map<IEnumerable<BusinessHoursListDto>>(businessHours);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalBusinessHoursCount,
                data = businessHoursDtos
            });
        }

        //// POST: api/businesshourslist
        //[HttpPost("businesshourslist")]
        //public async Task<ActionResult<BusinessHoursListDto>> CreateBusinessHour([FromBody] BusinessHoursListDto businessHoursListDto)
        //{
        //    _logger.LogInformation("Creating new BusinessHour.");

        //    var businessHoursList = _mapper.Map<BusinessHoursList>(businessHoursListDto);

        //    var createdBusinessHour = await _unitOfWork.BusinessHoursListServices.CreateBusinessHourAsync(businessHoursList);
        //    var createdBusinessHourDto = _mapper.Map<BusinessHoursListDto>(createdBusinessHour);

        //    return CreatedAtAction(nameof(GetBusinessHourByUserIdAndDay), new { userId = createdBusinessHour.UserId, dayOfWeek = createdBusinessHour.DayOfWeek }, createdBusinessHourDto);
        //}

        //// PUT: api/businesshourslist/{userId}/{dayOfWeek}
        //[HttpPut("businesshourslist/{userId}/{dayOfWeek}")]
        //public async Task<IActionResult> UpdateBusinessHour(int userId, string dayOfWeek, [FromBody] BusinessHoursListDto businessHoursListDto)
        //{
        //    _logger.LogInformation($"Updating BusinessHour with UserId: {userId} and DayOfWeek: {dayOfWeek}");

        //    // Fetch existing BusinessHour from the database
        //    var existingBusinessHour = await _unitOfWork.BusinessHoursListServices.GetBusinessHourByUserIdAndDayAsync(userId, dayOfWeek);
        //    if (existingBusinessHour == null)
        //    {
        //        _logger.LogWarning($"BusinessHour with UserId: {userId} and DayOfWeek: {dayOfWeek} not found.");
        //        return NotFound(new { message = "BusinessHour not found." });
        //    }

        //    // Map the updated data to the existing BusinessHour
        //    _mapper.Map(businessHoursListDto, existingBusinessHour);

        //    await _unitOfWork.BusinessHoursListServices.UpdateBusinessHourAsync(existingBusinessHour);
        //    await _unitOfWork.SaveChangesAsync();

        //    var updatedBusinessHourDto = _mapper.Map<BusinessHoursListDto>(existingBusinessHour);
        //    return Ok(new { message = "BusinessHour updated successfully.", businessHour = updatedBusinessHourDto });
        //}

        //// DELETE: api/businesshourslist/{userId}/{dayOfWeek}
        //[HttpDelete("businesshourslist/{userId}/{dayOfWeek}")]
        //public async Task<IActionResult> DeleteBusinessHour(int userId, string dayOfWeek)
        //{
        //    _logger.LogInformation($"Deleting BusinessHour with UserId: {userId} and DayOfWeek: {dayOfWeek}");
        //    var businessHour = await _unitOfWork.BusinessHoursListServices.GetBusinessHourByUserIdAndDayAsync(userId, dayOfWeek);
        //    if (businessHour == null)
        //    {
        //        _logger.LogWarning($"BusinessHour with UserId: {userId} and DayOfWeek: {dayOfWeek} not found.");
        //        return NotFound(new { message = "BusinessHour not found." });
        //    }

        //    await _unitOfWork.BusinessHoursListServices.DeleteBusinessHourAsync(userId, dayOfWeek);
        //    await _unitOfWork.SaveChangesAsync();

        //    _logger.LogInformation($"BusinessHour with UserId: {userId} and DayOfWeek: {dayOfWeek} deleted successfully.");
        //    return Ok(new { message = "BusinessHour deleted successfully." });
        //}

        #endregion
    }
}
