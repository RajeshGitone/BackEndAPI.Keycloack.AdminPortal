using Keycloak.ASPNet.Angular.Api.Enums;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces.ChatBot_InterFaces
{
    public interface IChatbotQandAInterface
    {
        Task<Chatbot_QandA?> GetChatbotQandAByIdAsync(int optionId);

        Task<IEnumerable<Chatbot_QandA>> GetChatbotQandAAsync();

        Task<IEnumerable<Chatbot_QandA>> GetChatbotQandAPaginationAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            Chatbot_QandASortOption? sortOption = null);

        Task<int> GetTotalChatbotQandACountAsync(string? searchTerm = null,string? filterCriteria = null);

        Task<bool> CheckChatbotQandAExistsAsync(int? QuestionId);

        Task<Chatbot_QandA> CreateChatbotQandAAsync(Chatbot_QandA chatbot_QandA);

        Task UpdateChatbotQandAAsync(Chatbot_QandA chatbot_QandA);

        Task DeleteChatbotQandAAsync(int Id);

        Task<byte[]> ExportChatbotQandAToExcelAsync();
    }
}