using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.Extensions.Logging;


namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    public class BankController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BankController> _logger;
        private readonly IMapper _mapper;

        public BankController(IUnitOfWork unitOfWork, ILogger<BankController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region Bank Operations

        // GET: api/common/bank/{id}
        [HttpGet("bank/{id}")]
        public async Task<ActionResult<BankDto>> GetBankById(int id)
        {
            _logger.LogInformation($"Getting bank by ID: {id}");
            var bank = await _unitOfWork.BanksServices.GetBankByIdAsync(id);
            if (bank == null)
            {
                _logger.LogWarning($"Bank with ID: {id} not found.");
                return NotFound(new { message = "Bank not found." });
            }

            var bankDto = _mapper.Map<BankDto>(bank);
            return Ok(bankDto);
        }

        // GET: api/common/banks
        [HttpGet("GetAllBanks")]
        public async Task<ActionResult<IEnumerable<BankDto>>> GetBanks(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null)
        {
            _logger.LogInformation("Fetching banks with pagination and search options.");
            var banks = await _unitOfWork.BanksServices.GetAllBanksAsync(page, pageSize, searchTerm, filterCriteria);
            var totalBankCount = await _unitOfWork.BanksServices.GetTotalBankCountAsync(searchTerm, filterCriteria);

            var bankDtos = _mapper.Map<IEnumerable<BankDto>>(banks);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalBankCount,
                data = bankDtos
            });
        }

        // GET: api/common/banks (no pagination)
        [HttpGet("Banks")]
        public async Task<ActionResult<IEnumerable<BankDto>>> GetBanks()
        {
            _logger.LogInformation("Fetching banks.");
            var banks = await _unitOfWork.BanksServices.GetBanksAsync();
            var bankDtos = _mapper.Map<IEnumerable<BankDto>>(banks);

            return Ok(new
            {
                data = bankDtos
            });
        }

        // POST: api/common/bank
        [HttpPost("bank")]
        public async Task<ActionResult<BankDto>> CreateBank([FromBody] CreateBankDto bank)
        {
            _logger.LogInformation("Creating a new bank.");

            if (bank == null)
            {
                _logger.LogError("Bank cannot be null.");
                return BadRequest(new { message = "Bank cannot be null." });
            }

            // Check if a bank already exists with the same name
            var exists = await _unitOfWork.BanksServices.CheckBankExistsAsync(bank.BankName);
            if (exists)
            {
                _logger.LogWarning("A bank with the same name already exists.");
                return Conflict(new { message = "A bank with the same name already exists." });
            }

            var bankEntity = _mapper.Map<Banks>(bank);

            await _unitOfWork.BanksServices.CreateBankAsync(bankEntity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Bank created successfully with ID: {bankEntity.BankID}");

            var bankDto = _mapper.Map<BankDto>(bankEntity);
            return CreatedAtAction(nameof(GetBankById), new { id = bankEntity.BankID }, bankDto);
        }

        // PUT: api/common/bank/{id}
        [HttpPut("bank/{id}")]
        public async Task<IActionResult> UpdateBank(int id, [FromBody] UpdateBankDto bank)
        {
            _logger.LogInformation($"Updating bank with ID: {id}");

            // Fetch existing bank from the database
            var existingBank = await _unitOfWork.BanksServices.GetBankByIdAsync(id);
            if (existingBank == null)
            {
                _logger.LogWarning($"Bank with ID: {id} not found.");
                return NotFound(new { message = "Bank not found." });
            }

            // Map the updated data to the existing bank
            _mapper.Map(bank, existingBank);

            await _unitOfWork.BanksServices.UpdateBankAsync(existingBank);
            await _unitOfWork.SaveChangesAsync();

            var bankDto = _mapper.Map<BankDto>(existingBank);
            return Ok(new { message = "Bank updated successfully.", bankDto });
        }

        // DELETE: api/common/bank/{id}
        [HttpDelete("bank/{id}")]
        public async Task<IActionResult> DeleteBank(int id)
        {
            _logger.LogInformation($"Deleting bank with ID: {id}");
            var bank = await _unitOfWork.BanksServices.GetBankByIdAsync(id);
            if (bank == null)
            {
                _logger.LogWarning($"Bank with ID: {id} not found.");
                return NotFound(new { message = "Bank not found." });
            }

            await _unitOfWork.BanksServices.DeleteBankAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Bank with ID: {id} deleted successfully.");
            return Ok(new { message = "Bank deleted successfully." });
        }

        // POST: api/common/bank/import
        [HttpPost("bank/import")]
        public async Task<IActionResult> ImportBanks(IFormFile file)
        {
            _logger.LogInformation("Importing banks from Excel file.");

            // Validate if the file is provided
            if (file == null || file.Length == 0)
            {
                _logger.LogError("No file uploaded.");
                return BadRequest(new { message = "No file uploaded." });
            }

            try
            {
                // Call the import method and pass the file
                var response = await _unitOfWork.BanksServices.ImportBanksFromExcelAsync(file);

                // Save any changes after importing banks
                await _unitOfWork.SaveChangesAsync();

                // Log the success and return response
                _logger.LogInformation("Banks imported successfully.");
                return Ok(response); // Return the detailed response from the import method
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error importing banks: {ex.Message}");
                if (ex.InnerException != null)
                {
                    _logger.LogError($"Inner exception: {ex.InnerException.Message}");
                }
                return StatusCode(500, new { message = "An error occurred while importing banks.", details = ex.Message });
            }
        }

        // GET: api/common/bank/export
        [HttpGet("bank/export")]
        public async Task<IActionResult> ExportBanks()
        {
            _logger.LogInformation("Exporting banks to Excel file.");
            var fileContent = await _unitOfWork.BanksServices.ExportBanksToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Banks.xlsx");
        }

        #endregion
    }
}
