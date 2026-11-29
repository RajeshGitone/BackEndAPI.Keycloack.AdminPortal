using Keycloak.ASPNet.Angular.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IChatbotMessagesInterface
    {
        // Get a Chatbot Message by its ID
        Task<Chatbot_Messages?> GetChatbotMessageByIdAsync(int messageId);

        // Get a paginated list of Chatbot Messages with optional filtering
        Task<IEnumerable<Chatbot_Messages>> GetAllChatbotMessagesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,  // Optional search term for filtering
            string? filterCriteria = null // Optional filter criteria
        );

        // Get all Chatbot Messages (no pagination)
        Task<IEnumerable<Chatbot_Messages>> GetChatbotMessagesAsync();

        // Get the total number of Chatbot Messages for pagination
        Task<int> GetTotalChatbotMessageCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if a Chatbot Message with a specific MessageType exists
        Task<bool> CheckChatbotMessageExistsAsync(string? messageType);

        // Create a new Chatbot Message
        Task<Chatbot_Messages> CreateChatbotMessageAsync(Chatbot_Messages chatbotMessage);

        // Update an existing Chatbot Message
        Task UpdateChatbotMessageAsync(Chatbot_Messages chatbotMessage);

        // Delete an existing Chatbot Message
        Task DeleteChatbotMessageAsync(int messageId);

        // Import Chatbot Messages from an Excel file
        Task<object> ImportChatbotMessagesFromExcelAsync(IFormFile file);

        // Export Chatbot Messages to an Excel file
        Task<byte[]> ExportChatbotMessagesToExcelAsync();
    }
}
