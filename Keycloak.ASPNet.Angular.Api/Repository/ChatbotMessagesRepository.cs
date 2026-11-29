using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using OfficeOpenXml;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;

namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class ChatbotMessagesRepository : IChatbotMessagesInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<ChatbotMessagesRepository> _logger;

        // Injecting dependencies via constructor
        public ChatbotMessagesRepository(ApplicationDBContext dbContext, ILogger<ChatbotMessagesRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        // Get a Chatbot Message by its ID
        public async Task<Chatbot_Messages?> GetChatbotMessageByIdAsync(int messageId)
        {
            return await _dbContext.Chatbot_Messages
                .FirstOrDefaultAsync(m => m.MessageId == messageId);
        }

        // Get a paginated list of Chatbot Messages with optional filtering
        public async Task<IEnumerable<Chatbot_Messages>> GetAllChatbotMessagesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null)
        {
            var query = _dbContext.Chatbot_Messages.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(m => m.Message.Contains(searchTerm) ||
                                    m.MessageType.Contains(searchTerm) ||
                                    m.Ar_Message.Contains(searchTerm) ||
                                    m.Hi_Message.Contains(searchTerm)); // Search by Message
            }

            // Apply additional filter if necessary (e.g., filter by MessageType)
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(m => m.MessageType.Contains(filterCriteria) ||
                                    m.Message.Contains(filterCriteria) ||
                                    m.Ar_Message.Contains(filterCriteria) ||
                                    m.Hi_Message.Contains(filterCriteria)); // Filter by MessageType
            }

            // Apply pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // Get all Chatbot Messages (no pagination)
        public async Task<IEnumerable<Chatbot_Messages>> GetChatbotMessagesAsync()
        {
            return await _dbContext.Chatbot_Messages.ToListAsync();
        }

        // Get the total number of Chatbot Messages for pagination
        public async Task<int> GetTotalChatbotMessageCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.Chatbot_Messages.AsQueryable();

            // Apply search filter if searchTerm is provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(m => m.Message.Contains(searchTerm) ||
                                    m.MessageType.Contains(searchTerm) ||
                                    m.Ar_Message.Contains(searchTerm) ||
                                    m.Hi_Message.Contains(searchTerm)); // Search by Message
            }

            // Apply additional filter if necessary (e.g., filter by MessageType)
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(m => m.MessageType.Contains(filterCriteria) ||
                                    m.Message.Contains(filterCriteria) ||
                                    m.Ar_Message.Contains(filterCriteria) ||
                                    m.Hi_Message.Contains(filterCriteria)); // Filter by MessageType
            }

            return await query.CountAsync();
        }

        // Check if a Chatbot Message with the given MessageType exists
        public async Task<bool> CheckChatbotMessageExistsAsync(string? messageType)
        {
            if (string.IsNullOrEmpty(messageType))
            {
                return false;
            }

            return await _dbContext.Chatbot_Messages
                .AnyAsync(m => m.MessageType == messageType);
        }

        // Create a new Chatbot Message
        public async Task<Chatbot_Messages> CreateChatbotMessageAsync(Chatbot_Messages chatbotMessage)
        {
            _dbContext.Chatbot_Messages.Add(chatbotMessage);
            await _dbContext.SaveChangesAsync();
            return chatbotMessage;
        }

        // Update an existing Chatbot Message
        public async Task UpdateChatbotMessageAsync(Chatbot_Messages chatbotMessage)
        {
            var existingMessage = await _dbContext.Chatbot_Messages.FindAsync(chatbotMessage.MessageId);
            if (existingMessage == null)
            {
                throw new KeyNotFoundException("Chatbot message not found.");
            }

            existingMessage.MessageType = chatbotMessage.MessageType;
            existingMessage.Message = chatbotMessage.Message;
            existingMessage.Ar_Message = chatbotMessage.Ar_Message;
            existingMessage.Hi_Message = chatbotMessage.Hi_Message;

            _dbContext.Chatbot_Messages.Update(existingMessage);
            await _dbContext.SaveChangesAsync();
        }

        // Delete a Chatbot Message by its ID
        public async Task DeleteChatbotMessageAsync(int messageId)
        {
            var message = await _dbContext.Chatbot_Messages.FindAsync(messageId);
            if (message == null)
            {
                throw new KeyNotFoundException("Chatbot message not found.");
            }

            _dbContext.Chatbot_Messages.Remove(message);
            await _dbContext.SaveChangesAsync();
        }

        // Import Chatbot Messages from an Excel file
        public async Task<object> ImportChatbotMessagesFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(file.OpenReadStream());
            var worksheet = package.Workbook.Worksheets[0];

            var chatbotMessages = new List<Chatbot_Messages>();
            var existingMessages = new List<Chatbot_Messages>();
            var newMessages = new List<Chatbot_Messages>();

            for (int row = 2; row <= worksheet.Dimension.Rows; row++)
            {
                var messageType = worksheet.Cells[row, 1].Text;
                var message = worksheet.Cells[row, 2].Text;
                var arMessage = worksheet.Cells[row, 3].Text;
                var hiMessage = worksheet.Cells[row, 4].Text;

                var existingMessage = await _dbContext.Chatbot_Messages
                    .FirstOrDefaultAsync(m => m.MessageType == messageType);

                if (existingMessage != null)
                {
                    existingMessage.Message = message;
                    existingMessage.Ar_Message = arMessage;
                    existingMessage.Hi_Message = hiMessage;
                    existingMessages.Add(existingMessage);
                }
                else
                {
                    var newMessage = new Chatbot_Messages
                    {
                        MessageType = messageType,
                        Message = message,
                        Ar_Message = arMessage,
                        Hi_Message = hiMessage
                    };

                    chatbotMessages.Add(newMessage);
                    newMessages.Add(newMessage);
                }
            }

            // Add new messages to the database
            if (chatbotMessages.Any())
            {
                await _dbContext.Chatbot_Messages.AddRangeAsync(chatbotMessages);
                await _dbContext.SaveChangesAsync();
            }

            // Save any updates to existing messages
            if (existingMessages.Any())
            {
                await _dbContext.SaveChangesAsync();
            }

            var response = new
            {
                message = "Chatbot messages imported successfully.",
                newRecords = newMessages.Count,
                existingRecords = existingMessages.Count,
                newMessageTypes = newMessages.Select(m => m.MessageType).ToList(),
                existingMessageTypes = existingMessages.Select(m => m.MessageType).ToList()
            };

            return response;
        }

        // Export Chatbot Messages to an Excel file
        public async Task<byte[]> ExportChatbotMessagesToExcelAsync()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Chatbot Messages");

            // Set header row for all the columns
            worksheet.Cells[1, 1].Value = "MessageType";
            worksheet.Cells[1, 2].Value = "Message";
            worksheet.Cells[1, 3].Value = "Ar_Message";
            worksheet.Cells[1, 4].Value = "Hi_Message";

            // Retrieve the list of chatbot messages from the database
            var messages = await _dbContext.Chatbot_Messages.ToListAsync();

            // Write chatbot message data to the worksheet
            for (int i = 0; i < messages.Count; i++)
            {
                var message = messages[i];

                worksheet.Cells[i + 2, 1].Value = message.MessageType;
                worksheet.Cells[i + 2, 2].Value = message.Message;
                worksheet.Cells[i + 2, 3].Value = message.Ar_Message;
                worksheet.Cells[i + 2, 4].Value = message.Hi_Message;
            }

            // Return the file as a byte array
            return package.GetAsByteArray();
        }
    }
}
