using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class Boundary
    {
        [Key]
        [Column("BoundaryID")]
        public int BoundaryId { get; set; }

        [Column("CityID")]
        public int CityId { get; set; }

        [Column("ZoneID")]
        public int ZoneId { get; set; }

        [Column("UserID")]
        public int UserId { get; set; }


        [Column("Id")]
        public int Id { get; set; }

        [Column(TypeName = "numeric(18, 15)")]
        public decimal Latitude { get; set; }

        [Column(TypeName = "numeric(18, 15)")]
        public decimal Longitude { get; set; }

        public int IsActive { get; set; }

        public int AddUser { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime AddDate { get; set; }

        public int UpdateUser { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime UpdateDate { get; set; }

        [ForeignKey("CityId")]
        [InverseProperty("Boundaries")]
        public virtual City City { get; set; } = null!;

        [ForeignKey("ZoneId")]
        [InverseProperty("Boundaries")]
        public virtual Zones Zone { get; set; } = null!;

        [ForeignKey("UserId")]
        [InverseProperty("Boundaries")]
        public virtual Users Users { get; set; } = null!;

        [ForeignKey("PromotionId")]
        [InverseProperty("Boundaries")]
        public virtual PromotionTypes PromotionTypes { get; set; } = null!;


    }
}