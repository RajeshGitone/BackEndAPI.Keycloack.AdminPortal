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
    [Route("api/legalagreements")]
    [ApiController]
    public class LegalAgreementController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<LegalAgreementController> _logger;
        private readonly IMapper _mapper;

        public LegalAgreementController(IUnitOfWork unitOfWork, ILogger<LegalAgreementController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region LegalAgreement Operations

        // GET: api/legalagreements/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<LookUpValuesDto>> GetLegalAgreementById(int id)
        {
            _logger.LogInformation($"Getting Legal Agreement by ID: {id}");
            var legalAgreement = await _unitOfWork.LegalAgreementsServices.GetLegalAgreementByIdAsync(id);
            if (legalAgreement == null)
            {
                _logger.LogWarning($"Legal Agreement with ID: {id} not found.");
                return NotFound(new { message = "Legal Agreement not found." });
            }

            var legalAgreementDto = _mapper.Map<LookUpValuesDto>(legalAgreement);
            return Ok(legalAgreementDto);
        }

        // GET: api/legalagreements (paginated)
        [HttpGet("SelectAllLegalAgreements")]
        public async Task<ActionResult<IEnumerable<LookUpValuesDto>>> GetLegalAgreements(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            LegalAgreementsSortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching Legal Agreements with pagination, search, and sorting options.");
            var legalAgreements = await _unitOfWork.LegalAgreementsServices.GetAllLegalAgreementsAsync(page, pageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.LegalAgreementsServices.GetTotalLegalAgreementsCountAsync(searchTerm,filterCriteria);

            if (totalCount == 0)
            {
                _logger.LogWarning($"No data found");
                return NotFound("no data found");
            }

            var legalAgreementDtos = _mapper.Map<IEnumerable<LookUpValuesDto>>(legalAgreements);

            return Ok(new
            {
                page,
                pageSize,
                TotalRecords = totalCount,
                data = legalAgreementDtos
            });
        }

        // GET: api/legalagreements (no pagination)
        [HttpGet("legalagreements/all")]
        public async Task<ActionResult<IEnumerable<LookUpValuesDto>>> GetAllLegalAgreements()
        {
            _logger.LogInformation("Fetching all Legal Agreements.");
            var legalAgreements = await _unitOfWork.LegalAgreementsServices.GetLegalAgreementsAsync();
            var legalAgreementDtos = _mapper.Map<IEnumerable<LookUpValuesDto>>(legalAgreements);

            return Ok(new { data = legalAgreementDtos });
        }

        // POST: api/legalagreements
        [HttpPost]
        public async Task<ActionResult<LookUpValuesDto>> CreateLegalAgreement([FromBody] CreateLookUpValuesDto legalAgreementDto)
        {
            _logger.LogInformation("Creating a new Legal Agreement.");

            if (legalAgreementDto == null)
            {
                _logger.LogError("Legal Agreement cannot be null.");
                return BadRequest(new { message = "Legal Agreement cannot be null." });
            }

            var legalAgreement = _mapper.Map<LookUp_Values>(legalAgreementDto);
            await _unitOfWork.LegalAgreementsServices.CreateLegalAgreementAsync(legalAgreement);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Legal Agreement created successfully with ID: {legalAgreement.ValueId}");
            var resultDto = _mapper.Map<LookUpValuesDto>(legalAgreement);
            return CreatedAtAction(nameof(GetLegalAgreementById), new { id = legalAgreement.ValueId }, resultDto);
        }

        // PUT: api/legalagreements/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLegalAgreement(int id, [FromBody] UpdateLookUpValuesDto legalAgreementDto)
        {
            _logger.LogInformation($"Updating Legal Agreement with ID: {id}");

            var existingLegalAgreement = await _unitOfWork.LegalAgreementsServices.GetLegalAgreementByIdAsync(id);
            if (existingLegalAgreement == null)
            {
                _logger.LogWarning($"Legal Agreement with ID: {id} not found.");
                return NotFound(new { message = "Legal Agreement not found." });
            }

            _mapper.Map(legalAgreementDto, existingLegalAgreement);
            await _unitOfWork.LegalAgreementsServices.UpdateLegalAgreementAsync(existingLegalAgreement);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<LookUpValuesDto>(existingLegalAgreement);
            return Ok(new { message = "Legal Agreement updated successfully.", data = resultDto });
        }

        // DELETE: api/legalagreements/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLegalAgreement(int id)
        {
            _logger.LogInformation($"Deleting Legal Agreement with ID: {id}");
            var legalAgreement = await _unitOfWork.LegalAgreementsServices.GetLegalAgreementByIdAsync(id);
            if (legalAgreement == null)
            {
                _logger.LogWarning($"Legal Agreement with ID: {id} not found.");
                return NotFound(new { message = "Legal Agreement not found." });
            }

            await _unitOfWork.LegalAgreementsServices.DeleteLegalAgreementAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Legal Agreement with ID: {id} deleted successfully.");
            return Ok(new { message = "Legal Agreement deleted successfully." });
        }

        // POST: api/legalagreements/import
        [HttpPost("import")]
        public async Task<IActionResult> ImportLegalAgreements(IFormFile file)
        {
            _logger.LogInformation("Importing Legal Agreements from Excel file.");

            if (file == null || file.Length == 0)
            {
                _logger.LogError("No file uploaded.");
                return BadRequest(new { message = "No file uploaded." });
            }

            try
            {
                var response = await _unitOfWork.LegalAgreementsServices.ImportLegalAgreementsFromExcelAsync(file);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Legal Agreements imported successfully.");
                return Ok(response); // Return response from import method
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error importing Legal Agreements: {ex.Message}");
                return StatusCode(500, new { message = "An error occurred while importing Legal Agreements.", details = ex.Message });
            }
        }

        // GET: api/legalagreements/export
        [HttpGet("export")]
        public async Task<IActionResult> ExportLegalAgreements()
        {
            _logger.LogInformation("Exporting Legal Agreements to Excel file.");
            var fileContent = await _unitOfWork.LegalAgreementsServices.ExportLegalAgreementsToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "LegalAgreements.xlsx");
        }

        #endregion
    }
}
