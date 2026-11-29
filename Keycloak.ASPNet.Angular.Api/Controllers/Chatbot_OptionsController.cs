using AutoMapper;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.DTOs.Chatbot_OptionsDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.RequestStagesDTO;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;


namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Chatbot_OptionsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<Chatbot_OptionsController> _logger;
        private readonly IMapper _mapper;

        public Chatbot_OptionsController(IUnitOfWork unitOfWork,ILogger<Chatbot_OptionsController> logger,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        // Get all Chatbot_Options
        [HttpGet("GetChatbot_OptionsPagination")]
        public async Task<ActionResult> GetChatbot_OptionsPagination(
            int page = 1, // Page number for pagination
            int pageSize = 15, // Number of items per page
            string? searchTerm = null,  // Optional search term for global search
            string? filterCriteria = null, // Optional filter criteria
            Chatbot_OptionsSortOption? sortOption = null
 )
        {
            _logger.LogInformation("Fetching Chatbot_Options with pagination, search, and sorting options.");
            var chatbot_Options = await _unitOfWork.ChatbotOptionsServices.GetChatbot_OptionsPaginationAsync(page, pageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.ChatbotOptionsServices.GetTotalChatbot_OptionsCountAsync(searchTerm,filterCriteria);

            var chatbot_OptionsDto = _mapper.Map<IEnumerable<Chatbot_OptionsDto>>(chatbot_Options);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalCount,
                data = chatbot_OptionsDto
            });
        }
        // GET: api/common/chatbotoptions/all
        [HttpGet("chatbotoptions/all")]
        public async Task<ActionResult<IEnumerable<Chatbot_OptionsDto>>> GetAllChatbotOptionsAsync()
        {
            _logger.LogInformation("Fetching all chatbot options without pagination, search, or sort options.");

            // Get all chatbot options from the service (no pagination, filters, or sorting)
            var chatbotOptions = await _unitOfWork.ChatbotOptionsServices.GetChatbot_OptionsPaginationAsync(1, int.MaxValue, null, null, null);

            // Map the Chatbot_Options entities to Chatbot_OptionsDto for the response
            var chatbotOptionsDtos = _mapper.Map<IEnumerable<Chatbot_OptionsDto>>(chatbotOptions);

            return Ok(chatbotOptionsDtos);
        }


        // Get a Chatbot_Options by ID
        [HttpGet("SelectChatbot_Options{id}")]
        public async Task<ActionResult<Chatbot_Options>> GetChatbot_OptionsById(int id)
        {
            _logger.LogInformation($"Getting Chatbot_Options by ID: {id}");
            var chatbot_Options = await _unitOfWork.ChatbotOptionsServices.GetChatbot_OptionsByIdAsync(id);
            if (chatbot_Options == null)
            {
                _logger.LogWarning($"Chatbot_Options with ID: {id} not found.");
                return NotFound(new { message = "Chatbot_Options not found." });
            }

            var chatbot_OptionsDto = _mapper.Map<Chatbot_OptionsDto>(chatbot_Options);
            return Ok(chatbot_OptionsDto);
        }

        //POST : api/common/Chatbot_Options
        [HttpPost("CreateChatbot_Options")]
        public async Task<ActionResult<Chatbot_OptionsDto>> CreateChatbot_Options([FromBody] CreateChatbot_OptionsDto chatbot_OptionsDto)
        {
            _logger.LogInformation($"Creating a new Chatbot_Options");
            if (chatbot_OptionsDto == null)
            {
                _logger.LogWarning($"Chatbot_Options cannot be null");
                return BadRequest(new { message = "Chatbot_Options cannot be null." });
            }

            var chatbot_Options = _mapper.Map<Chatbot_Options>(chatbot_OptionsDto);
            await _unitOfWork.ChatbotOptionsServices.CreateChatbot_OptionsAsync(chatbot_Options);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Chatbot_Options created successfully");
            var chatbotOptionsDto = _mapper.Map<Chatbot_OptionsDto>(chatbot_Options);
            return CreatedAtAction(nameof(GetChatbot_OptionsById), new { id = chatbot_Options.OptionId }, chatbotOptionsDto);
        }

        // PUT: api/common/Chatbot_Options/{id}
        [HttpPut("UpdateChatbot_Options/{id}")]
        public async Task<IActionResult> UpdateChatbot_Options(int id, [FromBody] UpdateChatbot_OptionsDto chatbot_OptionsDto)
        {
            _logger.LogInformation($"Updating Chatbot_Options with ID: {id}");

            var existingChatbot_Options = await _unitOfWork.ChatbotOptionsServices.GetChatbot_OptionsByIdAsync(id);
            if (existingChatbot_Options == null)
            {
                _logger.LogWarning($"Chatbot_Options with ID: {id} not found.");
                return NotFound(new { message = "Chatbot_Options not found." });
            }

            _mapper.Map(chatbot_OptionsDto, existingChatbot_Options);
            await _unitOfWork.ChatbotOptionsServices.UpdateChatbot_OptionsAsync(existingChatbot_Options);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<Chatbot_OptionsDto>(existingChatbot_Options);
            return Ok(new { message = "Chatbot_Options updated successfully.", data = resultDto });
        }

        // DELETE: api/common/Chatbot_Options/{id}
        [HttpDelete("DeleteChatbot_Options/{id}")]
        public async Task<IActionResult> DeleteChatbot_Options(int id)
        {
            _logger.LogInformation($"Deleting Chatbot_Options with ID: {id}");
            var existingChatbot_Options = await _unitOfWork.ChatbotOptionsServices.GetChatbot_OptionsByIdAsync(id);
            if (existingChatbot_Options == null)
            {
                _logger.LogWarning($"Chatbot_Options with ID: {id} not found.");
                return NotFound(new { message = "Chatbot_Options not found." });
            }

            await _unitOfWork.ChatbotOptionsServices.DeleteChatbot_OptionsAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Chatbot_Options with ID: {id} deleted successfully.");
            return Ok(new { message = "Chatbot_Options deleted successfully." });
        }

        // GET: api/common/Chatbot_Options/export
        [HttpGet("ExportChatbot_OptionsToExcel/export")]
        public async Task<IActionResult> ExportChatbot_OptionsToExcel()
        {
            _logger.LogInformation("Exporting Chatbot_Options to Excel file.");
            var fileContent = await _unitOfWork.ChatbotOptionsServices.ExportChatbot_OptionsToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Chatbot_Options.xlsx");
        }
    }
}
