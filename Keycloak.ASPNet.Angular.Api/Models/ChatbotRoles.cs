using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.Models
{
    public class ChatbotRoles
    {
        [Key]
        public int RoleID { get; set; }
        public string? RoleName { get; set; }
        public string? Ar_RoleName { get; set; }
        public string? Hi_RoleName { get; set; }
        //public AgentInfo? EnglishAgent { get; set; }
        public int? En_AgentMobile { get; set; }
        //public AgentInfo? ArabicAgent { get; set; }
        public int? Ar_AgentMobile { get; set; }
        //public AgentInfo? HindiAgent { get; set; }
        public int? Hi_AgentMobile { get; set; } 
        public long? AgentInfoAid { get; set; }
        public long? Aid { get; set; }
        public virtual AgentInfo? AgentInfo { get; set; }
    }
}
