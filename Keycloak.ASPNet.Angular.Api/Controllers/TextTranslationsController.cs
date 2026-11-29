using AutoMapper;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.DTOs.TextTranslationsDTO;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TextTranslationsController : ControllerBase
    {
        //private readonly ApplicationDBContext _dbContext;

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<TextTranslationsController> _logger;
        private readonly IMapper _mapper;
        public TextTranslationsController(IUnitOfWork unitOfWork,ILogger<TextTranslationsController> logger,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        // Get all TextTranslation
        // Get paginated TextTranslations
        [HttpGet("SelectAllTextTranslation")]
        public async Task<ActionResult> GetPaginatedTextTranslations(
                  
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            TextTranslationsSortOption? sortOption = null
                )
        {
            _logger.LogInformation("Fetching LookUp_Headers with pagination, search, and sorting options.");
            var lookUpHeaders = await _unitOfWork.TextTranslationsServices.GetPaginatedTextTranslationsAsync(page, pageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.TextTranslationsServices.GetTotalTextTranslationsCountAsync(searchTerm,filterCriteria);

            var Lookup_HeaderDtos = _mapper.Map<IEnumerable<TextTranslationsDto>>(lookUpHeaders);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalCount,
                data = Lookup_HeaderDtos
            });
        }

        // Method to apply dynamic sorting based on sortField and sortOrder
        private IQueryable<TextTranslations> ApplySorting(IQueryable<TextTranslations> query, string sortField, string sortOrder)
        {
            try
            {
                // Get the property to sort by using reflection
                var parameter = Expression.Parameter(typeof(TextTranslations), "tt");
                var property = Expression.Property(parameter, sortField);
                var lambda = Expression.Lambda(property, parameter);

                // Build the order by expression based on sortOrder
                var orderByMethod = sortOrder.ToLower() == "asc"
                    ? "OrderBy"
                    : "OrderByDescending";

                var result = typeof(Queryable)
                    .GetMethods()
                    .First(m => m.Name == orderByMethod && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(TextTranslations), property.Type)
                    .Invoke(null, new object[] { query, lambda });

                return (IQueryable<TextTranslations>)result;
            }
            catch (System.Exception ex)
            {
                throw new System.Exception($"Error applying sorting: {ex.Message}");
            }
        }

        //// Get TextTranslation by ID
        [HttpGet("SelectTextTranslation/{id}")]
        public async Task<ActionResult<TextTranslations>> GetTextTranslationsById(int id)
        {
            _logger.LogInformation($"Getting LookUp_Header by ID: {id}");
            var textTranslations = await _unitOfWork.TextTranslationsServices.GetTextTranslationsById(id);
            if (textTranslations == null)
            {
                _logger.LogWarning($"LookUp_Header with ID: {id} not found.");
                return NotFound(new { message = "LookUp_Header not found." });
            }

            var TextTranslationsDto = _mapper.Map<TextTranslationsDto>(textTranslations);
            return Ok(TextTranslationsDto);
        }

        // POST: api/common/CreateTextTranslation
        [HttpPost("CreateTextTranslation")]
        public async Task<ActionResult<TextTranslationsDto>> CreateTextTranslations([FromBody] CreateTextTranslationsDto TextTranslationsDto)
        {
            _logger.LogInformation("Creating a new TextTranslation.");

            if (TextTranslationsDto == null)
            {
                _logger.LogError("TextTranslation cannot be null.");
                return BadRequest(new { message = "TextTranslation cannot be null." });
            }

            // Check if TextTranslation exists with the same title
            var exists = await _unitOfWork.TextTranslationsServices.CheckTextTranslationsAsync(TextTranslationsDto.Title);
            if (exists)
            {
                _logger.LogWarning("A TextTranslation with the same title already exists.");
                return Conflict(new { message = "A TextTranslation with the same title already exists." });
            }

            var textTranslations = _mapper.Map<TextTranslations>(TextTranslationsDto);
            await _unitOfWork.TextTranslationsServices.CreateTextTranslationsAsync(textTranslations);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"TextTranslation created successfully with ID: {textTranslations.TextId}");
            var resultDto = _mapper.Map<TextTranslationsDto>(textTranslations);
            return CreatedAtAction(nameof(GetTextTranslationsById), new { id = textTranslations.TextId }, resultDto);
        }



        //// Update an existing TextTranslation
        [HttpPut("UpdateTextTranslation{id}")]
        public async Task<ActionResult> UpdateTextTranslations(int id, [FromBody] UpdateTextTranslationsDto TextTranslationsDto)
        {
            _logger.LogInformation($"Updating TextTranslations with ID: {id}");

            var existingTextTranslations = await _unitOfWork.TextTranslationsServices.GetTextTranslationsById(id);
            if (existingTextTranslations == null)
            {
                _logger.LogWarning($"TextTranslations with ID: {id} not found.");
                return NotFound(new { message = "TextTranslations not found." });
            }

            _mapper.Map(TextTranslationsDto, existingTextTranslations);
            await _unitOfWork.TextTranslationsServices.UpdateTextTranslationsAsync(existingTextTranslations);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<TextTranslationsDto>(existingTextTranslations);
            return Ok(new { message = "TextTranslations updated successfully.", data = resultDto });
        }

        //// Delete a TextTranslation by ID
        [HttpDelete("DeleteTextTranslation{id}")]
        public async Task<ActionResult> DeleteTextTranslations(int id)
        {

            _logger.LogInformation($"Deleting TextTranslations with ID: {id}");
            var TextTranslations = await _unitOfWork.TextTranslationsServices.GetTextTranslationsById(id);
            if (TextTranslations == null)
            {
                _logger.LogWarning($"TextTranslations with ID: {id} not found.");
                return NotFound(new { message = "TextTranslations not found." });
            }

            await _unitOfWork.TextTranslationsServices.DeleteTextTranslationsAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"TextTranslations with ID: {id} deleted successfully.");
            return Ok(new { message = "TextTranslations deleted successfully." });
        }

        [HttpGet("ExportTextTranslations/export")]
        public async Task<IActionResult> ExportTextTranslations()
        {
            _logger.LogInformation("Exporting TextTranslations to Excel file.");
            var fileContent = await _unitOfWork.TextTranslationsServices.ExportTextTranslationsToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "TextTranslations.xlsx");
        }


        // POST: api/common/TextTranslations/import
        [HttpPost("ImportTextTranslations/import")]
        public async Task<IActionResult> ImportTextTranslations(IFormFile file)
        {
            _logger.LogInformation("Importing TextTranslations from Excel file.");

            // Validate if the file is provided
            if (file == null || file.Length == 0)
            {
                _logger.LogError("No file uploaded.");
                return BadRequest(new { message = "No file uploaded." });
            }

            try
            {
                // Call the import method and pass the file
                var response = await _unitOfWork.TextTranslationsServices.ImportTextTranslationsFromExcelAsync(file);

                // Save any changes after importing CategoryPoints
                await _unitOfWork.SaveChangesAsync();

                // Log the success and return response
                _logger.LogInformation("TextTranslations imported successfully.");
                return Ok(response); // Return the detailed response from the import method
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error importing TextTranslations: {ex.Message}");
                if (ex.InnerException != null)
                {
                    _logger.LogError($"Inner exception: {ex.InnerException.Message}");
                }
                return StatusCode(500, new { message = "An error occurred while importing TextTranslations.", details = ex.Message });
            }
        }
    }
}