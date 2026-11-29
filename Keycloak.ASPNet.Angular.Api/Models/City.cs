using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class City 
    {
        [Key]
        [Column("CityID")]
        public int CityId { get; set; } // Use CityId as the primary key

        [StringLength(100)]
        public string? CityName { get; set; }

        [Column("AR_CityName")]
        [StringLength(200)]
        public string? ArCityName { get; set; }

        [StringLength(100)]
        public string? SubAdministrativeArea { get; set; }

        [Column("AR_SubAdministrativeArea")]
        [StringLength(200)]
        public string? ArSubAdministrativeArea { get; set; }

        public int? IsActive { get; set; }

        [Column("Sch_Duration")]
        public int? SchDuration { get; set; }

        [InverseProperty("City")]
        public virtual ICollection<Boundary> Boundaries { get; set; } = new List<Boundary>();

        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public string? PolygonalArea { get; set; }
        public string? ReqFormat_RCPrefix { get; set; }
        public string? INVFormat_INVPrefix { get; set; }
        public decimal? OTPExpireLimitInMinutes { get; set; }
    }

}