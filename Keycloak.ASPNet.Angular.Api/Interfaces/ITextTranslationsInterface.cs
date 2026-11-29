using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface ITextTranslationsInterface
    {
        // Get a paginated list of LookUp_Headers with optional filtering, searching, and sorting
        Task<IEnumerable<TextTranslations>> GetPaginatedTextTranslationsAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null, 
            string? filterCriteria = null, 
            TextTranslationsSortOption? sortOption = null 
        );

        Task<TextTranslations?> GetTextTranslationsById(int TextId);

        // Create a new TextTranslations
        Task<TextTranslations> CreateTextTranslationsAsync(TextTranslations TextTranslations);

        Task<bool> CheckTextTranslationsAsync(string? Title);

        // Update an existing TextTranslations
        Task UpdateTextTranslationsAsync(TextTranslations TextTranslations);

        // Delete an existing TextTranslations by its ID
        Task DeleteTextTranslationsAsync(int TextId);

        // Get the total number of TextTranslations for pagination purposes
        Task<int> GetTotalTextTranslationsCountAsync(string? searchTerm,string? filterCriteria);

        // Import TextTranslations from an Excel file
        Task<object> ImportTextTranslationsFromExcelAsync(IFormFile file);

        // Export TextTranslations to an Excel file
        Task<byte[]> ExportTextTranslationsToExcelAsync();
    }
}
