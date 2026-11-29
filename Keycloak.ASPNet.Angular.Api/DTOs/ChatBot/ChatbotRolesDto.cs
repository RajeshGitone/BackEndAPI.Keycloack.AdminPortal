using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs.ChatBot
{
    public class ChatbotRolesDto
    {
        [Key]
        public int RoleID { get; set; }
        public string? RoleName { get; set; }
        public string? Ar_RoleName { get; set; }
        public string? Hi_RoleName { get; set; }
        public int? En_AgentMobile { get; set; }
        public int? Ar_AgentMobile { get; set; }
        public int? Hi_AgentMobile { get; set; }
        public long? AgentInfoAid { get; set; }
        public long? Aid { get; set; }
    }
}
