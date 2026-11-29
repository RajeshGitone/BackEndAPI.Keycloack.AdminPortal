using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class RescheduleReason
    {
        [Key]
        public int LineId { get; set; }

        [StringLength(50)]
        public string? Category { get; set; }

        [StringLength(50)]
        public string? ReqCategory { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }

        [StringLength(200)]
        public string? AR_Description { get; set; }

        [StringLength(50)]
        public string? CatDesc { get; set; }

        [StringLength(100)]
        public string? UserType { get; set; }
    }
}
