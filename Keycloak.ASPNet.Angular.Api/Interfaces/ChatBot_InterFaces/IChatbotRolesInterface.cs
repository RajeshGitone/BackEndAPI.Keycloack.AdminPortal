using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Microsoft.AspNetCore.Http;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IChatbotRolesInterfaces
    {
        // Get a ChatbotRole by its ID
        Task<Chatbot_Roles?> GetChatbotRoleByIdAsync(int roleId);

        // Get a ChatbotRole by its ID
        Task<ChatbotRoles?> GetChatbotRolesByIdAsync(int roleId);

        // Get a paginated list of ChatbotRoles with optional filtering and sorting
        Task<IEnumerable<Chatbot_Roles>> GetAllChatbotRolesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            ChatbotRolesSortOption? sortOption = null
        );

        // Get all ChatbotRoles (no pagination)
        Task<IEnumerable<Chatbot_Roles>> GetChatbotRolesAsync();

        // Get the total number of ChatbotRoles for pagination
        Task<int> GetTotalChatbotRoleCountAsync(string? searchTerm = null, string? filterCriteria = null);

        // Check if a ChatbotRole with the given role name exists
        Task<bool> CheckChatbotRoleExistsAsync(string? roleName);

        // Create a new ChatbotRole
        Task<ChatbotRoles> CreateChatbotRoleAsync(ChatbotRoles chatbotRole);

        // Update an existing ChatbotRole
        Task UpdateChatbotRoleAsync(ChatbotRoles chatbotRole);

        // Delete an existing ChatbotRole
        Task DeleteChatbotRoleAsync(int roleId);

        //// Import ChatbotRoles from an Excel file
        //Task<object> ImportChatbotRolesFromExcelAsync(IFormFile file);

        //// Export ChatbotRoles to an Excel file
        //Task<byte[]> ExportChatbotRolesToExcelAsync();
    }
}
