using Keycloak.ASPNet.Angular.Api.DTOs.UsersDTO;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IUsersInterface
    {
        Task<IEnumerable<Users>> GetUsersPaginationAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null, // Optional filter criteria (e.g., by role or request type)
            UsersSortOption? sortOption = null // Optional sorting option (e.g., by role name, request type, etc.)
        );
        Task<int> GetUsersCountAsync(string? searchTerm = null,string? filterCriteria  = null);
        Task<Users> GetUsersByIDAsync(int UserId);
        Task<IEnumerable<Users?>> GetUsersByVersionAsync(string? version);
        Task<Users> CreateUsersAsync(Users users);
        Task UpdateUsersAsync(Users users);
        Task DeleteUsersAsync(int UserId);
        //Task CreateUsersAsync(CreateUsersDto createUsersDto);
    }
}
