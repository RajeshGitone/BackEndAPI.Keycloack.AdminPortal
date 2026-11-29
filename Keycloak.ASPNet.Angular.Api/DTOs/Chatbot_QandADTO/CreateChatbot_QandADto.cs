namespace Keycloak.ASPNet.Angular.Api.DTOs.Chatbot_QandADTO
{
    public class CreateChatbot_QandADto
    {
        public int? OptionId { get; set; }
        public string? Question_Desc { get; set; }
        public string? Answer_Desc { get; set; }
        public string? Ar_Question_Desc { get; set; }
        public string? Ar_Answer_Desc { get; set; }
        public string? Hi_Question_Desc { get; set; }
        public string? Hi_Answer_Desc { get; set; }
        public bool? IncludeAgentContact { get; set; }
    }
}
