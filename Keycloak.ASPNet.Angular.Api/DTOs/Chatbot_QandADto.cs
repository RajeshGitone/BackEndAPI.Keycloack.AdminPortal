using Keycloak.ASPNet.Angular.Api.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Keycloak.ASPNet.Angular.Api.DTOs
{
    public class Chatbot_QandADto
    {
        public int QuestionId { get; set; }
        public int? OptionId { get; set; }
        public string? OptionName { get; set; }
        public string? Question_Desc { get; set; }
        public string? Answer_Desc { get; set; }
        public string? Ar_Question_Desc { get; set; }
        public string? Ar_Answer_Desc { get; set; }
        public string? Hi_Question_Desc { get; set; }
        public string? Hi_Answer_Desc { get; set; }
        public bool? IncludeAgentContact { get; set; }
    }
}
