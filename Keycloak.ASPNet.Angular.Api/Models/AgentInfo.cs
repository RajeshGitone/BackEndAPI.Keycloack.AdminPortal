using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class AgentInfo
    {
        [Key]
        [Column("AID")]
        public long Aid { get; set; }

        [Column("AgentID")]
        public long? AgentId { get; set; }

        [StringLength(50)]
        public string? UserType { get; set; }

        [StringLength(50)]
        public string? AgentMobile { get; set; }

        [StringLength(50)]
        public string? Mobile { get; set; }

        [Column("UserID")]
        public long? UserId { get; set; }

        [Column("CC_Number")]
        [StringLength(50)]
        public string? CcNumber { get; set; }

        [StringLength(50)]
        public string? CallCenter { get; set; }

        [StringLength(50)]
        public string? MobileTemp { get; set; }

        public int? IsActive { get; set; }

        [Column("CallID")]
        [StringLength(50)]
        public string? CallId { get; set; }
    }
}