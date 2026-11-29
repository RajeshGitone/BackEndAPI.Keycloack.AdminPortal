using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options defined for BusinessPromoCodes
using Microsoft.AspNetCore.Http; // For IFormFile
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IBusinessPromoCodesInterfaces
    {
        //Get a BusinessPromoCode by its ID
        Task<BusinessPromoCodes?> GetBusinessPromoCodeByIdAsync(int id);

        // Get a paginated list of BusinessPromoCodes with optional filtering and sorting
        Task<IEnumerable<BusinessPromoCodes>> GetAllBusinessPromoCodesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            BusinessPromoCodesSortOption? sortOption = null // Optional sorting option (e.g., by promotion code, created date, etc.)
        );

        //// Get all BusinessPromoCodes (no pagination)
        Task<IEnumerable<BusinessPromoCodes>> GetBusinessPromoCodesAsync();

        // Get the total number of BusinessPromoCodes for pagination
        Task<int> GetTotalBusinessPromoCodeCountAsync(string? searchTerm = null,string? filterCriteria = null);

        // Check if a BusinessPromoCode with the given promotion code exists
        Task<bool> CheckBusinessPromoCodeExistsAsync(string? promotionCode);

        // Check if a BusinessPromoCode with the given promotion code exists
        //Task<bool> CheckPromotionNameExistsAsync(String? promotionCode);

        // Create a new BusinessPromoCode
        Task<BusinessPromoCodes> CreateBusinessPromoCodeAsync(BusinessPromoCodes businessPromoCode);

        // Update an existing BusinessPromoCode
        Task UpdateBusinessPromoCodeAsync(BusinessPromoCodes businessPromoCode);

        //// Delete an existing BusinessPromoCode
        Task DeleteBusinessPromoCodeAsync(int id);

        //// Import BusinessPromoCodes from an Excel file
        Task<object> ImportBusinessPromoCodesFromExcelAsync(IFormFile file);

        //// Export BusinessPromoCodes to an Excel file
        Task<byte[]> ExportBusinessPromoCodesToExcelAsync();
        //Task CheckPromotionNameExistsAsync();
    }
}
