using System.ComponentModel.DataAnnotations;
using System;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class BusinessPromoCodes
    {

        [Key]
        public int Id { get; set; }

        public int? PromotionId { get; set; }

        public PromotionTypes? PromotionTypes { get; set; }

        //public string? PromotionName { get; set; }

        [StringLength(50)]
        public string? PromotionCode { get; set; }

        public bool? IsActive { get; set; }

        public decimal? PromoAmount { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedBy { get; set; }

        //[StringLength(50)]
        //public string? ReqSubType { get; set; }
    }
}
