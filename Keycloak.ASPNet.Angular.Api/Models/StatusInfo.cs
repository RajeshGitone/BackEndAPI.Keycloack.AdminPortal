using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class StatusInfo
    {
        [Key]
        public long StatusID { get; set; }

        [StringLength(150)]
        public string? Category { get; set; }

        [StringLength(500)]
        public string? ChStatus { get; set; }

        [StringLength(500)]
        public string? AR_ChStatus { get; set; }

        [StringLength(500)]
        public string? CollStatus { get; set; }


        [StringLength(500)]
        public string? AR_CollStatus { get; set; }

        [StringLength(500)]
        public string? BuyStatus { get; set; }


        [StringLength(500)]
        public string? AR_BuyStatus { get; set; }

        public int? StatusType { get; set; }

        [StringLength(50)]
        public string? UserType { get; set; }
    }

}
