using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using Keycloak.ASPNet.Angular.Api.DTOs.Lookup_ValuesDTO;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LookUpValuesController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<LookUpValuesController> _logger;
        private readonly IMapper _mapper;

        public LookUpValuesController(IUnitOfWork unitOfWork, ILogger<LookUpValuesController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region LookUpValues Operations

        // GET: api/common/lookupvalue/{id}
        [HttpGet("lookupvalue/{id}")]
        public async Task<ActionResult<LookUpValuesDto>> GetLookUpValueById(int id)
        {
            _logger.LogInformation($"Getting LookUpValue by ID: {id}");
            var lookUpValue = await _unitOfWork.LookUpValuesServices.GetLookUpValueByIdAsync(id);
            if (lookUpValue == null)
            {
                _logger.LogWarning($"LookUpValue with ID: {id} not found.");
                return NotFound(new { message = "LookUpValue not found." });
            }

            var LookUpValuesDto = _mapper.Map<LookUpValuesDto>(lookUpValue);
            return Ok(LookUpValuesDto);
        }

        // GET: api/common/lookupvalues
        [HttpGet("GetAllLookUpValues")]
        public async Task<ActionResult<IEnumerable<LookUpValuesDto>>> GetAllLookUpValuesAsync(
            int Page = 1,
            int PageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            LookUpValuesSortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching LookUpValues with pagination and search options.");
            var lookUpValues = await _unitOfWork.LookUpValuesServices.GetAllLookUpValuesAsync(Page,PageSize,searchTerm,filterCriteria,sortOption);
            var totalLookUpValueCount = await _unitOfWork.LookUpValuesServices.GetTotalLookUpValueCountAsync(searchTerm,filterCriteria);

            var LookUpValuesDtos = _mapper.Map<IEnumerable<LookUpValuesDto>>(lookUpValues);

            return Ok(new
            {
                Page,
                PageSize,
                TotalRecords = totalLookUpValueCount,
                data = LookUpValuesDtos
            });
        }

        // GET: api/common/lookupvalues (no pagination)
        [HttpGet("LookUpValues")]
        public async Task<ActionResult<IEnumerable<LookUpValuesDto>>> GetLookUpValues()
        {
            _logger.LogInformation("Fetching LookUpValues.");
            var lookUpValues = await _unitOfWork.LookUpValuesServices.GetLookUpValuesAsync();
            var LookUpValuesDtos = _mapper.Map<IEnumerable<LookUpValuesDto>>(lookUpValues);

            return Ok(new
            {
                data = LookUpValuesDtos
            });
        }

        // POST: api/common/lookupvalue
        [HttpPost("lookupvalue")]
        public async Task<ActionResult<LookUpValuesDto>> CreateLookUpValue([FromBody] CreateLookUpValuesDto lookUpValue)
        {
            _logger.LogInformation("Creating a new LookUpValue.");

            if (lookUpValue == null)
            {
                _logger.LogError("LookUpValue cannot be null.");
                return BadRequest(new { message = "LookUpValue cannot be null." });
            }

            // Check if a LookUpValue already exists with the same description
            var exists = await _unitOfWork.LookUpValuesServices.CheckLookUpValueExistsAsync(lookUpValue.Description);
            if (exists)
            {
                _logger.LogWarning("A LookUpValue with the same description already exists.");
                return Conflict(new { message = "A LookUpValue with the same description already exists." });
            }

            var lookUpValueEntity = _mapper.Map<LookUp_Values>(lookUpValue);

            await _unitOfWork.LookUpValuesServices.CreateLookUpValueAsync(lookUpValueEntity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"LookUpValue created successfully with ID: {lookUpValueEntity.ValueId}");

            var LookUpValuesDto = _mapper.Map<LookUpValuesDto>(lookUpValueEntity);
            return CreatedAtAction(nameof(GetLookUpValueById), new { id = lookUpValueEntity.ValueId }, LookUpValuesDto);
        }

        // PUT: api/common/lookupvalue/{id}
        [HttpPut("lookupvalue/{id}")]
        public async Task<IActionResult> UpdateLookUpValue(int id, [FromBody] UpdateLookUpValuesDto lookUpValue)
        {
            _logger.LogInformation($"Updating LookUpValue with ID: {id}");

            // Fetch existing LookUpValue from the database
            var existingLookUpValue = await _unitOfWork.LookUpValuesServices.GetLookUpValueByIdAsync(id);
            if (existingLookUpValue == null)
            {
                _logger.LogWarning($"LookUpValue with ID: {id} not found.");
                return NotFound(new { message = "LookUpValue not found." });
            }

            // Map the updated data to the existing LookUpValue
            _mapper.Map(lookUpValue, existingLookUpValue);

            await _unitOfWork.LookUpValuesServices.UpdateLookUpValueAsync(existingLookUpValue);
            await _unitOfWork.SaveChangesAsync();

            var LookUpValuesDto = _mapper.Map<LookUpValuesDto>(existingLookUpValue);
            return Ok(new { message = "LookUpValue updated successfully.", LookUpValuesDto });
        }

        // DELETE: api/common/lookupvalue/{id}
        [HttpDelete("lookupvalue/{id}")]
        public async Task<IActionResult> DeleteLookUpValue(int id)
        {
            _logger.LogInformation($"Deleting LookUpValue with ID: {id}");
            var lookUpValue = await _unitOfWork.LookUpValuesServices.GetLookUpValueByIdAsync(id);
            if (lookUpValue == null)
            {
                _logger.LogWarning($"LookUpValue with ID: {id} not found.");
                return NotFound(new { message = "LookUpValue not found." });
            }

            await _unitOfWork.LookUpValuesServices.DeleteLookUpValueAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"LookUpValue with ID: {id} deleted successfully.");
            return Ok(new { message = "LookUpValue deleted successfully." });
        }

        // POST: api/common/lookupvalue/import
        [HttpPost("lookupvalue/import")]
        public async Task<IActionResult> ImportLookUpValues(IFormFile file)
        {
            _logger.LogInformation("Importing LookUpValues from Excel file.");

            // Validate if the file is provided
            if (file == null || file.Length == 0)
            {
                _logger.LogError("No file uploaded.");
                return BadRequest(new { message = "No file uploaded." });
            }

            try
            {
                // Call the import method and pass the file
                var response = await _unitOfWork.LookUpValuesServices.ImportLookUpValuesFromExcelAsync(file);

                // Save any changes after importing LookUpValues
                await _unitOfWork.SaveChangesAsync();

                // Log the success and return response
                _logger.LogInformation("LookUpValues imported successfully.");
                return Ok(response); // Return the detailed response from the import method
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error importing LookUpValues: {ex.Message}");
                if (ex.InnerException != null)
                {
                    _logger.LogError($"Inner exception: {ex.InnerException.Message}");
                }
                return StatusCode(500, new { message = "An error occurred while importing LookUpValues.", details = ex.Message });
            }
        }

        // GET: api/common/lookupvalue/export
        [HttpGet("lookupvalue/export")]
        public async Task<IActionResult> ExportLookUpValues()
        {
            _logger.LogInformation("Exporting LookUpValues to Excel file.");
            var fileContent = await _unitOfWork.LookUpValuesServices.ExportLookUpValuesToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "LookUpValues.xlsx");
        }

        #endregion
    }
}
