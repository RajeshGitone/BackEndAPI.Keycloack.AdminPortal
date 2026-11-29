using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.DTOs.Lookup_ValuesDTO;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/UOMs")]
    [ApiController]
    public class UOMController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UOMController> _logger;
        private readonly IMapper _mapper;

        public UOMController(IUnitOfWork unitOfWork, ILogger<UOMController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region UOM Operations

        // GET: api/UOMs/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<LookUpValuesDto>> GetUOMById(int id)
        {
            _logger.LogInformation($"Getting UOM by ID: {id}");
            var uom = await _unitOfWork.UOMsServices.GetUOMByIdAsync(id);
            if (uom == null)
            {
                _logger.LogWarning($"UOM with ID: {id} not found.");
                return NotFound(new { message = "UOM not found." });
            }

            var uomDto = _mapper.Map<LookUpValuesDto>(uom);
            return Ok(uomDto);
        }

        // GET: api/UOMs (paginated)
        [HttpGet("SelectAllUOMs")]
        public async Task<ActionResult<IEnumerable<LookUpValuesDto>>> GetUOMs(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            UOMSortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching UOMs with pagination, search, and sorting options.");
            var uoms = await _unitOfWork.UOMsServices.GetAllUOMsAsync(page, pageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.UOMsServices.GetTotalUOMCountAsync(searchTerm,filterCriteria);

            var uomDtos = _mapper.Map<IEnumerable<LookUpValuesDto>>(uoms);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalCount,
                data = uomDtos
            });
        }

        // GET: api/UOMs (no pagination)
        [HttpGet("UOMs/all")]
        public async Task<ActionResult<IEnumerable<LookUpValuesDto>>> GetAllUOMs()
        {
            _logger.LogInformation("Fetching all UOMs.");
            var uoms = await _unitOfWork.UOMsServices.GetUOMsAsync();
            var uomDtos = _mapper.Map<IEnumerable<LookUpValuesDto>>(uoms);

            //return Ok(new { data = uomDtos });
            return Ok(uomDtos);
        }

        // POST: api/UOMs
        [HttpPost]
        public async Task<ActionResult<LookUpValuesDto>> CreateUOM([FromBody] CreateLookUpValuesDto uomDto)
        {
            _logger.LogInformation("Creating a new UOM.");

            if (uomDto == null)
            {
                _logger.LogError("UOM cannot be null.");
                return BadRequest(new { message = "UOM cannot be null." });
            }

            var uom = _mapper.Map<LookUp_Values>(uomDto);
            await _unitOfWork.UOMsServices.CreateUOMAsync(uom);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"UOM created successfully with ID: {uom.ValueId}");
            var resultDto = _mapper.Map<LookUpValuesDto>(uom);
            return CreatedAtAction(nameof(GetUOMById), new { id = uom.ValueId }, resultDto);
        }

        // PUT: api/UOMs/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUOM(int id, [FromBody] UpdateLookUpValuesDto uomDto)
        {
            _logger.LogInformation($"Updating UOM with ID: {id}");

            var existingUOM = await _unitOfWork.UOMsServices.GetUOMByIdAsync(id);
            if (existingUOM == null)
            {
                _logger.LogWarning($"UOM with ID: {id} not found.");
                return NotFound(new { message = "UOM not found." });
            }

            _mapper.Map(uomDto, existingUOM);
            await _unitOfWork.UOMsServices.UpdateUOMAsync(existingUOM);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<LookUpValuesDto>(existingUOM);
            return Ok(new { message = "UOM updated successfully.", data = resultDto });
        }

        // DELETE: api/UOMs/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUOM(int id)
        {
            _logger.LogInformation($"Deleting UOM with ID: {id}");
            var uom = await _unitOfWork.UOMsServices.GetUOMByIdAsync(id);
            if (uom == null)
            {
                _logger.LogWarning($"UOM with ID: {id} not found.");
                return NotFound(new { message = "UOM not found." });
            }

            await _unitOfWork.UOMsServices.DeleteUOMAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"UOM with ID: {id} deleted successfully.");
            return Ok(new { message = "UOM deleted successfully." });
        }

        // POST: api/UOMs/import
        [HttpPost("import")]
        public async Task<IActionResult> ImportUOMs(IFormFile file)
        {
            _logger.LogInformation("Importing UOMs from Excel file.");

            if (file == null || file.Length == 0)
            {
                _logger.LogError("No file uploaded.");
                return BadRequest(new { message = "No file uploaded." });
            }

            try
            {
                var response = await _unitOfWork.UOMsServices.ImportUOMsFromExcelAsync(file);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("UOMs imported successfully.");
                return Ok(response); // Return response from import method
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error importing UOMs: {ex.Message}");
                return StatusCode(500, new { message = "An error occurred while importing UOMs.", details = ex.Message });
            }
        }

        // GET: api/UOMs/export
        [HttpGet("export")]
        public async Task<IActionResult> ExportUOMs()
        {
            _logger.LogInformation("Exporting UOMs to Excel file.");
            var fileContent = await _unitOfWork.UOMsServices.ExportUOMsToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "UOMs.xlsx");
        }

        #endregion
    }
}
