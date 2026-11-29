using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.DTOs.ChatBot;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    public class ChatbotController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ChatbotController> _logger;
        private readonly IMapper _mapper;

        public ChatbotController(IUnitOfWork unitOfWork, ILogger<ChatbotController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        #region ChatbotMessage Operations

        // GET: api/common/chatbotmessage/{id}
        [HttpGet("chatbotmessage/{id}")]
        public async Task<ActionResult<ChatbotMessageDto>> GetChatbotMessageById(int id)
        {
            _logger.LogInformation($"Getting chatbot message by ID: {id}");
            var chatbotMessage = await _unitOfWork.ChatbotMessageServices.GetChatbotMessageByIdAsync(id);
            if (chatbotMessage == null)
            {
                _logger.LogWarning($"Chatbot message with ID: {id} not found.");
                return NotFound(new { message = "Chatbot message not found." });
            }

            var chatbotMessageDto = _mapper.Map<ChatbotMessageDto>(chatbotMessage);
            return Ok(chatbotMessageDto);
        }

        // GET: api/common/chatbotmessages
        [HttpGet("GetAllChatbotMessages")]
        public async Task<ActionResult<IEnumerable<ChatbotMessageDto>>> GetChatbotMessages(
            int pageNumber = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null)
        {
            _logger.LogInformation("Fetching chatbot messages with pagination, search, and sort options.");
            var chatbotMessages = await _unitOfWork.ChatbotMessageServices.GetAllChatbotMessagesAsync(pageNumber, pageSize, searchTerm, filterCriteria);
            var totalChatbotMessageCount = await _unitOfWork.ChatbotMessageServices.GetTotalChatbotMessageCountAsync(searchTerm,filterCriteria);

            var chatbotMessageDtos = _mapper.Map<IEnumerable<ChatbotMessageDto>>(chatbotMessages);

            return Ok(new
            {
                pageNumber,
                pageSize,
                TotalRecords = totalChatbotMessageCount,
                data = chatbotMessageDtos
            });
        }

        // GET: api/common/chatbotmessages (no pagination)
        [HttpGet("ChatbotMessages")]
        public async Task<ActionResult<IEnumerable<ChatbotMessageDto>>> GetChatbotMessages()
        {
            _logger.LogInformation("Fetching all chatbot messages.");
            var chatbotMessages = await _unitOfWork.ChatbotMessageServices.GetChatbotMessagesAsync();
            var chatbotMessageDtos = _mapper.Map<IEnumerable<ChatbotMessageDto>>(chatbotMessages);

            return Ok(new
            {
                data = chatbotMessageDtos
            });
        }

        // POST: api/common/chatbotmessage
        [HttpPost("chatbotmessage")]
        public async Task<ActionResult<ChatbotMessageDto>> CreateChatbotMessage([FromBody] CreateChatbotMessageDto chatbotMessage)
        {
            _logger.LogInformation("Creating a new chatbot message.");

            if (chatbotMessage == null)
            {
                _logger.LogError("Chatbot message cannot be null.");
                return BadRequest(new { message = "Chatbot message cannot be null." });
            }

            // Check if a chatbot message already exists with the same content
            var exists = await _unitOfWork.ChatbotMessageServices.CheckChatbotMessageExistsAsync(chatbotMessage.Message);
            if (exists)
            {
                _logger.LogWarning("A chatbot message with the same content already exists.");
                return Conflict(new { message = "A chatbot message with the same content already exists." });
            }

            var chatbotMessageEntity = _mapper.Map<Chatbot_Messages>(chatbotMessage);

            await _unitOfWork.ChatbotMessageServices.CreateChatbotMessageAsync(chatbotMessageEntity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Chatbot message created successfully with ID: {chatbotMessageEntity.MessageId}");

            var chatbotMessageDto = _mapper.Map<ChatbotMessageDto>(chatbotMessageEntity);
            return CreatedAtAction(nameof(GetChatbotMessageById), new { id = chatbotMessageEntity.MessageId }, chatbotMessageDto);
        }

        // PUT: api/common/chatbotmessage/{id}
        [HttpPut("chatbotmessage/{id}")]
        public async Task<IActionResult> UpdateChatbotMessage(int id, [FromBody] UpdateChatbotMessageDto chatbotMessage)
        {
            _logger.LogInformation($"Updating chatbot message with ID: {id}");

            // Fetch existing chatbot message from the database
            var existingChatbotMessage = await _unitOfWork.ChatbotMessageServices.GetChatbotMessageByIdAsync(id);
            if (existingChatbotMessage == null)
            {
                _logger.LogWarning($"Chatbot message with ID: {id} not found.");
                return NotFound(new { message = "Chatbot message not found." });
            }

            // Map the updated data to the existing chatbot message
            _mapper.Map(chatbotMessage, existingChatbotMessage);

            await _unitOfWork.ChatbotMessageServices.UpdateChatbotMessageAsync(existingChatbotMessage);
            await _unitOfWork.SaveChangesAsync();

            var chatbotMessageDto = _mapper.Map<ChatbotMessageDto>(existingChatbotMessage);
            return Ok(new { message = "Chatbot message updated successfully.", chatbotMessageDto });
        }

        // DELETE: api/common/chatbotmessage/{id}
        [HttpDelete("chatbotmessage/{id}")]
        public async Task<IActionResult> DeleteChatbotMessage(int id)
        {
            _logger.LogInformation($"Deleting chatbot message with ID: {id}");
            var chatbotMessage = await _unitOfWork.ChatbotMessageServices.GetChatbotMessageByIdAsync(id);
            if (chatbotMessage == null)
            {
                _logger.LogWarning($"Chatbot message with ID: {id} not found.");
                return NotFound(new { message = "Chatbot message not found." });
            }

            await _unitOfWork.ChatbotMessageServices.DeleteChatbotMessageAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Chatbot message with ID: {id} deleted successfully.");
            return Ok(new { message = "Chatbot message deleted successfully." });
        }

        // POST: api/common/chatbotmessage/import
        [HttpPost("chatbotmessage/import")]
        public async Task<IActionResult> ImportChatbotMessages(IFormFile file)
        {
            _logger.LogInformation("Importing chatbot messages from Excel file.");

            // Validate if the file is provided
            if (file == null || file.Length == 0)
            {
                _logger.LogError("No file uploaded.");
                return BadRequest(new { message = "No file uploaded." });
            }

            try
            {
                // Call the import method and pass the file
                var response = await _unitOfWork.ChatbotMessageServices.ImportChatbotMessagesFromExcelAsync(file);

                // Save any changes after importing chatbot messages
                await _unitOfWork.SaveChangesAsync();

                // Log the success and return response
                _logger.LogInformation("Chatbot messages imported successfully.");
                return Ok(response); // Return the detailed response from the import method
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error importing chatbot messages: {ex.Message}");
                if (ex.InnerException != null)
                {
                    _logger.LogError($"Inner exception: {ex.InnerException.Message}");
                }
                return StatusCode(500, new { message = "An error occurred while importing chatbot messages.", details = ex.Message });
            }
        }

        // GET: api/common/chatbotmessage/export
        [HttpGet("chatbotmessage/export")]
        public async Task<IActionResult> ExportChatbotMessages()
        {
            _logger.LogInformation("Exporting chatbot messages to Excel file.");
            var fileContent = await _unitOfWork.ChatbotMessageServices.ExportChatbotMessagesToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ChatbotMessages.xlsx");
        }

        #endregion

        #region ChatbotRole Operations

        // GET: api/common/chatbotrole/{id}
        [HttpGet("chatbotrole/{id}")]
        public async Task<ActionResult<Chatbot_RoleDto>> GetChatbotRoleById(int id)
        {
            _logger.LogInformation($"Getting chatbot role by ID: {id}");
            var chatbotRole = await _unitOfWork.ChatbotRoleServices.GetChatbotRoleByIdAsync(id);
            if (chatbotRole == null)
            {
                _logger.LogWarning($"Chatbot role with ID: {id} not found.");
                return NotFound(new { message = "Chatbot role not found." });
            }

            var chatbotRoleDto = _mapper.Map<Chatbot_RoleDto>(chatbotRole);
            return Ok(chatbotRoleDto);
        }

        // GET: api/common/chatbotroles
        [HttpGet("GetAllChatbotRoles")]
        public async Task<ActionResult<IEnumerable<Chatbot_RoleDto>>> GetAllChatbotRolesAsync(
            int pageNumber = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            ChatbotRolesSortOption? sortOption = null) // Optional sorting
        {
            _logger.LogInformation("Fetching chatbot roles with pagination, search, and sort options.");
            var chatbotRoles = await _unitOfWork.ChatbotRoleServices.GetAllChatbotRolesAsync(pageNumber, pageSize, searchTerm, filterCriteria, sortOption);
            var totalChatbotRoleCount = await _unitOfWork.ChatbotRoleServices.GetTotalChatbotRoleCountAsync(searchTerm,filterCriteria);


            var chatbotRoleDtos = _mapper.Map<IEnumerable<Chatbot_RoleDto>>(chatbotRoles);

            return Ok(new
            {
                pageNumber,
                pageSize,
                totalRecords = totalChatbotRoleCount,
                data = chatbotRoleDtos
            });
        }

        // GET: api/common/chatbotroles (no pagination)
        [HttpGet("ChatbotRoles")]
        public async Task<ActionResult<IEnumerable<Chatbot_RoleDto>>> GetChatbotRoles()
        {
            _logger.LogInformation("Fetching all chatbot roles.");
            var chatbotRoles = await _unitOfWork.ChatbotRoleServices.GetChatbotRolesAsync();
            var chatbotRoleDtos = _mapper.Map<IEnumerable<Chatbot_RoleDto>>(chatbotRoles);

            return Ok(new
            {
                data = chatbotRoleDtos
            });
        }

        // GET: api/common/chatbotroles/all
        [HttpGet("chatbotroles/all")]
        public async Task<ActionResult<IEnumerable<Chatbot_RoleDto>>> GetAllChatbotRolesAsync()
        {
            _logger.LogInformation("Fetching all chatbot roles without pagination, search, or sort options.");

            // Get all chatbot roles from the service (no pagination, filters, or sorting)
            var chatbotRoles = await _unitOfWork.ChatbotRoleServices.GetAllChatbotRolesAsync(1, int.MaxValue, null, null, null);

            // Map the ChatbotRole entities to ChatbotRoleDto for the response
            var chatbotRoleDtos = _mapper.Map<IEnumerable<Chatbot_RoleDto>>(chatbotRoles);

            return Ok(chatbotRoleDtos);
        }


        //// POST: api/common/chatbotrole
        [HttpPost("chatbotrole")]
        public async Task<ActionResult<ChatbotRolesDto>> CreateChatbotRole([FromBody] CreateChatbotRoleDto chatbotRole)
        {
            _logger.LogInformation("Creating a new chatbot role.");

            if (chatbotRole == null)
            {
                _logger.LogError("Chatbot role cannot be null.");
                return BadRequest(new { message = "Chatbot role cannot be null." });
            }

            // Check if a chatbot role already exists with the same role name
            var exists = await _unitOfWork.ChatbotRoleServices.CheckChatbotRoleExistsAsync(chatbotRole.RoleName);
            if (exists)
            {
                _logger.LogWarning("A chatbot role with the same role name already exists.");
                return Conflict(new { message = "A chatbot role with the same role name already exists." });
            }

            var chatbotRoleEntity = _mapper.Map<ChatbotRoles>(chatbotRole);

            await _unitOfWork.ChatbotRoleServices.CreateChatbotRoleAsync(chatbotRoleEntity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Chatbot role created successfully with ID: {chatbotRoleEntity.RoleID}");

            var chatbotRoleDto = _mapper.Map<ChatbotRolesDto>(chatbotRoleEntity);
            return CreatedAtAction(nameof(GetChatbotRoleById), new { id = chatbotRoleEntity.RoleID }, chatbotRoleDto);
        }

        // PUT: api/common/chatbotrole/{id}
        [HttpPut("chatbotrole/{id}")]
        public async Task<IActionResult> UpdateChatbotRole(int id, [FromBody] UpdateChatbotRoleDto chatbotRole)
        {
            _logger.LogInformation($"Updating chatbot role with ID: {id}");

            // Fetch existing chatbot role from the database
            var existingChatbotRole = await _unitOfWork.ChatbotRoleServices.GetChatbotRolesByIdAsync(id);
            if (existingChatbotRole == null)
            {
                _logger.LogWarning($"Chatbot role with ID: {id} not found.");
                return NotFound(new { message = "Chatbot role not found." });
            }

            // Map the updated data to the existing chatbot role
            _mapper.Map(chatbotRole, existingChatbotRole);

            await _unitOfWork.ChatbotRoleServices.UpdateChatbotRoleAsync(existingChatbotRole);
            await _unitOfWork.SaveChangesAsync();

            var chatbotRoleDto = _mapper.Map<ChatbotRolesDto>(existingChatbotRole);
            return Ok(new { message = "Chatbot role updated successfully.", chatbotRoleDto });
        }

        // DELETE: api/common/chatbotrole/{id}
        [HttpDelete("chatbotrole/{id}")]
        public async Task<IActionResult> DeleteChatbotRole(int id)
        {
            _logger.LogInformation($"Deleting chatbot role with ID: {id}");
            var chatbotRole = await _unitOfWork.ChatbotRoleServices.GetChatbotRolesByIdAsync(id);
            if (chatbotRole == null)
            {
                _logger.LogWarning($"Chatbot role with ID: {id} not found.");
                return NotFound(new { message = "Chatbot role not found." });
            }

            await _unitOfWork.ChatbotRoleServices.DeleteChatbotRoleAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Chatbot role with ID: {id} deleted successfully.");
            return Ok(new { message = "Chatbot role deleted successfully." });
        }

        #endregion
    }
}
