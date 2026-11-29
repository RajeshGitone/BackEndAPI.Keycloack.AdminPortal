using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums; // Assuming you have sort options defined for RedeemPartners
using Microsoft.AspNetCore.Http; // For IFormFile
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.Interfaces
{
    public interface IRedeemPartnersInterfaces
    {
        // Get a RedeemPartner by its ConvID
        Task<RedeemPartners?> GetRedeemPartnerByIdAsync(long convId);

        // Get a paginated list of RedeemPartners with optional filtering and sorting
        Task<IEnumerable<RedeemPartners>> GetAllRedeemPartnersAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            string? filterCriteria = null,
            RedeemPartnersSortOption? sortOption = null // Optional sorting option (e.g., by PartnerName, ExpiryDate, etc.)
        );

        // Get all RedeemPartners (no pagination)
        Task<IEnumerable<RedeemPartners>> GetRedeemPartnersAsync();

        // Get the total number of RedeemPartners for pagination
        Task<int> GetTotalRedeemPartnerCountAsync(string? searchTerm,string? filterCriteria);

        // Check if a RedeemPartner with the given RedeemKey exists
        Task<bool> CheckRedeemPartnerExistsAsync(int cityId, int zoneId,string? redeemtype);

        // Create a new RedeemPartner
        Task<RedeemPartners> CreateRedeemPartnerAsync(RedeemPartners redeemPartner);

        // Update an existing RedeemPartner
        Task UpdateRedeemPartnerAsync(RedeemPartners redeemPartner);

        // Delete an existing RedeemPartner
        Task DeleteRedeemPartnerAsync(long convId);

        // Import RedeemPartners from an Excel file
        Task<object> ImportRedeemPartnersFromExcelAsync(IFormFile file);

        // Export RedeemPartners to an Excel file
        Task<byte[]> ExportRedeemPartnersToExcelAsync();
    }
}
