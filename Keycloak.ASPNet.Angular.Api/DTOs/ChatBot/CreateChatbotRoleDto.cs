using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs.ChatBot
{
    public class CreateChatbotRoleDto
    {
        [Required]
        public string RoleName { get; set; }

        public string? Ar_RoleName { get; set; }
        public string? Hi_RoleName { get; set; }

        public int? En_AgentMobile { get; set; } = 1;
        public int? Ar_AgentMobile { get; set; } = 4;
        public int? Hi_AgentMobile { get; set; } = 0;

        // Optional navigation properties for creating roles (they might not be required directly)
        public int? EnAgentInfoId { get; set; } // Assuming AgentInfo has an ID as a reference
        public int? ArAgentInfoId { get; set; }
        public int? HiAgentInfoId { get; set; }
        public long? AgentInfoAid { get; set; }
        public long? Aid { get; set; } = 0;
    }
}
