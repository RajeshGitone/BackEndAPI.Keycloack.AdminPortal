using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class RecycleCollector
    {
        [Key]
        [Column("No")]
        public long No { get; set; }

        [Column("Seq")]
        public int Seq { get; set; }

        [Column("UserID")]
        public int UserID { get; set; }

        [Column("District")]
        [StringLength(200)]
        public string? District { get; set; }

        [Column("Address1")]
        [StringLength(1000)]
        public string? Address1 { get; set; }

        [Column("ReqType")]
        [StringLength(50)]
        public string? ReqType { get; set; }

        [Column("ReqSubType")]
        [StringLength(50)]
        public string? ReqSubType { get; set; }

        [Column("FullName")]
        [StringLength(200)]
        public string? FullName { get; set; }

        [Column("Email")]
        [StringLength(128)]
        public string? Email { get; set; }

        [Column("CityID")]
        public int CityID { get; set; }

        [Column("CityName")]
        [StringLength(100)]
        public string? CityName { get; set; }

        [Column("Country")]
        [StringLength(50)]
        public string? Country { get; set; }

        [Column("Phone")]
        [StringLength(50)]
        public string? Phone { get; set; }

        [Column("DOB")]
        public DateTime? DOB { get; set; }

        [Column("CRNo")]
        [StringLength(50)]
        public string? CRNo { get; set; }

        [Column("TaxNo")]
        [StringLength(50)]
        public string? TaxNo { get; set; }

        [Column("UserStatus")]
        [StringLength(8)]
        public string UserStatus { get; set; }

        [Column("AvailableStatus")]
        [StringLength(7)]
        public string AvailableStatus { get; set; }

        [Column("Photo1")]
        public string? Photo1 { get; set; }

        [Column("Photo1FileName")]
        [StringLength(150)]
        public string? Photo1FileName { get; set; }

        [Column("Photo1ContentType")]
        [StringLength(150)]
        public string? Photo1ContentType { get; set; }

        [Column("Photo1Length")]
        public int? Photo1Length { get; set; }

        [Column("Latitude")]
        [StringLength(50)]
        public string? Latitude { get; set; }

        [Column("Longitude")]
        [StringLength(50)]
        public string? Longitude { get; set; }
    }
}
