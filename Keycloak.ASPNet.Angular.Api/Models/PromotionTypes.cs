using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class PromotionTypes
    {
        [Key]
        public int Id { get; set; }

        [StringLength(200)]
        public string? PromotionName { get; set; }

        [StringLength(200)]
        public string? Ar_PromotionName { get; set; }

        public decimal? PromotionValueAmt { get; set; }

        public City? City { get; set; }

        public int? CityId { get; set; }

        public bool? IsActive { get; set; }

        public string? Description { get; set; }

        public string? Ar_Description { get; set; }

        public string? Title { get; set; }

        public string? Ar_Title { get; set; }

        public string? Key { get; set; }

        public string? ShareableLink { get; set; }

        public string? Ar_ShareableLink { get; set; }

        public string? ShareableLink_Remarks { get; set; }

        public DateTime? CreatedDateTime { get; set; }

        [InverseProperty("PromotionTypes")]
        public virtual ICollection<Boundary> Boundaries { get; set; } = new List<Boundary>();
    }
}