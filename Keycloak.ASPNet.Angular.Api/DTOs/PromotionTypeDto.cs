using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOS
{
    public class PromotionTypeDto
    {
        public int Id { get; set; } // Primary key

        public string? PromotionName { get; set; } // Name of the promotion

        public string? Ar_PromotionName { get; set; } // Arabic name of the promotion

        public decimal? PromotionValueAmt { get; set; } // Value amount of the promotion
        public int CityId { get; set; } // The ID of the city associated with the promotion
        public string? CityName { get; set; } // Foreign key for the City

        public bool? IsActive { get; set; } // Indicates if the promotion is active

        public string? Description { get; set; } // Description of the promotion

        public string? Ar_Description { get; set; } // Arabic description of the promotion

        public string? Title { get; set; } // Title of the promotion

        public string? Ar_Title { get; set; } // Arabic title of the promotion

        public string? Key { get; set; } // Unique key for the promotion


        public string? ShareableLink { get; set; } // Shareable link for the promotion

        public string? Ar_ShareableLink { get; set; } // Arabic shareable link

        public string? ShareableLink_Remarks { get; set; } // Remarks for the shareable link

        public DateTime? CreatedDateTime { get; set; } // Date and time when the promotion was created
    }
}