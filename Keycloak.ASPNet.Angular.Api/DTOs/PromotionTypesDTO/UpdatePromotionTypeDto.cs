namespace Keycloak.ASPNet.Angular.Api.DTOs.PromotionTypesDTO
{
    public class UpdatePromotionTypeDto
    {
        public int Id { get; set; } // The unique identifier of the promotion type
        public string? PromotionName { get; set; } // The name of the promotion
        public decimal? PromotionValueAmt { get; set; } // The promotion amount or value
        public int CityId { get; set; } // The ID of the city associated with the promotion
        public bool IsActive { get; set; } // Whether the promotion is active or not
        public string? Description { get; set; } // The description of the promotion
        public string? Ar_Description { get; set; } // The Arabic description of the promotion
        public string? Ar_Title { get; set; } // The Arabic title of the promotion
        public string? Key { get; set; } // The key that uniquely identifies the promotion
        public string? Title { get; set; } // The title of the promotion
        public string? ShareableLink { get; set; } // The link for sharing the promotion
        public string? ShareableLink_Remarks { get; set; } // Remarks for the shareable link
        public string? Ar_ShareableLink { get; set; } // The Arabic version of the shareable link
        public string? Ar_PromotionName { get; set; } // The Arabic name of the promotion
        public DateTime CreatedDateTime { get; set; } // The creation date and time of the promotion
    }
}