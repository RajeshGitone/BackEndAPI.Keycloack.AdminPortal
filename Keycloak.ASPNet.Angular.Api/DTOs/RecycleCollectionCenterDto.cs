using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class RecycleCollectionCenterDto
    {
        public long No { get; set; } // No is the primary key

        public int Seq { get; set; }

        public int UserID { get; set; }

        [StringLength(200)]
        public string? District { get; set; }

        [StringLength(1000)]
        public string? Address1 { get; set; }

        [StringLength(50)]
        public string? ReqType { get; set; }

        [StringLength(50)]
        public string? ReqSubType { get; set; }

        [StringLength(200)]
        public string? FullName { get; set; }

        [StringLength(128)]
        public string? Email { get; set; }

        public int CityID { get; set; }

        [StringLength(100)]
        public string? CityName { get; set; }

        [StringLength(50)]
        public string? Country { get; set; }

        [StringLength(50)]
        public string? Phone { get; set; }

        public DateTime? DOB { get; set; }

        [StringLength(50)]
        public string? CRNo { get; set; }

        [StringLength(50)]
        public string? TaxNo { get; set; }

        [StringLength(8)]
        public string UserStatus { get; set; }

        [StringLength(7)]
        public string AvailableStatus { get; set; }

        public string? Photo1 { get; set; }

        [StringLength(150)]
        public string? Photo1FileName { get; set; }

        [StringLength(150)]
        public string? Photo1ContentType { get; set; }

        public int? Photo1Length { get; set; }

        [StringLength(50)]
        public string? Latitude { get; set; }

        [StringLength(50)]
        public string? Longitude { get; set; }
    }
}