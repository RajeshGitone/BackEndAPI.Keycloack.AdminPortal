using Keycloak.ASPNet.Angular.Api.Enums;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IRequestTypeCityInterfaces
    {
        // Retrieves a RequestTypeCity by its ID
        Task<RequestTypeCity?> GetRequestTypeCityByIdAsync(int Id);

        // Retrieves all RequestTypeCity entries
        Task<IEnumerable<RequestTypeCity>> GetAllRequestTypeCityAsync();

        Task<int> GetTotalRequestTypeCityCountAsync(string? searchTerm,string? filterCriteria);

        // Retrieves a paginated list of RequestTypeCity entries with sorting options
        Task<IEnumerable<RequestTypeCity>> GetRequestTypeCityPaginationAsync(
            int pageNumber, 
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            RequestTypeCitySortOption? sortOption = null);

        // Adds a new RequestTypeCity entry
        Task<RequestTypeCity> CreateRequestTypeCityAsync(RequestTypeCity requestTypeCity);

        // Updates an existing RequestTypeCity entry
        Task UpdateRequestTypeCityAsync(RequestTypeCity requestTypeCity);

        // Deletes an existing RequestTypeCity entry
        Task DeleteRequestTypeCityAsync(RequestTypeCity requestTypeCity);

        // Retrieves a RequestTypeCity by its unique request type name (newly added)
        Task<RequestTypeCity?> GetRequestTypeCityByNameAsync(string? requestTypeName);

        Task<byte[]> ExportRequestTypeCityToExcelAsync();

        Task<bool> CheckRequestTypeCityExistingAsync(int cityId,string? requestType);
    }
}
