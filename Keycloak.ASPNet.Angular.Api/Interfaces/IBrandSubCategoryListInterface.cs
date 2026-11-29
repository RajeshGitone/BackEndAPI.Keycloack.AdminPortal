using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IBrandSubCategoryListInterface
    {
        Task<IEnumerable<BrandSubCategoryList>> GetBrandSubCategoryListPaginationAsync(
            int Page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            BrandSubCategoryListSortOption? sortOption = null
            );
        Task<int> GetBrandSubCategoryListCountAsync(string? searchTerm = null, string? filterCriteria = null);
        Task<byte[]> ExportBrandSubCategoryListToExcelAsync();
        Task<IEnumerable<BrandSubCategoryList>> GetBrandSubCategoryListByIdAsync(int Id);
    }
}
