using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Keycloak.ASPNet.Angular.Api.DTOS;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/LookupHeader")]
    [ApiController]
    public class LookUpHeaderController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<LookUpHeaderController> _logger;
        private readonly IMapper _mapper;

        public LookUpHeaderController(IUnitOfWork unitOfWork, ILogger<LookUpHeaderController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region LookUp_Header Operations

        // GET: api/common/LookupHeader/{id}
        [HttpGet("LookupHeader/{id}")]
        public async Task<ActionResult<Lookup_HeaderDto>> GetLookUpHeaderById(int id)
        {
            _logger.LogInformation($"Getting LookUp_Header by ID: {id}");
            var lookUpHeader = await _unitOfWork.LookUpHeaderServices.GetLookUpHeaderByIdAsync(id);
            if (lookUpHeader == null)
            {
                _logger.LogWarning($"LookUp_Header with ID: {id} not found.");
                return NotFound(new { message = "LookUp_Header not found." });
            }

            var Lookup_HeaderDto = _mapper.Map<Lookup_HeaderDto>(lookUpHeader);
            return Ok(Lookup_HeaderDto);
        }

        // GET: api/common/LookupHeaders (paginated)
        [HttpGet("SelectAllLookupHeader")]
        public async Task<ActionResult<IEnumerable<Lookup_HeaderDto>>> GetLookUpHeaders(
            int Page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            LookUpHeaderSortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching LookUp_Headers with pagination, search, and sorting options.");
            var lookUpHeaders = await _unitOfWork.LookUpHeaderServices.GetLookUpHeadersAsync(Page, pageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.LookUpHeaderServices.GetTotalLookUpHeaderCountAsync(searchTerm,filterCriteria);

            var Lookup_HeaderDtos = _mapper.Map<IEnumerable<Lookup_HeaderDto>>(lookUpHeaders);

            return Ok(new
            {
                Page,
                pageSize,
                TotalRecords = totalCount,
                data = Lookup_HeaderDtos
            });
        }

        // GET: api/common/LookupHeaders (no pagination)
        [HttpGet("LookupHeaders/all")]
        public async Task<ActionResult<IEnumerable<Lookup_HeaderDto>>> GetAllLookUpHeaders()
        {
            _logger.LogInformation("Fetching all LookUp_Headers.");
            var lookUpHeaders = await _unitOfWork.LookUpHeaderServices.GetAllLookUpHeadersAsync();
            var Lookup_HeaderDtos = _mapper.Map<IEnumerable<Lookup_HeaderDto>>(lookUpHeaders);

            return Ok(new { data = Lookup_HeaderDtos });
        }

        // POST: api/common/LookupHeader
        [HttpPost("LookupHeader")]
        public async Task<ActionResult<Lookup_HeaderDto>> CreateLookUpHeader([FromBody] CreateLookup_HeaderDto Lookup_HeaderDto)
        {
            _logger.LogInformation("Creating a new LookUp_Header.");

            if (Lookup_HeaderDto == null)
            {
                _logger.LogError("LookUp_Header cannot be null.");
                return BadRequest(new { message = "LookUp_Header cannot be null." });
            }

            // Check if LookUp_Header exists with the same description
            var exists = await _unitOfWork.LookUpHeaderServices.CheckLookUpHeaderExistsAsync(Lookup_HeaderDto.Description);
            if (exists)
            {
                _logger.LogWarning("A LookUp_Header with the same description already exists.");
                return Conflict(new { message = "A LookUp_Header with the same description already exists." });
            }

            var lookUpHeader = _mapper.Map<LookUp_Header>(Lookup_HeaderDto);
            await _unitOfWork.LookUpHeaderServices.CreateLookUpHeaderAsync(lookUpHeader);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"LookUp_Header created successfully with ID: {lookUpHeader.LookId}");
            var resultDto = _mapper.Map<Lookup_HeaderDto>(lookUpHeader);
            return CreatedAtAction(nameof(GetLookUpHeaderById), new { id = lookUpHeader.LookId }, resultDto);
        }

        // PUT: api/common/LookupHeader/{id}
        [HttpPut("LookupHeader/{id}")]
        public async Task<IActionResult> UpdateLookUpHeader(int id, [FromBody] UpdateLookup_HeaderDto Lookup_HeaderDto)
        {
            _logger.LogInformation($"Updating LookUp_Header with ID: {id}");

            var existingLookUpHeader = await _unitOfWork.LookUpHeaderServices.GetLookUpHeaderByIdAsync(id);
            if (existingLookUpHeader == null)
            {
                _logger.LogWarning($"LookUp_Header with ID: {id} not found.");
                return NotFound(new { message = "LookUp_Header not found." });
            }

            _mapper.Map(Lookup_HeaderDto, existingLookUpHeader);
            await _unitOfWork.LookUpHeaderServices.UpdateLookUpHeaderAsync(existingLookUpHeader);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<Lookup_HeaderDto>(existingLookUpHeader);
            return Ok(new { message = "LookUp_Header updated successfully.", data = resultDto });
        }

        // DELETE: api/common/LookupHeader/{id}
        [HttpDelete("LookupHeader/{id}")]
        public async Task<IActionResult> DeleteLookUpHeader(int id)
        {
            _logger.LogInformation($"Deleting LookUp_Header with ID: {id}");
            var lookUpHeader = await _unitOfWork.LookUpHeaderServices.GetLookUpHeaderByIdAsync(id);
            if (lookUpHeader == null)
            {
                _logger.LogWarning($"LookUp_Header with ID: {id} not found.");
                return NotFound(new { message = "LookUp_Header not found." });
            }

            await _unitOfWork.LookUpHeaderServices.DeleteLookUpHeaderAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"LookUp_Header with ID: {id} deleted successfully.");
            return Ok(new { message = "LookUp_Header deleted successfully." });
        }

        // POST: api/common/LookupHeader/import
        [HttpPost("LookupHeader/import")]
        public async Task<IActionResult> ImportLookUpHeaders(IFormFile file)
        {
            _logger.LogInformation("Importing LookUp_Headers from Excel file.");

            if (file == null || file.Length == 0)
            {
                _logger.LogError("No file uploaded.");
                return BadRequest(new { message = "No file uploaded." });
            }

            try
            {
                var response = await _unitOfWork.LookUpHeaderServices.ImportLookUpHeadersFromExcelAsync(file);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("LookUp_Headers imported successfully.");
                return Ok(response); // Return response from import method
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error importing LookUp_Headers: {ex.Message}");
                return StatusCode(500, new { message = "An error occurred while importing LookUp_Headers.", details = ex.Message });
            }
        }

        // GET: api/common/LookupHeader/export
        [HttpGet("LookupHeader/export")]
        public async Task<IActionResult> ExportLookUpHeaders()
        {
            _logger.LogInformation("Exporting LookUp_Headers to Excel file.");
            var fileContent = await _unitOfWork.LookUpHeaderServices.ExportLookUpHeadersToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "LookUpHeaders.xlsx");
        }

        #endregion
    }
}
