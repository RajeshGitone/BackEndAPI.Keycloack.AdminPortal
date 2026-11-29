using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class AgentInfoDto
    {
        public long Aid { get; set; }
        public long? AgentId { get; set; }
        public string? UserType { get; set; }
        public string? AgentMobile { get; set; }
        public string? Mobile { get; set; }
        public long? UserId { get; set; }
        public string? CcNumber { get; set; }
        public string? CallCenter { get; set; }
        public string? MobileTemp { get; set; }
        public int? IsActive { get; set; }
        public string? CallId { get; set; }
    }
}
