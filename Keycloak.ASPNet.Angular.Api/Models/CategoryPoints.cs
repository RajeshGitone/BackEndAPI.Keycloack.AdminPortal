using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class CategoryPoints
    {
        [Key]
        [Column("pointID")]
        public int PointId { get; set; }

        [StringLength(50)]
        public string? Category { get; set; }

        [Column("AR_Category")]
        [StringLength(50)]
        public string? ArCategory { get; set; }

        [Column("MaterialType")]
        [StringLength(100)]
        public string? MaterialType { get; set; }

        [Column("UOM")]
        [StringLength(50)]
        public string? Uom { get; set; }

        [Column("AR_UOM")]
        [StringLength(50)]
        public string? ArUom { get; set; }

        [Column(TypeName = "money")]
        public decimal? PointsAssign { get; set; }

        [Column(TypeName = "decimal(6, 2)")]
        public decimal? Price { get; set; }

        [StringLength(50)]
        public string? UserType { get; set; }

        [Column("CatID")]
        public int? CatId { get; set; }
        public Categories? Categories { get; set; }

        [StringLength(50)]
        public string? CatName { get; set; }

        [Column("AR_CatName")]
        [StringLength(100)]
        public string? ArCatName { get; set; }

        [Column(TypeName = "money")]
        public decimal? Commission { get; set; }
        public decimal? Coll_Comm { get; set; }
        public decimal? Buyer_Comm { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? Qty { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? MinQty { get; set; }

        [Column("ZoneID")]
        public int? ZoneId { get; set; }
        public Zones? Zones { get; set; }

        [Column("CityID")]
        public int? CityId { get; set; }
        public City? City { get; set; }

        public int? IsActive { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Penalty { get; set; }

        [Column("VAT", TypeName = "decimal(18, 2)")]
        public decimal? Vat { get; set; }

        [Column("VAT_Amount", TypeName = "decimal(18, 2)")]
        public decimal? VatAmount { get; set; }

        [StringLength(50)]
        public string? RequestType { get; set; }
    }
}