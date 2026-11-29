using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
namespace Keycloak.ASPNet.Angular.Api.Repository
{
    public class BrandSubCategoryListRepository : IBrandSubCategoryListInterface
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<BrandSubCategoryListRepository> _logger;

        public BrandSubCategoryListRepository(ApplicationDBContext dBContext, ILogger<BrandSubCategoryListRepository> logger)
        {
            _dbContext = dBContext;
            _logger = logger;
        }
        public Task<byte[]> ExportBrandSubCategoryListToExcelAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<BrandSubCategoryList>> GetBrandSubCategoryListByIdAsync(int Id)
        {
            return await _dbContext.BrandSubCategoryLists.Where(bscl => bscl.BrandId == Id).ToListAsync();
        }

        public async Task<int> GetBrandSubCategoryListCountAsync(string? searchTerm = null, string? filterCriteria = null)
        {
            var query = _dbContext.BrandSubCategoryLists.AsQueryable();

            // Apply search filter
            // Apply search filter for all fields
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(bscl =>
                    bscl.Name.Contains(searchTerm) || // Search by Name
                    bscl.Category.Contains(searchTerm) || // Search by Category
                    bscl.BrandCode.Contains(searchTerm) || // Search by BrandCode
                    bscl.BrandId.ToString().Contains(searchTerm) || // Search by BrandId
                    (bscl.IsActive.HasValue && bscl.IsActive.ToString().Contains(searchTerm)) || // Search by IsActive
                    (bscl.IsGeneric.HasValue && bscl.IsGeneric.ToString().Contains(searchTerm)) || // Search by IsGeneric
                    (bscl.PinRedeemable.HasValue && bscl.PinRedeemable.ToString().Contains(searchTerm)) || // Search by PinRedeemable
                    bscl.Country.Contains(searchTerm) || // Search by Country
                    bscl.CountryCode.Contains(searchTerm) || // Search by CountryCode
                    (bscl.ValidityInMonths.HasValue && bscl.ValidityInMonths.ToString().Contains(searchTerm)) || // Search by ValidityInMonths
                    (bscl.VariableAmount.HasValue && bscl.VariableAmount.ToString().Contains(searchTerm)) || // Search by VariableAmount
                    bscl.Tagline.Contains(searchTerm) || // Search by Tagline
                    //bscl.Description.Contains(searchTerm) || // Search by Description
                    bscl.BrandAcceptedCurrency.Contains(searchTerm) || // Search by BrandAcceptedCurrency
                    bscl.RedemptionType.Contains(searchTerm) || // Search by RedemptionType
                    //bscl.redemption_instructions.Contains(searchTerm) || // Search by RedemptionInstructions
                    bscl.DetailUrl.Contains(searchTerm) || // Search by DetailUrl
                    bscl.LocationUrl.Contains(searchTerm) || // Search by LocationUrl
                    bscl.Denominations.Contains(searchTerm) // Search by Denominations
                );
            }

            // Apply filter criteria (if any)
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(bscl =>
                    bscl.Name.Contains(filterCriteria) || // Filter by Name
                    bscl.Category.Contains(filterCriteria) || // Filter by Category
                    bscl.BrandCode.Contains(filterCriteria) || // Filter by BrandCode
                    bscl.BrandId.ToString().Contains(filterCriteria) || // Filter by BrandId
                    (bscl.IsActive.HasValue && bscl.IsActive.ToString().Contains(filterCriteria)) || // Filter by IsActive
                    (bscl.IsGeneric.HasValue && bscl.IsGeneric.ToString().Contains(filterCriteria)) || // Filter by IsGeneric
                    (bscl.PinRedeemable.HasValue && bscl.PinRedeemable.ToString().Contains(filterCriteria)) || // Filter by PinRedeemable
                    bscl.Country.Contains(filterCriteria) || // Filter by Country
                    bscl.CountryCode.Contains(filterCriteria) || // Filter by CountryCode
                    (bscl.ValidityInMonths.HasValue && bscl.ValidityInMonths.ToString().Contains(filterCriteria)) || // Filter by ValidityInMonths
                    (bscl.VariableAmount.HasValue && bscl.VariableAmount.ToString().Contains(filterCriteria)) || // Filter by VariableAmount
                    bscl.Tagline.Contains(filterCriteria) || // Filter by Tagline
                  //  bscl.Description.Contains(filterCriteria) || // Filter by Description
                    bscl.BrandAcceptedCurrency.Contains(filterCriteria) || // Filter by BrandAcceptedCurrency
                    bscl.RedemptionType.Contains(filterCriteria) || // Filter by RedemptionType
                   // bscl.redemption_instructions.Contains(filterCriteria) || // Filter by RedemptionInstructions
                    bscl.DetailUrl.Contains(filterCriteria) || // Filter by DetailUrl
                    bscl.LocationUrl.Contains(filterCriteria) || // Filter by LocationUrl
                    bscl.Denominations.Contains(filterCriteria) // Filter by Denominations
                );
            }


            // Return the count of filtered records
            return await query.CountAsync();
        }


        public async Task<IEnumerable<BrandSubCategoryList>> GetBrandSubCategoryListPaginationAsync(
            int Page, 
            int pageSize, 
            string? searchTerm = null, 
            string? filterCriteria = null, 
            BrandSubCategoryListSortOption? sortOption = null)
        {
            var query = _dbContext.BrandSubCategoryLists.AsQueryable();

            // Apply search filter for all fields
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(bscl =>
                    bscl.Name.Contains(searchTerm) || // Search by Name
                    bscl.Category.Contains(searchTerm) || // Search by Category
                    bscl.BrandCode.Contains(searchTerm) || // Search by BrandCode
                    bscl.BrandId.ToString().Contains(searchTerm) || // Search by BrandId
                    (bscl.IsActive.HasValue && bscl.IsActive.ToString().Contains(searchTerm)) || // Search by IsActive
                    (bscl.IsGeneric.HasValue && bscl.IsGeneric.ToString().Contains(searchTerm)) || // Search by IsGeneric
                    (bscl.PinRedeemable.HasValue && bscl.PinRedeemable.ToString().Contains(searchTerm)) || // Search by PinRedeemable
                    bscl.Country.Contains(searchTerm) || // Search by Country
                    bscl.CountryCode.Contains(searchTerm) || // Search by CountryCode
                    (bscl.ValidityInMonths.HasValue && bscl.ValidityInMonths.ToString().Contains(searchTerm)) || // Search by ValidityInMonths
                    (bscl.VariableAmount.HasValue && bscl.VariableAmount.ToString().Contains(searchTerm)) || // Search by VariableAmount
                    bscl.Tagline.Contains(searchTerm) || // Search by Tagline
                    //bscl.Description.Contains(searchTerm) || // Search by Description
                    bscl.BrandAcceptedCurrency.Contains(searchTerm) || // Search by BrandAcceptedCurrency
                    bscl.RedemptionType.Contains(searchTerm) || // Search by RedemptionType
                   // bscl.redemption_instructions.Contains(searchTerm) || // Search by RedemptionInstructions
                    bscl.DetailUrl.Contains(searchTerm) || // Search by DetailUrl
                    bscl.LocationUrl.Contains(searchTerm) || // Search by LocationUrl
                    bscl.Denominations.Contains(searchTerm) // Search by Denominations
                );
            }

            // Apply filter criteria (if any)
            if (!string.IsNullOrEmpty(filterCriteria))
            {
                query = query.Where(bscl =>
                    bscl.Name.Contains(filterCriteria) || // Filter by Name
                    bscl.Category.Contains(filterCriteria) || // Filter by Category
                    bscl.BrandCode.Contains(filterCriteria) || // Filter by BrandCode
                    bscl.BrandId.ToString().Contains(filterCriteria) || // Filter by BrandId
                    (bscl.IsActive.HasValue && bscl.IsActive.ToString().Contains(filterCriteria)) || // Filter by IsActive
                    (bscl.IsGeneric.HasValue && bscl.IsGeneric.ToString().Contains(filterCriteria)) || // Filter by IsGeneric
                    (bscl.PinRedeemable.HasValue && bscl.PinRedeemable.ToString().Contains(filterCriteria)) || // Filter by PinRedeemable
                    bscl.Country.Contains(filterCriteria) || // Filter by Country
                    bscl.CountryCode.Contains(filterCriteria) || // Filter by CountryCode
                    (bscl.ValidityInMonths.HasValue && bscl.ValidityInMonths.ToString().Contains(filterCriteria)) || // Filter by ValidityInMonths
                    (bscl.VariableAmount.HasValue && bscl.VariableAmount.ToString().Contains(filterCriteria)) || // Filter by VariableAmount
                    bscl.Tagline.Contains(filterCriteria) || // Filter by Tagline
                   // bscl.Description.Contains(filterCriteria) || // Filter by Description
                    bscl.BrandAcceptedCurrency.Contains(filterCriteria) || // Filter by BrandAcceptedCurrency
                    bscl.RedemptionType.Contains(filterCriteria) || // Filter by RedemptionType
                   // bscl.redemption_instructions.Contains(filterCriteria) || // Filter by RedemptionInstructions
                    bscl.DetailUrl.Contains(filterCriteria) || // Filter by DetailUrl
                    bscl.LocationUrl.Contains(filterCriteria) || // Filter by LocationUrl
                    bscl.Denominations.Contains(filterCriteria) // Filter by Denominations
                );
            }

            // Apply sorting if provided
            if (sortOption.HasValue)
            {
                query = sortOption.Value switch
                {
                    BrandSubCategoryListSortOption.BrandIdAsc => query.OrderBy(bscl => bscl.BrandId),
                    BrandSubCategoryListSortOption.BrandIdDesc => query.OrderByDescending(bscl => bscl.BrandId),
                    BrandSubCategoryListSortOption.NameAsc => query.OrderBy(bscl => bscl.Name),
                    BrandSubCategoryListSortOption.NameDesc => query.OrderByDescending(bscl => bscl.Name),
                    BrandSubCategoryListSortOption.CategoryAsc => query.OrderBy(bscl => bscl.Category),
                    BrandSubCategoryListSortOption.CategoryDesc => query.OrderByDescending(bscl => bscl.Category),
                    BrandSubCategoryListSortOption.BrandCodeAsc => query.OrderBy(bscl => bscl.BrandCode),
                    BrandSubCategoryListSortOption.BrandCodeDesc => query.OrderByDescending(bscl => bscl.BrandCode),
                    _ => query
                };
            }
            return await query
                .Skip((Page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
