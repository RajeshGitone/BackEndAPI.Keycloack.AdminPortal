using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class Vehicles
    {
        [Key]
        public int VehID { get; set; }

        [StringLength(50)]
        public string VehName { get; set; }

        [StringLength(50)]
        public string VehNo { get; set; }

        [StringLength(100)]
        public string DriverName { get; set; }

        public int UserId { get; set; }
        public Users? User { get; set; }
        public int? ZoneID { get; set; }
        public Zones? Zone { get; set; }

        [StringLength(50)]
        public string ZoneName { get; set; }

        [StringLength(50)]
        public string Mobile { get; set; }
    }
}
