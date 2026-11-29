using Keycloak.ASPNet.Angular.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class VehiclesDto
    {
        public int VehID { get; set; }

        [StringLength(50)]
        public string VehName { get; set; }

        [StringLength(50)]
        public string VehNo { get; set; }

        //[StringLength(100)]
        //public string DriverName { get; set; }

        public int UserId { get; set; }
        public string? FullName { get; set; }
        public string? ReqSubType { get; set; }
        public int? ZoneID { get; set; }
        public string? Zonename { get; set; }

        //[StringLength(50)]
        //public string ZoneName { get; set; }

        [StringLength(50)]
        public string Mobile { get; set; }
    }
}
