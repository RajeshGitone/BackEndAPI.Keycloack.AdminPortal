using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class Zones
    {
        [Key]
        [Column("ZoneID")]
        public int ZoneId { get; set; }

        [StringLength(200)]
        public string? ZoneName { get; set; }

        [Column("AR_ZoneName")]
        [StringLength(200)]
        public string? ArZoneName { get; set; }

        [StringLength(50)]
        public string? Area { get; set; }

        [StringLength(50)]
        public string? AreaSize { get; set; }

        [StringLength(50)]
        public string? Lat { get; set; }

        [StringLength(50)]
        public string? Long { get; set; }

        [Column("UserID")]
        public int? UserId { get; set; }

        [Column("CityID")]
        public int CityId { get; set; }

        [Column("CityID")]
        public City? City { get; set; }  // Assuming you have a City class

        [StringLength(300)]
        public string? Description { get; set; }

        [StringLength(50)]
        public string? Starttime { get; set; }

        [StringLength(50)]
        public string? Endtime { get; set; }

        public int? IsActive { get; set; }

        [Column("Sch_Duration")]
        public int? SchDuration { get; set; }

        public string? PolygonalArea { get; set; }

        [InverseProperty("Zone")]
        public virtual ICollection<Boundary> Boundaries { get; set; } = new List<Boundary>();
    }
}