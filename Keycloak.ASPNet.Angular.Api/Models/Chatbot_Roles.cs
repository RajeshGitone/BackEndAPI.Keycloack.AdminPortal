using System.ComponentModel.DataAnnotations;
using Keycloak.ASPNet.Angular.Api.Models;

public class Chatbot_Roles
{
    [Key]
    public int RoleID { get; set; }
    public string? RoleName { get; set; }
    public string? Ar_RoleName { get; set; }
    public string? Hi_RoleName { get; set; }

    // Update these properties if needed

    // Navigation property
    public int? En_AgentMobile { get; set; } //forign key
    //public AgentInfo? EnAgentInfo { get; set; }
    public int? Ar_AgentMobile { get; set; } //forign key
    //public AgentInfo? ArAgentInfo { get; set; }
    public int? Hi_AgentMobile { get; set; } //forign key
                                             // AgentInfo? HiAgentInfo { get; set; }

    public long? AgentInfoAid { get; set; }
    public long? Aid { get; set; } = 0;
    public string? CC_NumberEn_Readonly { get; set; }
    public string? CC_NumberAr_Readonly { get; set; }
}
