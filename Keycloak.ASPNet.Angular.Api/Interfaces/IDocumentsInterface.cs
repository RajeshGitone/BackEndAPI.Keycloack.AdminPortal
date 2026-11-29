using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IDocumentsInterface
    {
        Task<IEnumerable<Documents>> GetDocumentsPaginationAsync(
            int Page,
            int PageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            DocumentsSortOption? sortOption = null
            );
        Task<Documents> GetDocumentsByIdAsync(int id);
        //Task<int> GetDocumentsCountAsync();
        Task<int> GetDocumentsCountAsync(string? searchTerm = null, string? filterCriteria = null);
    }
}
