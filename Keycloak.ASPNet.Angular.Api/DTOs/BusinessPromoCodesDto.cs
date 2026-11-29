using Keycloak.ASPNet.Angular.Api.Models;

public class BusinessPromoCodesDTO
{
    public int Id { get; set; }

    public int? PromotionId { get; set; }

    //public PromotionTypes? PromotionTypes { get; set; }
    public string? PromotionName { get; set; }

    //public string? PromotionType { get; set; } // Assuming PromotionTypes is an Enum, you might want to use the string representation

    public string? PromotionCode { get; set; }

    public bool? IsActive { get; set; }

    public decimal? PromoAmount { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    //public string? ReqSubType { get; set; }
}
