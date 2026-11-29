using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IVehiclesInterface
    {
        Task<IEnumerable<Vehicles>> GetVehiclesPaginationAsync(
           int Page,
           int PageSize,
           string? searchTerm = null,
           string? filterCriteria = null,
           VehiclesSortOption? sortOption = null
           );
        Task<Vehicles> GetVehiclesByIdAsync(int id);
        Task<int> GetVehiclesCountAsync(string? searchTerm = null, string? filterCriteria = null);
        Task<byte[]> ExportVehiclesToExcelAsync();
    }
}
