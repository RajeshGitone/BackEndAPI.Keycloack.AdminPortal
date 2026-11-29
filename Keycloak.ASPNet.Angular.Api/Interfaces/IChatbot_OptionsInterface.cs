using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IChatbot_OptionsInterface
    {
        Task<Chatbot_Options?> GetChatbot_OptionsByIdAsync(int optionId);

        Task<IEnumerable<Chatbot_Options>> GetChatbot_OptionsAsync();

        Task<IEnumerable<Chatbot_Options>> GetChatbot_OptionsPaginationAsync(
            int pageNumber, 
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            Chatbot_OptionsSortOption? sortOption = null);

        Task<int> GetTotalChatbot_OptionsCountAsync(string? searchTerm = null, string? filterCriteria = null);

        Task<Chatbot_Options> CreateChatbot_OptionsAsync(Chatbot_Options chatbotOption);

        Task UpdateChatbot_OptionsAsync(Chatbot_Options chatbotOption);

        Task DeleteChatbot_OptionsAsync(int Id);

        Task<byte[]> ExportChatbot_OptionsToExcelAsync();

    }
}
