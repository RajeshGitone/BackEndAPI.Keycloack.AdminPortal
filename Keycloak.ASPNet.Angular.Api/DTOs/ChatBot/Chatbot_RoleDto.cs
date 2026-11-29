namespace Keycloak.ASPNet.Angular.Api.DTOs.ChatBot
{
    public class Chatbot_RoleDto
    {
        public int RoleID { get; set; }

        public string? RoleName { get; set; }
        public string? Ar_RoleName { get; set; }
        public string? Hi_RoleName { get; set; }

        public int? En_AgentMobile { get; set; }
        //public string? En_CC_Number { get; set; }
        //public int Ar_AgentMobile { get; set; }
        public int? Ar_AgentMobile { get; set; }
        //public string? Ar_CC_Number { get; set; }
        public int? Hi_AgentMobile { get; set; }
        //public string? Hi_CC_Number { get; set; }
        // Optional Navigation property - AgentInfo details, can be mapped separately if needed
        //public string? EnAgentInfo { get; set; }
        //public string? ArAgentInfo { get; set; }
        //public string? HiAgentInfo { get; set; }
        public long? AgentInfoAid { get; set; }
        public long? Aid { get; set; }
        public string? CC_NumberEn_Readonly { get; set; }
        public string? CC_NumberAr_Readonly { get; set; }
    }
}
