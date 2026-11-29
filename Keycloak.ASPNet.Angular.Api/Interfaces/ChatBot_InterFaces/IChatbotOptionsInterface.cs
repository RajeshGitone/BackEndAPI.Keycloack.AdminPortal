using Keycloak.ASPNet.Angular.Api.Enums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces.ChatBot_InterFaces
{
    public interface IChatbotOptionsInterface
    {
        Task<Chatbot_Options?> GetOptionByIdAsync(int optionId);

        Task<IReadOnlyList<Chatbot_Options>> GetOptionsAsync();

        Task<IReadOnlyList<Chatbot_Options>> GetOptionsAsync(int pageNumber, int pageSize, SortOrder sortOrder);

        Task AddOptionAsync(Chatbot_Options chatbotOption);

        Task UpdateOptionAsync(Chatbot_Options chatbotOption);

        Task DeleteOptionAsync(Chatbot_Options chatbotOption);

        Task<Chatbot_Options?> GetOptionByNameAsync(string? optionName);
    }
}