using AutoMapper;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.DTOs.PushNotificationInfosDTO;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PushNotificationInfosController : ControllerBase
    {
        //private readonly ApplicationDBContext _dbContext;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PushNotificationInfosController> _logger;
        private readonly IMapper _mapper;

        public PushNotificationInfosController(IUnitOfWork unitOfWork,ILogger<PushNotificationInfosController> logger,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }
        // Get all PushNotificationInfo
        [HttpGet("SelectAllPushNotifications")]
        public async Task<ActionResult<IEnumerable<PushNotificationInfosDto>>> GetPushNotificationInfosPaginationAsync(
            int page = 1,
            int pageSize = 15,
            string? searchTerm = null,  // Optional search term for global search
            string? filterCriteria = null, // Optional filter criteria (e.g., filter by Title, UserType, etc.)
            PushNotificationInfosSortOption? sortOption = null // Optional sorting order (asc or desc)
            )
        {
            try
            {
                _logger.LogInformation("Fetching PushNotificationInfos pagination and sorting");
                var pushNotificationinfos = await _unitOfWork.PushNotificationInfosServices.GetPushNotificationInfosPaginationAsync(page,pageSize,searchTerm,filterCriteria,sortOption);
                // Total records count after applying filters
                var totalRecords = await _unitOfWork.PushNotificationInfosServices.GetTotalPushNotificationInfosCountAsync(searchTerm,filterCriteria);
                if(totalRecords == 0)
                {
                    _logger.LogWarning("No data found");
                    return NotFound("No data found");
                }
                var pushNotificationsDto = _mapper.Map<IEnumerable<PushNotificationInfosDto>>(pushNotificationinfos);
                // Return paginated response
                return Ok(new
                {
                    
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    Data = pushNotificationsDto
                });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }



        // Create a new PushNotificationInfos
        [HttpPost("CreatePushNotificationInfo")]
        public async Task<ActionResult<PushNotificationInfosDto>> CreatePushNotificationInfosAsync(CreatePushNotificationInfosDto pushNotificationInfosDto)
        {
            _logger.LogInformation("Creating a new bank.");

            if (pushNotificationInfosDto == null)
            {
                _logger.LogError("PushNotificationInfos cannot be null.");
                return BadRequest(new { message = "PushNotificationInfos cannot be null." });
            }

            // Check if a bank already exists with the same name
            
            var pushNotificationInfos = _mapper.Map<PushNotificationInfos>(pushNotificationInfosDto);

            await _unitOfWork.PushNotificationInfosServices.CreatePushNotificationInfosAsync(pushNotificationInfos);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"PushNotificationInfos created successfully with ID: {pushNotificationInfos.Id}");

            var pushNotificationInfoDto = _mapper.Map<PushNotificationInfosDto>(pushNotificationInfos);
            return CreatedAtAction(nameof(GetPushNotificationInfosById), new { id = pushNotificationInfos.Id }, pushNotificationInfoDto);
        }

        // Get a PushNotificationInfo by ID
        [HttpGet("SelectPushNotificationInfo{id}")]
        public async Task<ActionResult<PushNotificationInfosDto>> GetPushNotificationInfosById(int id)
        {
            _logger.LogInformation($"Getting PushNotificationInfos by ID: {id}");
            var PushNotificationInfos = await _unitOfWork.PushNotificationInfosServices.GetPushNotificationInfosByIdAsync(id);
            if (PushNotificationInfos == null)
            {
                _logger.LogWarning($"PushNotificationInfos with ID: {id} not found.");
                return NotFound(new { message = "PushNotificationInfos not found." });
            }

            var PushNotificationInfosDto = _mapper.Map<PushNotificationInfosDto>(PushNotificationInfos);
            return Ok(PushNotificationInfosDto);
        }

        // Update an existing PushNotificationInfos
        [HttpPut("UpdatePushNotificationInfo{id}")]
        public async Task<ActionResult> UpdatePushNotificationInfosAsync(int id, [FromBody] UpdatePushNotificationInfosDto pushnotify)
        {
            _logger.LogInformation($"Updating bank with ID: {id}");

            // Fetch existing bank from the database
            var existing = await _unitOfWork.PushNotificationInfosServices.GetPushNotificationInfosByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning($"PushNotificationInfos with ID: {id} not found.");
                return NotFound(new { message = "PushNotificationInfos not found." });
            }

            existing.Title = pushnotify.Title;
            existing.Description = pushnotify.Description;
            existing.ScreenNumber = pushnotify.ScreenNumber;
            existing.UserType = pushnotify.UserType;
            existing.Ar_Description = pushnotify.Ar_Description;
            existing.Ar_Title = pushnotify.Ar_Title;
            existing.dataContent = pushnotify.dataContent;
            existing.Remarks = pushnotify.Remarks;
            existing.NotificationKey = pushnotify.NotificationKey;

            // Map the updated data to the existing bank
            _mapper.Map(pushnotify, existing);

            await _unitOfWork.PushNotificationInfosServices.UpdatePushNotificationInfosAsync(existing);
            await _unitOfWork.SaveChangesAsync();

            var PushNotificationInfosDto = _mapper.Map<PushNotificationInfosDto>(existing);
            return Ok(new { message = "PushNotificationInfos updated successfully.", PushNotificationInfosDto });
        }


        // Delete a PushNotificationInfo by ID
        [HttpDelete("DeletePushNotificationInfo{id}")]
        public async Task<ActionResult> DeletePushNotificationInfosAsync(int id)
        {
            _logger.LogInformation($"Deleting PushNotificationInfos with ID: {id}");
            var PushNotificationInfos = await _unitOfWork.PushNotificationInfosServices.GetPushNotificationInfosByIdAsync(id);
            if (PushNotificationInfos == null)
            {
                _logger.LogWarning($"PushNotificationInfos with ID: {id} not found.");
                return NotFound(new { message = "PushNotificationInfos not found." });
            }

            await _unitOfWork.PushNotificationInfosServices.DeletePushNotificationInfosAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"PushNotificationInfos with ID: {id} deleted successfully.");
            return Ok(new { message = "PushNotificationInfos deleted successfully." });
        }


        [HttpGet("ExportPushNotificationInfos/export")]
        public async Task<IActionResult> ExportPushNotificationInfosToExcelAsync()
        {
            _logger.LogInformation("Exporting PushNotificationInfos to Excel file.");
            var fileContent = await _unitOfWork.PushNotificationInfosServices.ExportPushNotificationInfosToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PushNotificationInfos.xlsx");
        }


        // POST: api/common/TextTranslations/import
        [HttpPost("ImportPushNotificationInfos/import")]
        public async Task<IActionResult> ImportPushNotificationInfosFromExcelAsync(IFormFile file)
        {
            _logger.LogInformation("Importing PushNotificationInfos from Excel file.");

            // Validate if the file is provided
            if (file == null || file.Length == 0)
            {
                _logger.LogError("No file uploaded.");
                return BadRequest(new { message = "No file uploaded." });
            }

            try
            {
                // Call the import method and pass the file
                var response = await _unitOfWork.PushNotificationInfosServices.ImportPushNotificationInfosFromExcelAsync(file);

                // Save any changes after importing CategoryPoints
                await _unitOfWork.SaveChangesAsync();

                // Log the success and return response
                _logger.LogInformation("PushNotificationInfos imported successfully.");
                return Ok(response); // Return the detailed response from the import method
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error importing PushNotificationInfos: {ex.Message}");
                if (ex.InnerException != null)
                {
                    _logger.LogError($"Inner exception: {ex.InnerException.Message}");
                }
                return StatusCode(500, new { message = "An error occurred while importing PushNotificationInfos.", details = ex.Message });
            }
        }
    }
}