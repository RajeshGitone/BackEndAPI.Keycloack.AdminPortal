using AutoMapper;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.DTOs.Chatbot_OptionsDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.Chatbot_QandADTO;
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
    public class Chatbot_QandAController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<Chatbot_QandAController> _logger;
        private readonly IMapper _mapper;

        public Chatbot_QandAController(IUnitOfWork unitOfWork,ILogger<Chatbot_QandAController> logger,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
            
        }
        // Get all Chatbot_Options
        [HttpGet("GetChatbotQandAPagination")]
        public async Task<ActionResult> GetChatbotQandAPagination(
            int page = 1, // Page number for pagination
            int pageSize = 15, // Number of items per page
            string? searchTerm = null,  // Optional search term for global search
            string? filterCriteria = null, // Optional filter criteria
            Chatbot_QandASortOption? sortOption = null
 )
        {
            _logger.LogInformation("Fetching Chatbot_QandA with pagination, search, and sorting options.");
            var chatbot_QandA = await _unitOfWork.ChatbotQandAServices.GetChatbotQandAPaginationAsync(page, pageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.ChatbotQandAServices.GetTotalChatbotQandACountAsync(searchTerm,filterCriteria);

            var chatbot_QandADto = _mapper.Map<IEnumerable<Chatbot_QandADto>>(chatbot_QandA);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalCount,
                data = chatbot_QandADto
            });
        }



        // Get a Chatbot_QandA by ID
        [HttpGet("GetChatbotQandAById")]
        public async Task<ActionResult<Chatbot_QandA>> GetChatbotQandAById(int Id)
        {
            _logger.LogInformation($"Gettting Chatbot_QandA by Id: {Id}");
            var chatbot_QandA = await _unitOfWork.ChatbotQandAServices.GetChatbotQandAByIdAsync(Id);
            if (chatbot_QandA == null)
            {
                _logger.LogWarning($"Chatbot_QandA with ID: {Id} not found.");
                return NotFound(new {message = "Chatbot_QandA not found" });
            }

            var chatbot_QandADto=_mapper.Map<Chatbot_QandADto>(chatbot_QandA);
            return Ok(chatbot_QandADto);
        }

        //POST : api/common/Chatbot_QandA
        [HttpPost("CreateChatbotQandA")]
        public async Task<ActionResult<Chatbot_QandADto>> CreateChatbotQandA([FromBody] CreateChatbot_QandADto chatbot_QandADto)
        {
            _logger.LogInformation($"Creating new Chatbot_QandA");
            if (chatbot_QandADto == null)
            {
                _logger.LogWarning($"Chatbot_QandA cannot be null");
                return BadRequest(new {message ="Chatbot_QandA cannot be null"});
            }
            var chatbotQandA = _mapper.Map<Chatbot_QandA>(chatbot_QandADto);
            await _unitOfWork.ChatbotQandAServices.CreateChatbotQandAAsync(chatbotQandA);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Chatbot_QandA created successfully");
            var chatbotQandADto = _mapper.Map<Chatbot_QandADto>(chatbotQandA);
            return CreatedAtAction(nameof(GetChatbotQandAById),new {id= chatbotQandA.QuestionId},chatbotQandADto);
        }

        //PUT: api/common/Chatbot_QandA/{Id}
        [HttpPut("UpdateChatbotQandA/{id}")]
        public async Task<IActionResult> UpdateChatbotQandA(int id, [FromBody] UpdateChatbot_QandADto updateChatbot_QandADto)
        {
            _logger.LogInformation($"Updating Chatbot_QandA with id: {id}");

            var existingChatbotQandA = await _unitOfWork.ChatbotQandAServices.GetChatbotQandAByIdAsync(id);

            if (existingChatbotQandA == null)
            {
                _logger.LogWarning($"Chatbot_QandA with ID: {id} not found.");
                return NotFound(new { message = "Chatbot_QandA data not found" });
            }

            // Map the DTO to the existing entity
            _mapper.Map(updateChatbot_QandADto, existingChatbotQandA);

            // Save the changes to the database
            await _unitOfWork.ChatbotQandAServices.UpdateChatbotQandAAsync(existingChatbotQandA);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<Chatbot_QandADto>(existingChatbotQandA);
            return Ok(new { message = "Chatbot_QandA updated successfully", data = resultDto });
        }


        // DELETE: api/common/Chatbot_QandA/{id}
        [HttpDelete("DeleteChatbotQandA/{id}")]
        public async Task<IActionResult> DeleteChatbotQandA(int id)
        {
            _logger.LogInformation($"Deleting Chatbot_QandA with ID: {id}");

            var existingChatbotQandA = await _unitOfWork.ChatbotQandAServices.GetChatbotQandAByIdAsync(id);

            if (existingChatbotQandA == null)
            {
                _logger.LogWarning($"Chatbot_QandA with ID: {id} not found.");
                return NotFound(new { message = "Chatbot_QandA not found." });
            }

            // Delete the entity
            await _unitOfWork.ChatbotQandAServices.DeleteChatbotQandAAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Chatbot_QandA with ID: {id} deleted successfully.");
            return Ok(new { message = "Chatbot_QandA deleted successfully." });
        }


        // GET: api/common/Chatbot_Options/export
        [HttpGet("ExportChatbotQandAToExcel/export")]
        public async Task<IActionResult> ExportChatbotQandAToExcel()
        {
            _logger.LogInformation("Exporting Chatbot_QandA to Excel file.");
            var fileContent = await _unitOfWork.ChatbotQandAServices.ExportChatbotQandAToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Chatbot_QandA.xlsx");
        }
    }
}
