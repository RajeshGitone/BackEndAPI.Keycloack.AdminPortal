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

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/AppDownloads")]
    [ApiController]
    public class AppDownloadsController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AppDownloadsController> _logger;
        private readonly IMapper _mapper;

        public AppDownloadsController(IUnitOfWork unitOfWork, ILogger<AppDownloadsController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region AppDownloads Operations

        // GET: api/AppDownloads/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<AppDownloadsDto>> GetAppDownloadById(int id)
        {
            _logger.LogInformation($"Getting AppDownload by ID: {id}");
            var appDownload = await _unitOfWork.AppDownloadsServices.GetAppDownloadByIdAsync(id);
            if (appDownload == null)
            {
                _logger.LogWarning($"AppDownload with ID: {id} not found.");
                return NotFound(new { message = "AppDownload not found." });
            }

            var appDownloadDto = _mapper.Map<AppDownloadsDto>(appDownload);
            return Ok(appDownloadDto);
        }

        // GET: api/AppDownloads (paginated)
        [HttpGet("SelectAllAppDownloads")]
        public async Task<ActionResult<IEnumerable<AppDownloadsDto>>> GetAppDownloads(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            AppDownloadsSortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching AppDownloads with pagination, search, and sorting options.");
            var appDownloads = await _unitOfWork.AppDownloadsServices.GetAppDownloadsAsync(page, pageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.AppDownloadsServices.GetTotalAppDownloadsCountAsync(searchTerm,filterCriteria);

            var appDownloadDtos = _mapper.Map<IEnumerable<AppDownloadsDto>>(appDownloads);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalCount,
                data = appDownloadDtos
            });
        }

        // GET: api/AppDownloads (no pagination)
        [HttpGet("AppDownloads/all")]
        public async Task<ActionResult<IEnumerable<AppDownloadsDto>>> GetAllAppDownloads()
        {
            _logger.LogInformation("Fetching all AppDownloads.");
            var appDownloads = await _unitOfWork.AppDownloadsServices.GetAllAppDownloadsAsync();
            var appDownloadDtos = _mapper.Map<IEnumerable<AppDownloadsDto>>(appDownloads);

            return Ok(new { data = appDownloadDtos });
        }

        // POST: api/AppDownloads
        [HttpPost]
        public async Task<ActionResult<AppDownloadsDto>> CreateAppDownload([FromBody] CreateAppDownloadsDto appDownloadDto)
        {
            _logger.LogInformation("Creating a new AppDownload.");

            if (appDownloadDto == null)
            {
                _logger.LogError("AppDownload cannot be null.");
                return BadRequest(new { message = "AppDownload cannot be null." });
            }

            var appDownload = _mapper.Map<AppDownloads>(appDownloadDto);
            await _unitOfWork.AppDownloadsServices.CreateAppDownloadAsync(appDownload);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"AppDownload created successfully with ID: {appDownload.Id}");
            var resultDto = _mapper.Map<AppDownloadsDto>(appDownload);
            return CreatedAtAction(nameof(GetAppDownloadById), new { id = appDownload.Id }, resultDto);
        }

        // PUT: api/AppDownloads/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAppDownload(int id, [FromBody] UpdateAppDownloadsDto appDownloadDto)
        {
            _logger.LogInformation($"Updating AppDownload with ID: {id}");

            var existingAppDownload = await _unitOfWork.AppDownloadsServices.GetAppDownloadByIdAsync(id);
            if (existingAppDownload == null)
            {
                _logger.LogWarning($"AppDownload with ID: {id} not found.");
                return NotFound(new { message = "AppDownload not found." });
            }

            _mapper.Map(appDownloadDto, existingAppDownload);
            await _unitOfWork.AppDownloadsServices.UpdateAppDownloadAsync(existingAppDownload);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<AppDownloadsDto>(existingAppDownload);
            return Ok(new { message = "AppDownload updated successfully.", data = resultDto });
        }

        // DELETE: api/AppDownloads/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAppDownload(int id)
        {
            _logger.LogInformation($"Deleting AppDownload with ID: {id}");
            var appDownload = await _unitOfWork.AppDownloadsServices.GetAppDownloadByIdAsync(id);
            if (appDownload == null)
            {
                _logger.LogWarning($"AppDownload with ID: {id} not found.");
                return NotFound(new { message = "AppDownload not found." });
            }

            await _unitOfWork.AppDownloadsServices.DeleteAppDownloadAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"AppDownload with ID: {id} deleted successfully.");
            return Ok(new { message = "AppDownload deleted successfully." });
        }

        // POST: api/AppDownloads/import
        [HttpPost("import")]
        public async Task<IActionResult> ImportAppDownloads(IFormFile file)
        {
            _logger.LogInformation("Importing AppDownloads from Excel file.");

            if (file == null || file.Length == 0)
            {
                _logger.LogError("No file uploaded.");
                return BadRequest(new { message = "No file uploaded." });
            }

            try
            {
                var response = await _unitOfWork.AppDownloadsServices.ImportAppDownloadsFromExcelAsync(file);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("AppDownloads imported successfully.");
                return Ok(response); // Return response from import method
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error importing AppDownloads: {ex.Message}");
                return StatusCode(500, new { message = "An error occurred while importing AppDownloads.", details = ex.Message });
            }
        }

        // GET: api/AppDownloads/export
        [HttpGet("export")]
        public async Task<IActionResult> ExportAppDownloads()
        {
            _logger.LogInformation("Exporting AppDownloads to Excel file.");
            var fileContent = await _unitOfWork.AppDownloadsServices.ExportAppDownloadsToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "AppDownloads.xlsx");
        }

        #endregion
    }
}
