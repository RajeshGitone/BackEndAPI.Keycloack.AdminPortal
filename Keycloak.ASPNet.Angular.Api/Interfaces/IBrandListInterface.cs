using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IBrandListInterface
    {
        Task<IEnumerable<BrandList>> GetBrandListPaginationAsync(
            int Page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            BrandListSortOption? sortOption = null
            );
        Task<int> GetBrandListCountAsync(string? searchTerm = null, string? filterCriteria = null);
        Task<byte[]> ExportBrandListToExcelAsync();
        Task<IEnumerable<BrandSubCategory>> GetBrandSubCategoryByCategoryAsync(String Category);

    }
}
