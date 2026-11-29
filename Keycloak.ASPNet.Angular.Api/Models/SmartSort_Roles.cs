using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Keycloak.ASPNet.Angular.Api.Models;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class SmartSort_Roles
    {
        [Key]
        public int Id { get; set; }

        public string? UserType { get; set; }

        public string? ReqSubType { get; set; }

        public string? RoleName { get; set; }

        public string? Ar_RoleName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(500)]
        public string? Ar_Description { get; set; }

        public string? RoleKey { get; set; }

        public DateTime? CreatedDateTime { get; set; }

        public string? CreatedBy { get; set; }

        public int? SavedAddressLimit { get; set; }

        [Column("CityID")]
        public City? City { get; set; }  // Assuming you have a City class
        public int? CityId { get; set; }
        public bool? IsActive { get; set; }
    }
}
