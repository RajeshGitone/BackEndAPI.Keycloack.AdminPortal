using Keycloak.ASPNet.Angular.Api.Models;
using System.ComponentModel.DataAnnotations;

public class UpdateBusinessPromoCodesDTO
{
    //public int Id { get; set; }
    //public int? PromotionId { get; set; }
    //public PromotionTypes? PromotionTypes { get; set; }
    //public string? PromotionCode { get; set; }
    //public bool? IsActive { get; set; }
    //public decimal? PromoAmount { get; set; }
    //public string? UpdatedBy { get; set; }
    //public string? ReqSubType { get; set; }

    
    //public int Id { get; set; }

    public int? PromotionId { get; set; }

    //public PromotionTypes? PromotionTypes { get; set; }

    public string? PromotionCode { get; set; }

    public bool? IsActive { get; set; }

    public decimal? PromoAmount { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow;

    public string? UpdatedBy { get; set; }
    //public string? ReqSubType { get; set; }
}
